using AwiningsIreland_WebAPI.Models;
using AwningsAPI.Database;
using AwningsAPI.Dto.Workflow;
using AwningsAPI.Interfaces;
using AwningsAPI.Model.Workflow;
using Microsoft.EntityFrameworkCore;

namespace AwningsAPI.Services.WorkflowService
{
    public class InvoiceService : IInvoiceService
    {
        private readonly AppDbContext _context;

        public static readonly string[] ValidStatuses = { "Draft", "Sent", "Paid", "Overdue", "Cancelled", "Partially Paid" };

        public InvoiceService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InvoiceDto>> GetAllInvoicesAsync()
        {
            var invoices = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.InvoiceItems)
                .Include(i => i.InvoicePayments)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return invoices.Select(MapToDto);
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoicesByWorkflowIdAsync(int workflowId)
        {
            var invoices = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.InvoiceItems)
                .Include(i => i.InvoicePayments)
                .Where(i => i.WorkflowId == workflowId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return invoices.Select(MapToDto);
        }

        public async Task<IEnumerable<InvoiceDto>> GetInvoicesByCustomerIdAsync(int customerId)
        {
            var invoices = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.InvoiceItems)
                .Include(i => i.InvoicePayments)
                .Where(i => i.CustomerId == customerId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();

            return invoices.Select(MapToDto);
        }

        public async Task<InvoiceDto> GetInvoiceByIdAsync(int id)
        {
            var invoice = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.InvoiceItems)
                .Include(i => i.InvoicePayments)
                .FirstOrDefaultAsync(i => i.Id == id);

            return invoice != null ? MapToDto(invoice) : null;
        }

