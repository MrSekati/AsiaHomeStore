using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;

namespace Asia.DataAccess.Repository
{
    public class FaultNotificationRepository : Repository<FaultNotification>, IFaultNotificationRepository
    {
        private readonly ApplicationDbContext _db;

        public FaultNotificationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        // Saves changes to the database
        public void Save()
        {
            _db.SaveChanges();
        }

        // Updates an existing FaultNotification
        public void Update(FaultNotification obj)
        {
            // DBset
            _db.FaultNotifications.Update(obj);
        }
    }
}
