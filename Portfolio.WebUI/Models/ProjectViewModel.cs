using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.WebUI.ViewModels
{
    public class ProjectViewModel
    {
        public int Id { get; set; }

        [Required] public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string GitHubUrl { get; set; } = string.Empty;
        public string LiveDemoUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Image
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
