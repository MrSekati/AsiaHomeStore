using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IMaintenanceTechnicianRepository : IRepository<MaintenanceTechnician>
    {
        void Update(MaintenanceTechnician obj);
        void Save();
    }

}
