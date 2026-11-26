using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
   public class FridgeServiceRecord
    {
        [Key]
        public int ServiceRecordID { get; set; } 

        [Required(ErrorMessage = "Fridge ID is required.")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Foreign key linking to the fridge serviced

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")]
        public int TechnicianID { get; set; } // Foreign key linking to the technician who performed the service

        [Required(ErrorMessage = "Service date is required.")]
        [Display(Name = "Service Date")]
        public DateOnly ServiceDate { get; set; }

        [Required(ErrorMessage = "Service type is required.")]
        [StringLength(50, ErrorMessage = "Service type cannot exceed 50 characters.")]
        [Display(Name = "Service Type")]
        public string ServiceType { get; set; } //(e.g., Repair, Maintenance, Installation)

        [Required(ErrorMessage = "Service description is required.")]
        [StringLength(250, ErrorMessage = "Service description cannot exceed 250 characters.")]
        [Display(Name = "Service Description")]
        public string ServiceDescription { get; set; } 

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        [Display(Name = "Status")]
        public string Status { get; set; } //(e.g., Completed, In Progress)

        // Navigation properties 
      public virtual Fridge Fridge { get; set; } // Navigation property for the Fridge
       public virtual MaintenanceTechnician Technician { get; set; } 
    }
}
