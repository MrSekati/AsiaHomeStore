using System;
using System.ComponentModel.DataAnnotations;

namespace Asia.Models
{
    public class FridgeMaintenanceRequest
    {
        [Key]
        public int RequestID { get; set; } 

        // [Required]
        //public int CustomerID { get; set; } // Foreign key to link the request to a customer

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")]
        public int TechnicianID { get; set; } // Foreign key to link the request to a maintenance technician

        [Required(ErrorMessage = "Request date is required.")]
        [Display(Name = "Request Date")]
        public DateOnly RequestDate { get; set; } 

        [Display(Name = "Scheduled Date")]
        public DateOnly? ScheduledDate { get; set; } 

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } 

        [Display(Name = "Status")]
        public string Status { get; set; } // (e.g., Pending, In Progress, Completed)

        // Navigation properties 
        // public virtual Customer Customer { get; set; } // Navigation property for Customer
        public virtual MaintenanceTechnician Technician { get; set; } // Navigation property for Technician
    }
}
