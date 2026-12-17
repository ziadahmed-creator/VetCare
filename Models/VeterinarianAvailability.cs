using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class VeterinarianAvailability : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public int VeterinarianId { get; set; }

        public Veterinarian? Veterinarian { get; set; }

        [Required]
        [EnumDataType(typeof(DayOfWeek))]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (EndTime <= StartTime)
            {
                yield return new ValidationResult(
                    "End time must be after start time.",
                    new[] { nameof(EndTime) });
            }
        }
    }
}