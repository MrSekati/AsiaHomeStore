using Microsoft.AspNetCore.Identity;

namespace AsiaHomeStore.Areas.Identity.Data
{
    public class AsiaStoreHomeUser : IdentityUser
    {
       
        public string FirstName { get; set; }
       
        public string LastName { get; set; }
       
        public DateTime DateOfBirth { get; set; }
        
        public string IDNumber { get; set; }

        public string Role { get; set; }
       
        public string Gender { get; set; }
    }
}
