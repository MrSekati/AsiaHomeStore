using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository
{

    public class ContactUsRepository : Repository<ContactUs>, IContactUsRepository
         {
            private ApplicationDbContext _db;

            public ContactUsRepository(ApplicationDbContext db) : base(db)
            {
                _db = db;
            }
            public void Save()
            {
                _db.SaveChanges();

            }

            public void Update(ContactUs obj)
            {
                _db.contactUs.Update(obj);

            }
        
         }
}
