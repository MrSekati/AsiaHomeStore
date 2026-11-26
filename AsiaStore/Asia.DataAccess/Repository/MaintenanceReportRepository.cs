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
    public class MaintenanceReportRepository : Repository<MaintenanceReport>, IMaintenanceReportRepository
    {
        private ApplicationDbContext _db;

        public MaintenanceReportRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(MaintenanceReport obj)
        {
            _db.MaintenanceReports.Update(obj);

        }
    }

}
