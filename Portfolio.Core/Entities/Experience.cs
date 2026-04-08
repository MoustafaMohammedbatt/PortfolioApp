namespace Portfolio.Core
{
    public class Experience : BaseEntity
    {
        public string CompanyName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string CompanyLogoUrl { get; set; } = string.Empty;
    }
}
