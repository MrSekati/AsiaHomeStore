using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;

namespace Asia.DataAccess.Repository
{
    public class FridgeTypeRepository : Repository<FridgeType>, IFridgeTypeRepository
    {
        private readonly ApplicationDbContext _db;

        public FridgeTypeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        // Saves changes to the database
        public void Save()
        {
            _db.SaveChanges();
        }

        // Updates an existing Fridgetype
        public void Update(FridgeType obj)
        {
            // DBset
            _db.FridgeTypes.Update(obj);
        }
    }
}
