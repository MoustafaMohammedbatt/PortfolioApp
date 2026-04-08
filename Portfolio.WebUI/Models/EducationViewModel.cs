using System.ComponentModel.DataAnnotations;

namespace Portfolio.WebUI.ViewModels
{
    // ViewModel for Education CRUD operations
    public class EducationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Institution name is required.")]
        [StringLength(100)]
        [Display(Name = "Institution")]
        public string Institution { get; set; } = string.Empty;

        [Required(ErrorMessage = "Degree is required.")]
        [StringLength(100)]
        [Display(Name = "Degree")]
        public string Degree { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Field of Study")]
        public string FieldOfStudy { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date (Optional)")]
        public DateTime? EndDate { get; set; }
    }
}