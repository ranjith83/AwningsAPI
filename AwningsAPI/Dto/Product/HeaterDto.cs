using System.ComponentModel.DataAnnotations;

namespace AwningsAPI.Dto.Product
{
    public class HeaterDto
    {
        public int HeaterId { get; set; }
        /// <summary>Set for a heater on one product.</summary>
        public int? ProductId { get; set; }
        /// <summary>Set (with ProductId null) for a heater on every product of a supplier.</summary>
        public int? SupplierId { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal PriceNonRALColour { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
    }

        public class CreateHeaterDto
    {
        /// <summary>Give ProductId for one product, or SupplierId for every product of a supplier.</summary>
        [Range(1, int.MaxValue)] public int? ProductId { get; set; }
        [Range(1, int.MaxValue)] public int? SupplierId { get; set; }
        [Required][MaxLength(300)] public string Description { get; set; }
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
        [Range(0, double.MaxValue)] public decimal PriceNonRALColour { get; set; }
    }

    public class UpdateHeaterDto
    {
        /// <summary>Give ProductId for one product, or SupplierId for every product of a supplier.</summary>
        [Range(1, int.MaxValue)] public int? ProductId { get; set; }
        [Range(1, int.MaxValue)] public int? SupplierId { get; set; }
        [Required][MaxLength(300)] public string Description { get; set; }
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
        [Range(0, double.MaxValue)] public decimal PriceNonRALColour { get; set; }
    }
}
