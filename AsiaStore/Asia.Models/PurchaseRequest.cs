using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class PurchaseRequest
    {
        [Key]
        [Required(ErrorMessage = "Request ID is required.")]
        public int RequestID { get; set; } 

        [Required(ErrorMessage = "Manager ID is required.")]
        [ForeignKey("PurchasingManager")]
        public int ManagerID { get; set; } // Foreign key to Purchasing Manager

        public virtual PurchasingManager PurchasingManager { get; set; } 

        [Required(ErrorMessage = "Creation date is required.")]
        [Display(Name = "Date Created")]
        public DateOnly DateCreated { get; set; } 

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string Status { get; set; }

        public virtual ICollection<RequestedItem> RequestedItems { get; set; } = new List<RequestedItem>(); 
    }
}
