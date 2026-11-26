using System;
using System.ComponentModel.DataAnnotations;

namespace Asia.Models
{
    public class FridgeFault
    {
        [Key]
        public int FridgeFaultID { get; set; } // Unique identifier for the fridge fault

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(100, ErrorMessage = "Description cannot exceed 100 characters.")]
        [Display(Name = "Fault Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Date reported is required.")]
        [Display(Name = "Date Reported")]
        public DateTime DateReported { get; set; }

        [Display(Name = "Date Resolved")]
        public DateTime? DateResolved { get; set; } // Nullable for unresolved faults

        // Foreign keys 
        [Required(ErrorMessage = "Fridge is required.")]
        public int FridgeID { get; set; } // Foreign key to the fridge associated with the fault

        //[Required(ErrorMessage = "Customer is required.")]
       // public int CustomerID { get; set; } // Foreign key to the customer reporting the fault

        [Required(ErrorMessage = "Technician is required.")]
        public int FaultTechnicianID { get; set; } // Foreign key to the technician assigned to the fault

        // Navigation properties
        [Display(Name = "Fridge")]
        public virtual Fridge Fridge { get; set; } // Navigation property for the related fridge

       
        // [Display(Name = "Customer")]
        // public virtual Customer Customer { get; set; } // Navigation property for the reporting customer

        [Display(Name = "Technician")]
        public virtual FaultTechnician FaultTechnician { get; set; } // Navigation property for the assigned technician
    }
}
