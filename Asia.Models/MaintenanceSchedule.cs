using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Asia.Models
{
    public class MaintenanceSchedule
    {
        [Key]
        [Display(Name = "Schedule ID")]
        public int ScheduleID { get; set; } // Unique identifier for the maintenance schedule

        [Required(ErrorMessage = "Fridge ID is required.")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Foreign key linking to the fridge being scheduled for maintenance

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")]
        public int MaintenanceTechnicianID { get; set; } // Correctly referenced foreign key

        [Required(ErrorMessage = "Scheduled date is required.")]
        [Display(Name = "Scheduled Date")]
        public DateOnly ScheduledDate { get; set; }

        [Required(ErrorMessage = "Frequency is required.")]
        [StringLength(50, ErrorMessage = "Frequency cannot exceed 50 characters.")]
        [Display(Name = "Frequency")]
        public string Frequency { get; set; } // (e.g., Weekly, Monthly, Quarterly)

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        [Display(Name = "Status")]
        public string Status { get; set; } //  (e.g., Active, Completed)

        // Navigation properties
        public virtual Fridge Fridge { get; set; }
        public virtual MaintenanceTechnician Technician { get; set; }
    }
}
