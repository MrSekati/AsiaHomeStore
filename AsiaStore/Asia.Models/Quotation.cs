using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class Quotation
    {
        [Key]
        public int QuotationID { get; set; } 

        [Required(ErrorMessage = "Supplier ID is required.")]
        [ForeignKey("Supplier")]
        public int SupplierID { get; set; } // Foreign key to Supplier
        public virtual Supplier Supplier { get; set; } // Navigation property

        [Required(ErrorMessage = "Purchase Order ID is required.")]
        public int PurchaseOrderID { get; set; } // Foreign key to Purchase Order
        [ForeignKey("PurchaseOrderID")]
        public virtual PurchaseOrder PurchaseOrder { get; set; } // Navigation property

        [Required(ErrorMessage = "Date created is required.")]
        [Display(Name = "Date Created")]
        public DateOnly DateCreated { get; set; } 

        [Required(ErrorMessage = "Expected delivery date is required.")]
        [Display(Name = "Expected Delivery Date")]
        public DateOnly ExpectedDeliveryDate { get; set; }
        [Required(ErrorMessage = "Status is required.")]
        [MaxLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        [Display(Name = "Status")] 
        public string Status { get; set; } 

        [Required(ErrorMessage = "Total cost is required.")]
        [Range(0.01,double.MaxValue, ErrorMessage = "Total cost must be greater than zero.")]
        [Display(Name = "Total Cost")] 
        public double TotalCost { get; set; } 

        // Navigation property for the fridge items being ordered
        public virtual ICollection<OrderedItem> OrderedItems { get; set; } = new List<OrderedItem>(); 
    }
}
