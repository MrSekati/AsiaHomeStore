using Asia.Models;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IUsersRepository : IRepository<Users>
    {
        void Update(Users obj);
        void Save();
    }

}