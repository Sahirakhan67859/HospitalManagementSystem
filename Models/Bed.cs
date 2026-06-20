using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Bed
    {
        [Key]
        public int BedID { get; set; }

        public string WardName { get; set; }

        public int BedNumber { get; set; }

        public string Status { get; set; }
    }
}