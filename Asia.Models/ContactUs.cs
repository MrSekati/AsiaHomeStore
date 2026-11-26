using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.Models
{
    public class ContactUs
    {
         
        [Key]
        public int MessageId { get; set; }
        public string FirstName { get; set; }
            
        public string Email { get; set; }
        public string Message { get; set; }

    }
}
