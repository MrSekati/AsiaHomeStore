using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asia.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Supplier Name is required.")]
        [StringLength(50, ErrorMessage = "Supplier Name cannot exceed 50 characters.")]
        [Display(Name = "Supplier Name")]
        public string SupplierName { get; set; }

        [Required(ErrorMessage = "Company Name is required.")]
        [StringLength(50, ErrorMessage = "Company Name cannot exceed 50 characters.")]
        [Display(Name = "Company Name")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Contact Person is required.")]
        [StringLength(50, ErrorMessage = "Contact Person cannot exceed 50 characters.")]
        [Display(Name = "Contact Person")]
        public string ContactName { get; set; }

        [Required(ErrorMessage = "Contact Phone Number is required.")]
        [StringLength(50, ErrorMessage = "Contact Phone Number cannot exceed 50 characters.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [Display(Name = "Contact Phone Number")]
        public string ContactPhone { get; set; }

        [Required(ErrorMessage = "Email Address is required.")]
        [StringLength(50, ErrorMessage = "Email Address cannot exceed 50 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [StringLength(100, ErrorMessage = "Street Address cannot exceed 100 characters.")]
        [Display(Name = "Street Address")]
        public string Address { get; set; }

        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters.")]
        [Display(Name = "City")]
        public string City { get; set; }

        [StringLength(50, ErrorMessage = "Province/State cannot exceed 50 characters.")]
        [Display(Name = "Province/State")]
        public string Province { get; set; }

        [StringLength(20, ErrorMessage = "Postal Code cannot exceed 20 characters.")]
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; }

        [StringLength(50, ErrorMessage = "Country cannot exceed 50 characters.")]
        [Display(Name = "Country")]
        public string Country { get; set; }

        [StringLength(100, ErrorMessage = "Additional Notes cannot exceed 100 characters.")]
        [Display(Name = "Additional Notes")]
        public string Notes { get; set; }
    }
}
