using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Core
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(150)]
        public string? FirstName { get; set; } 
        [MaxLength(150)]
        public string? LastName { get; set; }
        public string? FullName { get; set; } 
        public bool? IsDeleted { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;

    }
}
