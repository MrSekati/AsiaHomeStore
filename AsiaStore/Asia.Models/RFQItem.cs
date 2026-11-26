using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class RFQItem
    {
        [Key]
        [Display(Name = "RFQ Item ID")]
        public int RFQItemID { get; set; } // Primary Key

        [Required(ErrorMessage = "RFQ ID is required.")]
        [ForeignKey("RequestForQuotation")]
        [Display(Name = "RFQ ID")]
        public int RFQID { get; set; } // Foreign key to RequestForQuotation

        public virtual RequestForQuotation RequestForQuotation { get; set; } // Navigation property

        [Required(ErrorMessage = "Fridge Type ID is required.")]
        [ForeignKey("FridgeType")]
        [Display(Name = "Fridge Type ID")]
        public int FridgeTypeID { get; set; } // Foreign key to FridgeType

        public virtual FridgeType FridgeType { get; set; } // Navigation property

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }
    }
}
