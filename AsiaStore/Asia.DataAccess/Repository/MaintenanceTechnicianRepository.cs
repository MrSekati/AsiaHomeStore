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
    public class MaintenanceTechnicianRepository : Repository<MaintenanceTechnician>, IMaintenanceTechnicianRepository
    {
        private ApplicationDbContext _db;

        public MaintenanceTechnicianRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(MaintenanceTechnician obj)
        {
            _db.MaintenanceTechnicians.Update(obj);

        }
    }

}
