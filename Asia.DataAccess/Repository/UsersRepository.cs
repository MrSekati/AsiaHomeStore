using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Asia.Models;



namespace Asia.DataAccess.Repository
{
    public class UsersRepository : Repository<Users>, IUsersRepository
    {
        private ApplicationDbContext _db;

        public UsersRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(Users obj)
        {
            _db.users.Update(obj);

        }

    }
}
