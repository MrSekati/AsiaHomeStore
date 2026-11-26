using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class OrderedItem
    {
        [Key]
        public int OrderedItemID { get; set; } // Primary Key

        [Required(ErrorMessage = "Order ID is required.")]
        [StringLength(50, ErrorMessage = "Order ID cannot exceed 50 characters.")]
        [Display(Name = "Order ID")]
        public string OrderID { get; set; }

        [Required(ErrorMessage = "Purchase Order ID is required.")]
        [ForeignKey("PurchaseOrder")]
        [Display(Name = "Purchase Order ID")]
        public int PurchaseOrderID { get; set; } // Foreign key to PurchaseOrder

        [Required(ErrorMessage = "Quotation ID is required.")]
        [ForeignKey("Quotation")]
        [Display(Name = "Quotation ID")]
        public int QuotationID { get; set; } // Foreign key to Quotation

        [Required(ErrorMessage = "Fridge ID is required.")]
        [ForeignKey("Fridge")]
        [Display(Name = "Fridge ID")]
        public int FridgeID { get; set; } // Foreign key to Fridge

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }
    }
}
