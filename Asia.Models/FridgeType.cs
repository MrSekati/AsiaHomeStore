using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asia.Models
{
    public class FridgeType
    {
        [Key]
        [DisplayName("Fridge Type ID")]
        public int FridgeTypeID { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Brand must not exceed 50 characters")]
        [DisplayName("Brand")]
        public string FridgeBrand { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "Serial Number must not exceed 100 characters")]
        [DisplayName("Serial Number")]
        public string FridgeSerialNumber { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Status must not exceed 50 characters")]
        [DisplayName("Status")]
        public string Status { get; set; }
    }
}
