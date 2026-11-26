using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class MaintenanceTechnician
    {
        [Key]
        [Display(Name = "Technician ID")]
        public int MaintenanceTechnicianID { get; set; } 

        [Required(ErrorMessage = "Technician's name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } 

        [Required(ErrorMessage = "Contact number is required.")]
        [Phone(ErrorMessage = "Invalid contact number format.")]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; } 
        [Required(ErrorMessage = "Hire date is required.")]
        [Display(Name = "Date Hired")]
        public DateOnly DateHired { get; set; } 

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        [Display(Name = "Status")]
        public string Status { get; set; } // (e.g., Available, On Duty, Off Duty)

        // Navigation properties
        public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } 
        public virtual ICollection<MaintenanceSchedule> MaintenanceSchedules { get; set; } 
    }
}
