using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class RequestedItem
    {
        [Key]
        public int RequestedItemID { get; set; } // Primary Key



        [Required(ErrorMessage = "Fridge Type ID is required.")]
        [ForeignKey("Fridge")]
        [Display(Name = "Fridge Type ID")]
        public int FridgeTypeID { get; set; } // Foreign key to Fridge

        public virtual Fridge Fridge { get; set; } // Navigation property

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100.")]
        [Display(Name = "Requested Quantity")]
        public int Quantity { get; set; } 

        [Required(ErrorMessage = "Estimated cost is required.")]
        [DataType(DataType.Currency, ErrorMessage = "Please enter a valid currency value.")]
        [Display(Name = "Estimated Cost")]
        public double EstimatedCost { get; set; } 
    }
}
