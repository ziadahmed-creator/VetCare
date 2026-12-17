using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class ClinicSettings : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        [EnumDataType(typeof(DayOfWeek))]
        public DayOfWeek DayOfWeek { get; set; }

        [Required]
        public TimeOnly OpeningTime { get; set; }
            = new TimeOnly(9, 0);

        [Required]
        public TimeOnly ClosingTime { get; set; }
            = new TimeOnly(17, 0);

        public bool IsClosed { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (!IsClosed && ClosingTime <= OpeningTime)
            {
                yield return new ValidationResult(
                    "Closing time must be after opening time.",
                    new[] { nameof(ClosingTime) });
            }
        }
    }
}