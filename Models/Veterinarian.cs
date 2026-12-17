using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VetCare.Models
{
    public class Veterinarian
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Specialization { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? UserId { get; set; }

        public IdentityUser? User { get; set; }

        public ICollection<ClinicService> Services { get; set; }
            = new List<ClinicService>();
    }
}