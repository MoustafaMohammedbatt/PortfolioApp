namespace Portfolio.WebUI.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public string LinkedInUrl { get; set; } = string.Empty;
        public string GitHubUrl { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
        public string? CvUrl { get; set; }

        // Upload fields
        public IFormFile? ImageFile { get; set; }
        public IFormFile? CvFile { get; set; }
    }
}

