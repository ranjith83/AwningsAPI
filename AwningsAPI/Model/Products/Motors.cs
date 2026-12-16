using System.ComponentModel.DataAnnotations;

namespace AwningsAPI.Model.Products
{
    public class Motors
    {
        [Key]
        public int MotorId { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string? UpdatedBy { get; set; }

        //Navigation Properties
        public int ProductId { get; set; }

        public int? ArmTypeId { get; set; }

        /// <summary>true = pre-selected by default in the quote screens (one per arm type)</summary>
        public bool IsDefault { get; set; }

        /// <summary>true = add the line at €0 (motor included in the awning price)</summary>
        public bool IsPriceIgnored { get; set; }
    }
}
