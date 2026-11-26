using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class DeliveryNote
    {
        [Key]
        public int DeliveryNoteID { get; set; } // Primary Key

        [Required]
        [ForeignKey("PurchaseOrder")]
        [Display(Name = "Purchase Order ID")]
        public int PurchaseOrderID { get; set; } // Foreign key to PurchaseOrder

        [Required(ErrorMessage = "Delivery Date is required.")]
        [Display(Name = "Delivery Date")]
        public DateOnly DeliveryDate { get; set; } 

        [Required(ErrorMessage = "Delivery Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        [Display(Name = "Delivery Status")]
        public string Status { get; set; } 
        [StringLength(100, ErrorMessage = "Remarks cannot exceed 100 characters.")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }
    }
}
