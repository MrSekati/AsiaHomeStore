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
    public class FaultReportRepository : Repository<FaultReport>, IFaultReportRepository
    {
        private ApplicationDbContext _db;

        public FaultReportRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(FaultReport obj)
        {
            _db.FaultReports.Update(obj);

        }
    }

}
