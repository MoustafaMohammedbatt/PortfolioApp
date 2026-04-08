using Microsoft.AspNetCore.Http;

namespace Portfolio.Application.DTOs
{
    public class ProjectDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Upload
        public IFormFile? ImageFile { get; set; }

        // Stored URL
        public string? ImageUrl { get; set; }

        public string GitHubUrl { get; set; } = string.Empty;
        public string LiveDemoUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
