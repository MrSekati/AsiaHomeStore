using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class RepairSchedule
    {
        [Key]
        public int RepairScheduleID { get; set; } 

        [Required(ErrorMessage = "Fridge ID is required.")]
        [Display(Name = "Fridge ID")] 
        public int FridgeID { get; set; } // Foreign key linking to the fridge being repaired

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")] 
        public int TechnicianID { get; set; } // Foreign key linking to the technician assigned to the repair

        [Required(ErrorMessage = "Scheduled date is required.")]
        [Display(Name = "Scheduled Date")] 
        public DateOnly ScheduledDate { get; set; } 

        [Required(ErrorMessage = "Repair type is required.")]
        [MaxLength(50, ErrorMessage = "Repair type cannot exceed 50 characters.")]
        [Display(Name = "Repair Type")] 
        public string RepairType { get; set; } // (e.g., Electrical, Mechanical)

        [Required(ErrorMessage = "Status is required.")]
        [MaxLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        [Display(Name = "Status")] 
        public string Status { get; set; } // (e.g., Scheduled, Completed)

        // Navigation properties
        public virtual Fridge Fridge { get; set; } 
        public virtual MaintenanceTechnician Technician { get; set; } 
    }
}
