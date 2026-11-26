using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IMaintenanceRecordRepository : IRepository<MaintenanceRecord>
    {
        void Update(MaintenanceRecord obj);
        void Save();
    }

}
