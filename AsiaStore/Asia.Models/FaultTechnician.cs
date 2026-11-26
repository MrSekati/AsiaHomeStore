using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class FaultTechnician
    {
        [Key]
        public int FaultTechnicianID { get; set; } // Unique identifier for the fault technician

        [Required(ErrorMessage = "Technician's name is required.")]
        [StringLength(50, ErrorMessage = "Technician's name cannot exceed 50 characters.")]
        [Display(Name = "Technician Name")]
        public string Name { get; set; } 

        [Required(ErrorMessage = "Contact number is required.")]
        [Phone(ErrorMessage = "Please enter a valid contact number.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } 

        [Required(ErrorMessage = "Date hired is required.")]
        [Display(Name = "Date Hired")]
        public DateOnly DateHired { get; set; } 

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; } // (e.g., Available, On Duty, Off Duty)

        // Navigation properties
        public ICollection<FaultReport> FaultReports { get; set; } // List of fault reports assigned to the technician
        public ICollection<RepairSchedule> RepairSchedules { get; set; } // List of repair schedules assigned to the technician

        public FaultTechnician()
        {
            FaultReports = new List<FaultReport>(); //  avoid null reference
            RepairSchedules = new List<RepairSchedule>(); //  to avoid null reference
        }
    }
}
