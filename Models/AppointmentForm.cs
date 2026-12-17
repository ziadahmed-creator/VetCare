using System.ComponentModel.DataAnnotations;

namespace VetCare.Models
{
    public class AppointmentForm
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int PetId { get; set; }

        [Range(1, int.MaxValue)]
        public int VeterinarianId { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicServiceId { get; set; }

        [Required]
        public DateTime AppointmentDateTime { get; set; }
    }
}
