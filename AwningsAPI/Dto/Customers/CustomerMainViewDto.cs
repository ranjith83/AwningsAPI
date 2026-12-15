namespace AwningsAPI.Dto.Customers
{
    public class CustomerMainViewDto
    {
        public int CustomerId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string ContactFirstName { get; set; } = string.Empty;
        public string ContactLastName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string MobilePhone { get; set; } = string.Empty;
        public string SiteAddress { get; set; } = string.Empty;
        public string AssignedSalesperson { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        /// <summary>Newest enquiry entry or linked email for this customer; null if none.</summary>
        public DateTime? LastCorrespondenceDate { get; set; }
    }
}
