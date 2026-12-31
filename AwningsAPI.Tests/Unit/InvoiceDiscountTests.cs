using AwiningsIreland_WebAPI.Models;
using AwningsAPI.Database;
using AwningsAPI.Dto.Workflow;
using AwningsAPI.Services.WorkflowService;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AwningsAPI.Tests.Unit;

public class InvoiceDiscountTests
{
    // Only the invoice tables: these tests don't need the product and price seed data.
    private static readonly IModel InvoiceModel = BuildInvoiceModel();

    private static IModel BuildInvoiceModel()
    {
        var builder = InMemoryConventionSetBuilder.CreateModelBuilder();
        builder.Entity<Invoice>();
        return builder.FinalizeModel();
    }

    private static AppDbContext CreateContext(string db) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(db).UseModel(InvoiceModel).Options);

    private static async Task<InvoiceDto> CreateAsync(string db, string? type, decimal value)
    {
        using var ctx = CreateContext(db);
        var service = new InvoiceService(ctx);
        try
        {
            await service.CreateInvoiceAsync(new CreateInvoiceDto
            {
                WorkflowId = 1, CustomerId = 1, InvoiceDate = DateTime.Today, DueDate = DateTime.Today,
                Notes = "", Terms = "", DiscountType = type, DiscountValue = value,
                InvoiceItems =
                {
                    new() { Description = "Awning", Quantity = 1, UnitPrice = 3000, TaxRate = 13.5m },
                    new() { Description = "Cover", Quantity = 2, UnitPrice = 250, TaxRate = 13.5m, DiscountPercentage = 10 }
                }
            }, "tester");
        }
        catch (InvalidOperationException)
        {
            // Setting the workflow stage flag needs a real database; the invoice is saved before it.
        }
        return (await service.GetAllInvoicesAsync()).Single();
    }

    // Lines: 3500 before discount, 50 line discount.
    [Theory]
    [InlineData(null, 0, 50, 3450)]
    [InlineData("", 10, 50, 3450)]
    [InlineData("Percentage", 10, 400, 3100)]
    [InlineData("Fixed", 100, 150, 3350)]
    public async Task Create_AppliesDiscountBeforeVat(string? type, decimal value, decimal discount, decimal net)
    {
        var invoice = await CreateAsync(Guid.NewGuid().ToString(), type, value);

        invoice.SubTotal.Should().Be(3500);
        invoice.DiscountAmount.Should().Be(discount);
        invoice.TaxAmount.Should().BeApproximately(net * 0.135m, 0.001m);
        invoice.TotalAmount.Should().BeApproximately(net * 1.135m, 0.001m);
        invoice.AmountDue.Should().Be(invoice.TotalAmount);
    }

    [Fact]
    public async Task Update_ClearingDiscount_RestoresFullTotal_AndOtherUpdatesKeepIt()
    {
        var db = Guid.NewGuid().ToString();
        var created = await CreateAsync(db, "Fixed", 100);
        using var ctx = CreateContext(db);
        var service = new InvoiceService(ctx);

        var kept = await service.UpdateInvoiceAsync(created.Id, new UpdateInvoiceDto { Notes = "x" }, "tester");
        kept.TotalAmount.Should().Be(created.TotalAmount);
        kept.DiscountType.Should().Be("Fixed");

        var cleared = await service.UpdateInvoiceAsync(created.Id, new UpdateInvoiceDto { DiscountType = "" }, "tester");
        cleared.DiscountValue.Should().Be(0);
        cleared.TotalAmount.Should().BeApproximately(3450 * 1.135m, 0.001m);
    }
}
