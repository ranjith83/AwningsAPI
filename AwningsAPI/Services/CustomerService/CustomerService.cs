using System.Text.Json.Nodes;
using AwningsAPI.Database;
using AwningsAPI.Dto.Customers;
using AwningsAPI.Dto.Eircode;
using AwningsAPI.Exceptions;
using AwningsAPI.Interfaces;
using AwningsAPI.Model.Customers;
using Microsoft.EntityFrameworkCore;

namespace AwningsAPI.Services.CustomerService
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly string _tomTomApiKey;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(AppDbContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<CustomerService> logger)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient();
            _tomTomApiKey = configuration["TomTom:ApiKey"] ?? string.Empty;
            _logger = logger;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersWithContactsAsync()
        {
            return await _context.Customers.AsNoTracking().Include(c => c.CustomerContacts).ToListAsync();
        }

        public async Task<List<CustomerMainViewDto>> GetAllCustomersMainViewAsync()
        {
            var customers = await _context.Customers.AsNoTracking().Include(c => c.CustomerContacts).ToListAsync();

            // Last correspondence = newest of: enquiry/reply entries recorded on the customer's
            // workflows (Initial Enquiry tab), and emails linked to the customer (tasks).
            var lastEnquiryByCustomer = await (
                    from e in _context.InitialEnquiries.AsNoTracking()
                    join w in _context.WorkflowStarts.AsNoTracking() on e.WorkflowId equals w.WorkflowId
                    where !e.IsDeleted
                    group e by w.CustomerId into g
                    select new { CustomerId = g.Key, Last = g.Max(x => x.DateCreated) })
                .ToDictionaryAsync(x => x.CustomerId, x => x.Last);

            var emailSource = Model.Tasks.TaskSourceType.Email.ToString();
            var lastEmailByCustomer = await _context.Tasks.AsNoTracking()
                .Where(t => t.CustomerId != null && t.SourceType == emailSource)
                .GroupBy(t => t.CustomerId!.Value)
                .Select(g => new { CustomerId = g.Key, Last = g.Max(x => x.DateAdded) })
                .ToDictionaryAsync(x => x.CustomerId, x => x.Last);

            DateTime? LastCorrespondence(int customerId)
            {
                DateTime? a = lastEnquiryByCustomer.TryGetValue(customerId, out var e) ? e : null;
                DateTime? b = lastEmailByCustomer.TryGetValue(customerId, out var t) ? t : null;
                if (a is null) return b;
                if (b is null) return a;
                return a > b ? a : b;
            }

            return customers.Select(c =>
            {
                var contact = c.CustomerContacts?.FirstOrDefault();
                // Customers may have no contact: fall back to the customer's own name.
                var contactName = $"{contact?.FirstName} {contact?.LastName}".Trim();
                if (string.IsNullOrEmpty(contactName))
                    contactName = $"{c.FirstName} {c.LastName}".Trim();
                return new CustomerMainViewDto
                {
                    CustomerId = c.CustomerId,
                    CompanyName = c.Name ?? string.Empty,
                    ContactName = contactName,
                    ContactFirstName = c.FirstName ?? string.Empty,
                    ContactLastName = c.LastName ?? string.Empty,
                    ContactEmail = contact?.Email ?? string.Empty,
                    MobilePhone = c.Mobile ?? string.Empty,
                    Email = c.Email ?? string.Empty,
                    Phone = c.Phone ?? string.Empty,
                    SiteAddress = string.Join(", ", new[] { c.Address1, c.Address2, c.Address3 }
                                  .Where(a => !string.IsNullOrWhiteSpace(a))),
                    AssignedSalesperson = c.AssignedSalespersonName ?? string.Empty,
                    LastCorrespondenceDate = LastCorrespondence(c.CustomerId)
                };
            }).ToList();
        }

        public async Task<Customer> GetCustomerByIdAsync(int customerId)
        {
            var company = await _context.Customers
                .AsNoTracking()
                .Include(c => c.CustomerContacts)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);

            if (company is null)
                throw new KeyNotFoundException($"Company with id {customerId} was not found.");

            return company;
        }

        public async Task<Customer> SaveCompanyWithContact(CompanyWithContactDto dto, string currentUser)
        {
            ValidateCustomerNameFields(dto.Residential, dto.FirstName, dto.LastName, dto.Name);
            await EnsureEmailNotInUseAsync(dto.Email, excludeCustomerId: null);

            var customer = new Model.Customers.Customer
            {
                Name = dto.Name,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CompanyNumber = dto.CompanyNumber,
                Residential = dto.Residential,
                RegistrationNumber = dto.RegistrationNumber,
                VATNumber = dto.VATNumber,
                Address1 = dto.Address1,
                Address2 = dto.Address2,
                Address3 = dto.Address3,
                County = dto.County,
                CountryId = dto.CountryId,
                Phone = dto.Phone,
                Fax = dto.Fax,
                Mobile = dto.Mobile,
                Email = dto.Email,
                TaxNumber = dto.TaxNumber,
                Eircode = dto.Eircode,
                AssignedSalespersonId = dto.AssignedSalespersonId,
                AssignedSalespersonName = dto.AssignedSalespersonName,
                DateCreated = DateTime.UtcNow,
                CreatedBy = currentUser,
                // Contacts are optional; blank entries are ignored.
                CustomerContacts = (dto.Contacts ?? new List<CustomerContactDto>())
                    .Where(c => c != null && HasAnyContactValue(c.FirstName, c.LastName, c.Phone, c.Email))
                    .Select(c => new CustomerContact
                    {
                        FirstName = c.FirstName?.Trim() ?? string.Empty,
                        LastName = c.LastName?.Trim() ?? string.Empty,
                        Phone = NullIfBlank(c.Phone),
                        Email = NullIfBlank(c.Email),
                        DateCreated = DateTime.UtcNow,
                        CreatedBy = currentUser
                    }).ToList()
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Customer {CustomerId} '{Name}' created by {User}", customer.CustomerId, customer.Name, currentUser);
            return customer;
        }

        public async Task<CustomerContact> SaveContactToCompany(ContactDto dto, string currentUser)
        {
            if (!await _context.Customers.AnyAsync(c => c.CustomerId == dto.CompanyId))
                throw new KeyNotFoundException($"Company with ID {dto.CompanyId} not found.");

            var customerContact = new CustomerContact
            {
                CustomerId = dto.CompanyId,
                FirstName = dto.FirstName?.Trim() ?? string.Empty,
                LastName = dto.LastName?.Trim() ?? string.Empty,
                Phone = NullIfBlank(dto.Phone),
                Email = NullIfBlank(dto.Email),
                DateOfBirth = dto.DateOfBirth,
                Mobile = NullIfBlank(dto.Mobile),
                DateCreated = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            _context.CustomerContacts.Add(customerContact);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Contact added to customer {CustomerId} by {User}", dto.CompanyId, currentUser);
            return customerContact;
        }

        public async Task<Customer> UpdateCompany(int CompanyId, CompanyDto dto, string currentUser)
        {
            ValidateCustomerNameFields(dto.Residential, dto.FirstName, dto.LastName, dto.Name);

            var company = await _context.Customers.FindAsync(CompanyId);

            if (company == null)
            {
                throw new KeyNotFoundException($"Company with ID {CompanyId} not found.");
            }

            // Only check when the email actually changes, so customers that already
            // share an email (from before this rule) can still be edited.
            if (!string.Equals(company.Email?.Trim(), dto.Email?.Trim(), StringComparison.OrdinalIgnoreCase))
                await EnsureEmailNotInUseAsync(dto.Email, excludeCustomerId: CompanyId);

            company.Name = dto.Name;
            company.FirstName = dto.FirstName;
            company.LastName = dto.LastName;
            company.CompanyNumber = dto.CompanyNumber;
            company.Residential = dto.Residential;
            company.RegistrationNumber = dto.RegistrationNumber;
            company.VATNumber = dto.VATNumber;
            company.Address1 = dto.Address1;
            company.Address2 = dto.Address2;
            company.Address3 = dto.Address3;
            company.County = dto.County;
            company.CountryId = dto.CountryId;
            company.Phone = dto.Phone;
            company.Fax = dto.Fax;
            company.Mobile = dto.Mobile;
            company.Email = dto.Email;
            company.TaxNumber = dto.TaxNumber;
            company.Eircode = dto.Eircode;
            company.AssignedSalespersonId = dto.AssignedSalespersonId;
            company.AssignedSalespersonName = dto.AssignedSalespersonName;
            company.UpdatedDate = DateTime.UtcNow;
            company.UpdatedBy = currentUser;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Customer {CustomerId} updated by {User}", CompanyId, currentUser);
            return company;
        }

        public async Task<CustomerContact> UpdateContactInCompany(int contactId, ContactDto dto, string currentUser)
        {
            var contact = await _context.CustomerContacts.FindAsync(contactId);

            if (contact == null)
            {
                throw new KeyNotFoundException($"Contact with ID {contactId} not found.");
            }

            contact.FirstName = dto.FirstName?.Trim() ?? string.Empty;
            contact.LastName = dto.LastName?.Trim() ?? string.Empty;
            contact.Email = NullIfBlank(dto.Email);
            contact.Phone = NullIfBlank(dto.Phone);
            contact.DateOfBirth = dto.DateOfBirth ?? contact.DateOfBirth;
            contact.DateUpdated = DateTime.UtcNow;
            contact.UpdatedBy = currentUser;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Contact {ContactId} updated by {User}", contactId, currentUser);
            return contact;
        }

        public async Task<bool> DeleteCompanyWithContact(int customerId, string currentUser)
        {
            var customer = await _context.Customers.FindAsync(customerId);

            if (customer == null)
            {
                throw new KeyNotFoundException($"Customer Id {customerId} not found.");
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Customer {CustomerId} deleted by {User}", customerId, currentUser);
            return true;
        }

        /// <summary>
        /// Rejects an email that already belongs to another customer, either as the
        /// customer's own email or a contact's email (the same rule used to match
        /// incoming emails to customers). Comparison is trimmed and case-insensitive.
        /// </summary>
        private async Task EnsureEmailNotInUseAsync(string? email, int? excludeCustomerId)
        {
            if (string.IsNullOrWhiteSpace(email)) return;

            var normalised = email.Trim().ToLower();

            var existing = await _context.Customers
                .AsNoTracking()
                .Where(c => excludeCustomerId == null || c.CustomerId != excludeCustomerId)
                .Where(c =>
                    (c.Email != null && c.Email.Trim().ToLower() == normalised) ||
                    c.CustomerContacts.Any(cc => cc.Email != null && cc.Email.Trim().ToLower() == normalised))
                .Select(c => new { c.CustomerId, c.Name, c.FirstName, c.LastName })
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                var displayName = !string.IsNullOrWhiteSpace(existing.Name)
                    ? existing.Name
                    : $"{existing.FirstName} {existing.LastName}".Trim();
                throw new DuplicateCustomerEmailException(email.Trim(), existing.CustomerId, displayName);
            }
        }

        private static bool HasAnyContactValue(params string?[] values) =>
            values.Any(v => !string.IsNullOrWhiteSpace(v));

        private static string? NullIfBlank(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static void ValidateCustomerNameFields(bool? residential, string? firstName, string? lastName, string? name)
        {
            if (residential == true)
            {
                if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                    throw new ArgumentException("First name and last name are required for residential customers.");
            }
            else if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Company name is required for commercial customers.");
            }
        }

        public async Task<EircodeResultDto?> LookupEircodeAsync(string eircode)
        {
            var url = $"https://api.tomtom.com/search/2/search/{Uri.EscapeDataString(eircode)}.json?key={_tomTomApiKey}&countrySet=IRL&limit=1";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            var root = JsonNode.Parse(json);
            if (root == null)
                return null;

            var address = root["results"]?[0]?["address"];
            if (address == null)
                return null;

            var streetNumber = address["streetNumber"]?.GetValue<string>();
            var streetName = address["streetName"]?.GetValue<string>();
            var address1 = string.Join(" ", new[] { streetNumber, streetName }.Where(s => !string.IsNullOrWhiteSpace(s)));

            return new EircodeResultDto
            {
                Address1 = string.IsNullOrWhiteSpace(address1) ? null : address1,
                Address2 = address["municipalitySubdivision"]?.GetValue<string>(),
                Address3 = address["municipality"]?.GetValue<string>(),
                County = address["countrySecondarySubdivision"]?.GetValue<string>(),
                Eircode = address["postalCode"]?.GetValue<string>()
            };
        }
    }
}