        public async Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceDto createDto, string currentUser)
        {
            // Generate invoice number
            var invoiceNumber = await GenerateInvoiceNumberAsync();

            // Get customer details (assuming you have a Customer table/service)
            // For now, using placeholder data
            var invoice = new Invoice
            {
                WorkflowId = createDto.WorkflowId,
                InvoiceNumber = invoiceNumber,
                InvoiceDate = createDto.InvoiceDate,
                DueDate = createDto.DueDate,
                CustomerId = createDto.CustomerId,
                Notes = createDto.Notes,
                Terms = createDto.Terms,
                WindSensorOption = createDto.WindSensorOption,
                DiscountType = string.IsNullOrWhiteSpace(createDto.DiscountType) ? string.Empty : createDto.DiscountType,
                DiscountValue = string.IsNullOrWhiteSpace(createDto.DiscountType) ? 0 : createDto.DiscountValue,
                Status = "Draft",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            // Add invoice items
            var sortOrder = 1;
            var lines = QuotePricing.ApplyDeliveryFee(
                createDto.InvoiceItems, createDto.IncludeDeliveryFee, i => i.Description, i => i.TaxRate,
                (price, rate) => new CreateInvoiceItemDto
                {
                    Description = QuotePricing.DeliveryFeeDescription,
                    Quantity = 1,
                    UnitPrice = price,
                    TaxRate = rate,
                    Unit = "pcs"
                });
            foreach (var itemDto in lines)
            {
                var item = new InvoiceItem
                {
                    Description = itemDto.Description,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TaxRate = itemDto.TaxRate,
                    DiscountPercentage = itemDto.DiscountPercentage,
                    Unit = itemDto.Unit,
                    ProductItemId = itemDto.ProductItemId,
                    SortOrder = sortOrder++
                };

                // Calculate total price
                var subtotal = item.Quantity * item.UnitPrice;
                var discount = subtotal * (item.DiscountPercentage / 100);
                var taxableAmount = subtotal - discount;
                var tax = taxableAmount * (item.TaxRate / 100);
                item.TotalPrice = taxableAmount + tax;

                invoice.InvoiceItems.Add(item);
            }

            // Calculate invoice totals
            CalculateInvoiceTotals(invoice);

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            await _context.WorkflowStarts
                .Where(w => w.WorkflowId == createDto.WorkflowId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(w => w.InvoiceSent, true)
                    .SetProperty(w => w.DateUpdated, DateTime.UtcNow)
                    .SetProperty(w => w.UpdatedBy, currentUser));

            return await GetInvoiceByIdAsync(invoice.Id);
        }

        public async Task<InvoiceDto> UpdateInvoiceAsync(int id, UpdateInvoiceDto updateDto, string currentUser)
        {
            var invoice = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return null;

            // Update invoice fields
            if (updateDto.InvoiceDate.HasValue)
                invoice.InvoiceDate = updateDto.InvoiceDate.Value;

            if (updateDto.DueDate.HasValue)
                invoice.DueDate = updateDto.DueDate.Value;

            if (!string.IsNullOrEmpty(updateDto.Status))
                invoice.Status = updateDto.Status;

            if (updateDto.Notes != null)
                invoice.Notes = updateDto.Notes;

            if (updateDto.Terms != null)
                invoice.Terms = updateDto.Terms;

            if (updateDto.WindSensorOption != null)
                invoice.WindSensorOption = updateDto.WindSensorOption;

            var discountChanged = updateDto.DiscountType != null || updateDto.DiscountValue.HasValue;
            if (updateDto.DiscountType != null)
                invoice.DiscountType = string.IsNullOrWhiteSpace(updateDto.DiscountType) ? string.Empty : updateDto.DiscountType;
            if (updateDto.DiscountValue.HasValue)
                invoice.DiscountValue = updateDto.DiscountValue.Value;
            if (string.IsNullOrEmpty(invoice.DiscountType))
                invoice.DiscountValue = 0;

            // Update invoice items if provided
            if (updateDto.InvoiceItems != null && updateDto.InvoiceItems.Any())
            {
                // Remove existing items
                var existingDeliveryPrice = QuotePricing.DeliveryLinePrice(invoice.InvoiceItems, i => i.Description, i => i.UnitPrice);
                var lines = QuotePricing.ApplyDeliveryFee(
                    updateDto.InvoiceItems, updateDto.IncludeDeliveryFee, i => i.Description, i => i.TaxRate,
                    (price, rate) => new UpdateInvoiceItemDto
                {
                    Description = QuotePricing.DeliveryFeeDescription,
                    Quantity = 1,
                    UnitPrice = price,
                    TaxRate = rate,
                    Unit = "pcs"
                },
                    existingDeliveryPrice);
                _context.InvoiceItems.RemoveRange(invoice.InvoiceItems);
                // Take the old lines out of the collection too, so the totals below
                // are not worked out from the old and the new lines together.
                invoice.InvoiceItems.Clear();

                // Add updated items
                var sortOrder = 1;
                foreach (var itemDto in lines)
                {
                    var item = new InvoiceItem
                    {
                        InvoiceId = invoice.Id,
                        Description = itemDto.Description,
                        Quantity = itemDto.Quantity,
                        UnitPrice = itemDto.UnitPrice,
                        TaxRate = itemDto.TaxRate,
                        DiscountPercentage = itemDto.DiscountPercentage,
                        Unit = itemDto.Unit,
                        ProductItemId = itemDto.ProductItemId,
                        SortOrder = sortOrder++
                    };

                    // Calculate total price
                    var subtotal = item.Quantity * item.UnitPrice;
                    var discount = subtotal * (item.DiscountPercentage / 100);
                    var taxableAmount = subtotal - discount;
                    var tax = taxableAmount * (item.TaxRate / 100);
                    item.TotalPrice = taxableAmount + tax;

                    invoice.InvoiceItems.Add(item);
                }

                // Recalculate totals
                CalculateInvoiceTotals(invoice);
            }
            else if (discountChanged)
            {
                CalculateInvoiceTotals(invoice);
            }

            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = currentUser;

            await _context.SaveChangesAsync();

            return await GetInvoiceByIdAsync(id);
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return false;

            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<InvoiceDto> UpdateInvoiceStatusAsync(int id, string status, string currentUser)
        {
            if (!ValidStatuses.Contains(status))
                throw new ArgumentException($"Invalid status value: {status}");

            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice == null)
                return null;

            invoice.Status = status;
            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = currentUser;

            await _context.SaveChangesAsync();

            return await GetInvoiceByIdAsync(id);
        }

        public async Task<InvoicePaymentDto> AddPaymentAsync(int invoiceId, CreatePaymentDto paymentDto, string currentUser)
        {
            var invoice = await _context.Invoices
                .Include(i => i.InvoicePayments)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);

            if (invoice == null)
                return null;

            var payment = new InvoicePayment
            {
                InvoiceId = invoiceId,
                PaymentDate = paymentDto.PaymentDate,
                Amount = paymentDto.Amount,
                PaymentMethod = paymentDto.PaymentMethod,
                TransactionReference = paymentDto.TransactionReference,
                Notes = paymentDto.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUser
            };

            _context.InvoicePayments.Add(payment);

            // Update invoice status if fully paid
            var totalPaid = invoice.InvoicePayments.Sum(p => p.Amount) + payment.Amount;
            if (totalPaid >= invoice.TotalAmount)
            {
                invoice.Status = "Paid";
            }
            else if (totalPaid > 0)
            {
                invoice.Status = "Partially Paid";
            }

            invoice.UpdatedAt = DateTime.UtcNow;
            invoice.UpdatedBy = currentUser;

            await _context.SaveChangesAsync();

            return new InvoicePaymentDto
            {
                Id = payment.Id,
                InvoiceId = payment.InvoiceId,
                PaymentDate = payment.PaymentDate,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                TransactionReference = payment.TransactionReference,
                Notes = payment.Notes,
                CreatedAt = payment.CreatedAt,
                CreatedBy = payment.CreatedBy
            };
        }

        public async Task<byte[]> GenerateInvoicePdfAsync(int id)
        {
            // Implement PDF generation logic
            // You can use libraries like iTextSharp or QuestPDF
            throw new NotImplementedException("PDF generation not implemented");
        }

        public async Task<bool> SendInvoiceEmailAsync(int id)
        {
            // Implement email sending logic
            throw new NotImplementedException("Email sending not implemented");
        }

        // Helper Methods

        private async Task<string> GenerateInvoiceNumberAsync()
        {
            var year = DateTime.Now.Year;
            var lastInvoice = await _context.Invoices
                .Where(i => i.InvoiceNumber.StartsWith($"INV-{year}"))
                .OrderByDescending(i => i.InvoiceNumber)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastInvoice != null)
            {
                var lastNumber = lastInvoice.InvoiceNumber.Split('-').Last();
                if (int.TryParse(lastNumber, out int num))
                {
                    nextNumber = num + 1;
                }
            }

            return $"INV-{year}-{nextNumber:D4}";
        }

        private void CalculateInvoiceTotals(Invoice invoice)
        {
            invoice.SubTotal = invoice.InvoiceItems.Sum(i => i.Quantity * i.UnitPrice);

            var itemLevelDiscount = invoice.InvoiceItems.Sum(i =>
                (i.Quantity * i.UnitPrice) * (i.DiscountPercentage / 100));

            // Invoice-level discount: same rules as QuoteService, so an invoice made from a
            // quote comes to the same total.
            decimal invoiceLevelDiscount = 0;
            if (!string.IsNullOrEmpty(invoice.DiscountType) && invoice.DiscountValue > 0)
            {
                if (invoice.DiscountType == "Percentage")
                    invoiceLevelDiscount = invoice.SubTotal * (invoice.DiscountValue / 100);
                else if (invoice.DiscountType == "Fixed")
                    invoiceLevelDiscount = invoice.DiscountValue;
            }

            invoice.DiscountAmount = itemLevelDiscount + invoiceLevelDiscount;

            var taxableAmount = invoice.SubTotal - itemLevelDiscount;
            invoice.TaxAmount = invoice.InvoiceItems.Sum(i =>
            {
                var itemSubtotal = i.Quantity * i.UnitPrice;
                var itemDiscount = itemSubtotal * (i.DiscountPercentage / 100);
                var itemTaxable = itemSubtotal - itemDiscount;
                return itemTaxable * (i.TaxRate / 100);
            });

            if (invoiceLevelDiscount > 0 && taxableAmount > 0)
                invoice.TaxAmount *= 1 - invoiceLevelDiscount / taxableAmount;

            invoice.TotalAmount = taxableAmount - invoiceLevelDiscount + invoice.TaxAmount;
        }

        private InvoiceDto MapToDto(Invoice invoice)
        {
            var amountPaid = invoice.InvoicePayments?.Sum(p => p.Amount) ?? 0;
            var amountDue = invoice.TotalAmount - amountPaid;

            return new InvoiceDto
            {
                Id = invoice.Id,
                WorkflowId = invoice.WorkflowId,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                DueDate = invoice.DueDate,
                CustomerId = invoice.CustomerId,
                SubTotal = invoice.SubTotal,
                TaxAmount = invoice.TaxAmount,
                DiscountAmount = invoice.DiscountAmount,
                DiscountType = invoice.DiscountType,
                DiscountValue = invoice.DiscountValue,
                TotalAmount = invoice.TotalAmount,
                Status = invoice.Status,
                Notes = invoice.Notes,
                Terms = invoice.Terms,
                WindSensorOption = invoice.WindSensorOption,
                CreatedAt = invoice.CreatedAt,
                CreatedBy = invoice.CreatedBy,
                InvoiceItems = invoice.InvoiceItems?.Select(i => new InvoiceItemDto
                {
                    Id = i.Id,
                    InvoiceId = i.InvoiceId,
                    Description = i.Description,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TaxRate = i.TaxRate,
                    DiscountPercentage = i.DiscountPercentage,
                    TotalPrice = i.TotalPrice,
                    Unit = i.Unit,
                    SortOrder = i.SortOrder,
                    ProductItemId = i.ProductItemId
                }).ToList() ?? new List<InvoiceItemDto>(),
                InvoicePayments = invoice.InvoicePayments?.Select(p => new InvoicePaymentDto
                {
                    Id = p.Id,
                    InvoiceId = p.InvoiceId,
                    PaymentDate = p.PaymentDate,
                    Amount = p.Amount,
                    PaymentMethod = p.PaymentMethod,
                    TransactionReference = p.TransactionReference,
                    Notes = p.Notes,
                    CreatedAt = p.CreatedAt,
                    CreatedBy = p.CreatedBy
                }).ToList() ?? new List<InvoicePaymentDto>(),
                AmountPaid = amountPaid,
                AmountDue = amountDue
            };
        }
    }
}