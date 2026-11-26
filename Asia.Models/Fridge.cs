using System;
using System.ComponentModel.DataAnnotations;

namespace Asia.Models
{
    public class Fridge
    {
        [Key]
        public int FridgeID { get; set; } // Unique identifier for each fridge

        [Required]
        [StringLength(100)]
        public string Brand { get; set; } // Brand of the fridge

        [Required]
        [StringLength(100)]
        public string Model { get; set; } // Model of the fridge

        [Required]
        public int CapacityLiters { get; set; } // Capacity in liters

        [Required]
        [StringLength(50)]
        public string Color { get; set; } // Color of the fridge

        [Required]
        [Range(0, double.MaxValue)] // Price must be a non-negative value
        public decimal Price { get; set; } // Price of the fridge

        [DataType(DataType.Date)]
        [Required]
        public DateTime DateOfManufacture { get; set; } // Date of manufacture
        public string ImagePath { get; set; }
    }
}
