using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class MaintenanceRecord
    {
        [Key]
        [Display(Name = "Record ID")]
        public int RecordID { get; set; } 
        [Required(ErrorMessage = "Fridge ID is required.")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Foreign key linking to the fridge being serviced

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")]
        public int MaintenanceTechnicianID { get; set; } // Foreign key linking to the technician who performed the maintenance

        [Required(ErrorMessage = "Maintenance date is required.")]
        [Display(Name = "Maintenance Date")]
        public DateOnly MaintenanceDate { get; set; }
        [Required(ErrorMessage = "Maintenance type is required.")]
        [StringLength(50, ErrorMessage = "Maintenance type cannot exceed 50 characters.")]
        [Display(Name = "Maintenance Type")]
        public string MaintenanceType { get; set; } //(e.g., Routine, Emergency)

        [Required(ErrorMessage = "Notes are required.")]
        [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters.")]
        [Display(Name = "Maintenance Notes")]
        public string Notes { get; set; } 

        // Navigation properties
        [Display(Name = "Fridge")]
        public virtual Fridge Fridge { get; set; } 

        [Display(Name = "Technician")]
        public virtual MaintenanceTechnician Technician { get; set; } 
    }
}
