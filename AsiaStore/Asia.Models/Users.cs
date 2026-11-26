

using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Asia.Models
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
       [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string IDNumber { get; set; }
        
        public string Role { get; set; }
        [Required]
        public string Gender { get; set; }
        [Display(Name = "Remember ME?")]
        public bool RememberMe { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        
        public string AddressLine2 { get; set; }
        [Required]
        public string PostalCode { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string ConfirmPassword { get; set; }

     






    }
}
