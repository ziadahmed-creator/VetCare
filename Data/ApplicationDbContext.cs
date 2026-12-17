using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetCare.Models;

namespace VetCare.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ClinicService> ClinicServices { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<VeterinarianAvailability> VeterinarianAvailabilities { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<VaccinationRecord> VaccinationRecords { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<ClinicSettings> ClinicSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Veterinarian>()
                .HasMany(v => v.Services)
                .WithMany();

            builder.Entity<ClinicSettings>()
                .HasIndex(c => c.DayOfWeek)
                .IsUnique();
        }
    }
}