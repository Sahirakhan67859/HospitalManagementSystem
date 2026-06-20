using System.Data.Entity;

namespace HospitalManagementSystem.Models
{
    public class HospitalContext : DbContext
    {
        public HospitalContext() : base("HospitalContext")
        {
        }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<Doctor> Doctors { get; set; }

        public DbSet<Bed> Beds { get; set; }

        public DbSet<Admission> Admissions { get; set; }
    }
}