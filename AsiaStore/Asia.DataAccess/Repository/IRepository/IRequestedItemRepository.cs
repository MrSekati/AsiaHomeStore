using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IRequestedItemRepository : IRepository<RequestedItem>
    {
        void Update(RequestedItem obj);
        void Save();
    }

}
