using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot be longer than 50 characters.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "ID number is required.")]
        [StringLength(20, ErrorMessage = "ID number cannot be longer than 20 characters.")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "ID number must be numeric.")]
        public string IDNumber { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [StringLength(100, ErrorMessage = "Email cannot be longer than 100 characters.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email address.")]
        
        public string Email { get; set; }

        [StringLength(15, ErrorMessage = "Phone number cannot be longer than 15 characters.")]
        [RegularExpression(@"^\+?1?\d{9,15}$", ErrorMessage = "Phone number must be in the format: '+999999999'. Up to 15 digits allowed.")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Street address is required.")]
        [StringLength(255, ErrorMessage = "Street address cannot be longer than 255 characters.")]
        public string StreetAddress { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(100, ErrorMessage = "City cannot be longer than 100 characters.")]
        public string City { get; set; }

        [Required(ErrorMessage = "Province is required.")]
        [StringLength(100, ErrorMessage = "Province cannot be longer than 100 characters.")]
        public string Province { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        
        public string Gender { get; set; }
    }

}
