using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AwningsAPI.Dto.Customers
{
    public class CompanyWithContactDto
    {
        public int CompanyId { get; set; }
        public string Name { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? CompanyNumber { get; set; }
        public bool? Residential { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? VATNumber { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Address3 { get; set; }
        public string? County { get; set; }
        public int? CountryId { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? TaxNumber { get; set; }
        public string? Eircode { get; set; }
        public int? AssignedSalespersonId { get; set; }
        public string? AssignedSalespersonName { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedBy { get; set; }

        // Contacts are optional: a customer can be created with none.
        public List<CustomerContactDto>? Contacts { get; set; }
    }

    public class CustomerContactDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
