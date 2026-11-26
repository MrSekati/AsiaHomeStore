using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asia.Models
{
    public class MaintenanceReport
    {
        [Key]
        [Display(Name = "Report ID")]
        public int ReportID { get; set; } // Unique identifier for the maintenance report

        [Required(ErrorMessage = "Technician ID is required.")]
        [Display(Name = "Technician ID")]
        public int TechnicianID { get; set; } // Foreign key linking to the technician who generated the report

        [Required(ErrorMessage = "Report date is required.")]
        [Display(Name = "Report Date")]
        public DateTime ReportDate { get; set; } 

        [Required(ErrorMessage = "Fridge ID is required.")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Foreign key linking to the fridge related to the report

        [Required(ErrorMessage = "Summary is required.")]
        [StringLength(250, ErrorMessage = "Summary cannot exceed 250 characters.")]
        [Display(Name = "Summary")]
        public string Summary { get; set; } 
        // Navigation properties
        public virtual MaintenanceTechnician Technician { get; set; }
        public virtual Fridge Fridge { get; set; } 
    }
}
