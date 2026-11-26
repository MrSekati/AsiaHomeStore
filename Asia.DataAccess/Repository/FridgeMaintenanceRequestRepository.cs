using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository
{
    public class FridgeMaintenanceRequestRepository : Repository<FridgeMaintenanceRequest>, IFridgeMaintenanceRequestRepository
    {
        private ApplicationDbContext _db;

        public FridgeMaintenanceRequestRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(FridgeMaintenanceRequest obj)
        {
            _db.FridgeMaintenanceRequests.Update(obj);

        }
    }

}
