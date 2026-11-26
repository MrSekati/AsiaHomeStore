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
    public class MaintenanceScheduleRepository : Repository<MaintenanceSchedule>, IMaintenanceScheduleRepository
    {
        private ApplicationDbContext _db;

        public MaintenanceScheduleRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(MaintenanceSchedule obj)
        {
            _db.MaintenanceSchedules.Update(obj);

        }
    }

}
