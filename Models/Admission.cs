using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Admission
    {
        [Key]
        public int AdmissionID { get; set; }

        public int PatientID { get; set; }

        public int DoctorID { get; set; }

        public int BedID { get; set; }

        public DateTime AdmissionDate { get; set; }

        public DateTime? DischargeDate { get; set; }

        public string AdmissionSource { get; set; }

        public string Status { get; set; }
    }
}