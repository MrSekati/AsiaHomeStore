using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;

namespace Asia.DataAccess.Repository
{
    public class PurchasingManagerRepository : Repository<PurchasingManager>, IPurchasingManagerRepository
    {
        private ApplicationDbContext _db;

        public PurchasingManagerRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }
        public void Save()
        {
            _db.SaveChanges();

        }

        public void Update(PurchasingManager obj)
        {
            _db.PurchasingManagers.Update(obj);

        }
    }

}
