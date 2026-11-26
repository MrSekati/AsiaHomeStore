using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IFridgeRequestRepository : IRepository<FridgeRequest>
    {
        void Update(FridgeRequest obj);
        void Save();
    }

}
