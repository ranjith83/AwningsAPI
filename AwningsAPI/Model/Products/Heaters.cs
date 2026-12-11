using System.ComponentModel.DataAnnotations;

namespace AwningsAPI.Model.Products
{
    public class Heaters
    {
        [Key]
        public int HeaterId { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal PriceNonRALColour { get; set; }

        public DateTime DateCreated { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// A heater applies either to one product (ProductId) or to every product of a
        /// supplier (SupplierId, ProductId null), e.g. the Bromic range on all Markilux products.
        /// </summary>
        public int? ProductId { get; set; }
        public int? SupplierId { get; set; }
    }
}
