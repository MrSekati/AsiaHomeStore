using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class ServiceHistory
    {
        [Key]
        [Display(Name = "Service History ID")]
        public int ServiceHistoryID { get; set; } 

        [Required(ErrorMessage = "Fridge ID is required.")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Foreign key linking to the fridge that was serviced

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")]
        public int TechnicianID { get; set; } // Foreign key linking to the technician who performed the service

        [Required(ErrorMessage = "Service date is required.")]
        [Display(Name = "Service Date")]
        public DateOnly ServiceDate { get; set; } 

        [Required(ErrorMessage = "Service type is required.")]
        [MaxLength(100, ErrorMessage = "Service type cannot exceed 100 characters.")]
        [Display(Name = "Service Type")]
        public string ServiceType { get; set; } // (e.g., Routine Maintenance, Repair)

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(100, ErrorMessage = "Description cannot exceed 100 characters.")]
        [Display(Name = "Service Description")]
        public string Description { get; set; } 

        // Navigation properties
        public virtual Fridge Fridge { get; set; } 
        public virtual MaintenanceTechnician Technician { get; set; } 
    }
}
