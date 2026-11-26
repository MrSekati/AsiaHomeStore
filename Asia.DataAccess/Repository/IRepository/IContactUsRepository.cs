using Asia.Models;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IContactUsRepository : IRepository<ContactUs>

    {
        void Update(ContactUs obj);
        void Save();
    }
}