using System.ComponentModel.DataAnnotations;

namespace Portfolio.WebUI.ViewModels
{
    public class SkillViewModel
    {
        public int Id { get; set; }

        [Required] public string Name { get; set; } = string.Empty;
        [Range(0, 100)] public int Level { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}