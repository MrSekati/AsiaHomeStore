using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class FaultNotification
    {
        [Key]
        public int FaultNotificationID { get; set; } // Primary Key

        [Required(ErrorMessage = "Fault Report ID is required.")]
        [ForeignKey("FaultReport")]
        [Display(Name = "Fault Report ID")]
        public int FaultReportID { get; set; } // Reference to the associated fault report

        [Required(ErrorMessage = "Notification message is required.")]
        [StringLength(50, ErrorMessage = "Notification message cannot exceed 50 characters.")]
        [Display(Name = "Notification Message")]
        public string NotificationMessage { get; set; } 

        [Required(ErrorMessage = "Date sent is required.")]
        [Display(Name = "Date Sent")]
        public DateOnly DateSent { get; set; } 

        [Required(ErrorMessage = "Notification type is required.")]
        [StringLength(50, ErrorMessage = "Notification type cannot exceed 50 characters.")]
        [Display(Name = "Notification Type")]
        public string NotificationType { get; set; } // (e.g., StatusUpdate, RepairScheduled)

        // Navigation properties
        public FaultReport FaultReport { get; set; }// Navigation to the related fault report
    }
}
