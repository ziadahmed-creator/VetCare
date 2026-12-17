using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class VaccinationRecord : IValidatableObject
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        public Pet? Pet { get; set; }

        [Required]
        [StringLength(100)]
        public string VaccineName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime VaccinationDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? NextDoseDate { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (NextDoseDate.HasValue &&
                NextDoseDate.Value.Date <= VaccinationDate.Date)
            {
                yield return new ValidationResult(
                    "Next dose must be after the vaccination date.",
                    new[] { nameof(NextDoseDate) });
            }
        }
    }
}