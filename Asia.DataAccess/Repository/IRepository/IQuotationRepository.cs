using Asia.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IQuotationRepository : IRepository<Quotation>
    {
        void Update(Quotation obj);
        void Save();
    }

}
