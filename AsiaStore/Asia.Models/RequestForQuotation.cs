using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
     public class RequestForQuotation
    {
        [Key]
        [Display(Name = "RFQ ID")]
        public int RFQID { get; set; }

        [Required(ErrorMessage = "Manager ID is required.")]
        [ForeignKey("PurchasingManager")]
        [Display(Name = "Manager ID")]
        public int ManagerID { get; set; } // Foreign Key to PurchasingManager

        // Navigation property for the Purchasing Manager
        public PurchasingManager PurchasingManager { get; set; }

        [Required(ErrorMessage = "Date Sent is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Sent")]
        public DateTime DateSent { get; set; } // Changed to DateTime for broader compatibility

        [Required(ErrorMessage = "Deadline is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Deadline")]
        [CustomValidation(typeof(RequestForQuotation), nameof(ValidateDeadline))]
        public DateTime Deadline { get; set; } // Changed to DateTime for broader compatibility

        // Navigation property for the items included in the RFQ
        public virtual ICollection<RFQItem> RFQItems { get; set; } = new List<RFQItem>();

        [MaxLength(100, ErrorMessage = "Description can't be longer than 100 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        // Custom validation method to ensure Deadline is after DateSent
        public static ValidationResult ValidateDeadline(DateTime deadline, ValidationContext context)
        {
            var instance = context.ObjectInstance as RequestForQuotation;
            if (instance != null && deadline <= instance.DateSent)
            {
                return new ValidationResult("Deadline must be after the Date Sent.");
            }
            return ValidationResult.Success;
        }

    }
}
