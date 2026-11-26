using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class PurchasingManager
    {
        [Key]
        public int ManagerID { get; set; } // Primary Key

        [Required(ErrorMessage = "Username is required.")]
        [MaxLength(50, ErrorMessage = "Username cannot exceed 50 characters.")]
        [Display(Name = "Username")] 
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MaxLength(50, ErrorMessage = "Password cannot exceed 50 characters.")]
        [DataType(DataType.Password)] 
        [Display(Name = "Password")] 
        public string Password { get; set; }

        /*
        [Required(ErrorMessage = "Employee ID is required.")]
        [ForeignKey("Employee")]
        public int EmployeeID { get; set; } // Foreign key to Employee

        public virtual Employee Employee { get; set; } // Navigation property for Employee
        */
    }
}
