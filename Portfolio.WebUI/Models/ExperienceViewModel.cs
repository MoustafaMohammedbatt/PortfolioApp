using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.WebUI.ViewModels
{
    public class ExperienceViewModel
    {
        public int Id { get; set; }

        [Required] public string CompanyName { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [DataType(DataType.Date)] public DateTime StartDate { get; set; }
        [DataType(DataType.Date)] public DateTime? EndDate { get; set; }

        // Existing logo url
        public string? CompanyLogoUrl { get; set; }

        // Upload
        public IFormFile? CompanyLogoFile { get; set; }
    }
}
