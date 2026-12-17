using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public enum AppointmentStatus
    {
        Pending,
        Approved,
        Rejected,
        Completed
    }

    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        public Pet? Pet { get; set; }

        [Required]
        public int VeterinarianId { get; set; }

        public Veterinarian? Veterinarian { get; set; }

        [Required]
        public int ClinicServiceId { get; set; }

        public ClinicService? ClinicService { get; set; }

        [Required]
        public DateTime AppointmentDateTime { get; set; }

        [Range(5, 480)]
        public int DurationMinutes { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        public AppointmentStatus Status { get; set; }
            = AppointmentStatus.Pending;

        [StringLength(2000)]
        public string? ExaminationNotes { get; set; }
    }
}