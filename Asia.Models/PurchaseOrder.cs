using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class PurchaseOrder
    {

        [Key]
        [Required(ErrorMessage = "Purchase Order ID is required.")]
        public int PurchaseOrderID { get; set; } // Primary Key

        [Required(ErrorMessage = "Supplier ID is required.")]
        [ForeignKey("Supplier")] // Foreign key to Supplier
        public int  SupplierID { get; set; }

        // Navigation property
        public virtual Supplier Supplier { get; set; }

        [Required(ErrorMessage = "Order date is required.")]
        [Display(Name = "Order Date")]
        public DateOnly OrderDate { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string Status { get; set; }
    }
}
