using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
   public class FaultReport
    {
        [Key]
        public int FaultReportID { get; set; } // Primary Key

        [Required(ErrorMessage = "Fridge ID is required.")]
        [ForeignKey("Fridge")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Reference to the fridge with the fault

        //[Required(ErrorMessage = "Customer ID is required.")]
        ////[ForeignKey("Customer")]
        ////[Display(Name = "Customer ID")]
        ////public int CustomerID { get; set; } // Reference to the customer reporting the fault

        [Required(ErrorMessage = "Fault Technician ID is required.")]
        [ForeignKey("FaultTechnician")]
        [Display(Name = "Fault Technician ID")]
        public int FaultTechnicianID { get; set; } // Reference to the assigned fault technician

        [Required(ErrorMessage = "Fault description is required.")]
        [StringLength(500, ErrorMessage = "Fault description cannot exceed 500 characters.")]
        [Display(Name = "Fault Description")]
        public string FaultDescription { get; set; } 

        [Required(ErrorMessage = "Date reported is required.")]
        [Display(Name = "Date Reported")]
        public DateOnly DateReported { get; set; } 

        [Required(ErrorMessage = "Fault status ID is required.")]
        [ForeignKey("FaultStatus")]
        [Display(Name = "Fault Status ID")]
        public int FaultStatusID { get; set; } // Reference to the current status of the fault

        // Navigation properties
        public Fridge Fridge { get; set; } 
        //public Customer Customer { get; set; } // Navigation to the customer reporting the fault
        public FaultTechnician FaultTechnician { get; set; } 
    }
}
