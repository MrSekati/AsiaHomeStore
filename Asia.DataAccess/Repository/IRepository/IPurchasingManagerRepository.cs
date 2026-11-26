using Asia.Models;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IPurchasingManagerRepository : IRepository<PurchasingManager>
    {
        void Update(PurchasingManager obj);
        void Save();
    }

}
