using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class FridgeRequest
    {
        [Key]
        public int RequestID { get; set; } 

        //[Required(ErrorMessage = "Customer ID is required.")]
        //[Display(Name = "Customer ID")]
        //public int CustomerID { get; set; } // Foreign key linking to the customer making the request

        [Required(ErrorMessage = "Fridge Type ID is required.")]
        [Display(Name = "Fridge Type ID")]
        public int FridgeTypeID { get; set; } // Foreign key linking to the type of fridge requested

        [Required(ErrorMessage = "Request date is required.")]
        [Display(Name = "Request Date")]
        public DateOnly RequestDate { get; set; } 

        
        [Required(ErrorMessage = "Request status is required.")]
        [StringLength(50, ErrorMessage = "Request status cannot exceed 50 characters.")]
        [Display(Name = "Request Status")]
        public string RequestStatus { get; set; } // (e.g., Pending, Approved, Denied)

        [Required(ErrorMessage = "Notes are required.")]
        [StringLength(100, ErrorMessage = "Notes cannot exceed 100 characters.")]
        [Display(Name = "Notes")]
        public string Notes { get; set; } // Additional notes or comments regarding the request

        // Navigation properties
        // public virtual Customer Customer { get; set; } // Navigation property for Customer
        public virtual FridgeType FridgeType { get; set; } // Navigation proper
    }
}
