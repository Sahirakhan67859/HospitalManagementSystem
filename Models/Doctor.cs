using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }

        public string Name { get; set; }

        public string Specialization { get; set; }

        public string AssignedWard { get; set; }

        public string AvailabilityStatus { get; set; }

        public string Schedule { get; set; }
    }
}