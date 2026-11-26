using Asia.Models;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IDeliveryNoteRepository : IRepository<DeliveryNote>
    {
        void Update(DeliveryNote obj);
        void Save();
    }

}
