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
    public class FaultTechnicianRepository : Repository<FaultTechnician>, IFaultTechnicianRepository
    {
        private ApplicationDbContext _db;

        public FaultTechnicianRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(FaultTechnician obj)
        {
            _db.FaultTechnicians.Update(obj);

        }
    }

}
