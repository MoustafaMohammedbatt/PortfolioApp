using Portfolio.Core;
namespace Portfolio.Domain.Entities
{
    public class Profiles : BaseEntity
    {
     
            public string FullName { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public string Bio { get; set; } = string.Empty;

            // Contact Info
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;

            // Social Links
            public string LinkedInUrl { get; set; } = string.Empty;
            public string GitHubUrl { get; set; } = string.Empty;

            // Media
            public string ImageUrl { get; set; } = string.Empty;
            public string CvUrl { get; set; } = string.Empty;
        }
    }

