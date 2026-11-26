using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;
using System.Collections.Generic;
using System.Linq;

namespace Asia.DataAccess.Repository
{
    public class FridgeRepository : Repository<Fridge>, IFridgeRepository
    {
        private readonly ApplicationDbContext _db;

        public FridgeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Save()
        {
            _db.SaveChanges(); // Save changes to the database
        }

        public void Update(Fridge obj)
        {
            _db.Fridge.Update(obj); // Update the fridge entity
        }

        public Fridge GetFridgeById(int id)
        {
            return _db.Fridge.Find(id); // Retrieve a fridge by its ID
        }

        public IEnumerable<Fridge> GetAll()
        {
            return _db.Fridge.ToList(); // Retrieve all fridges
        }

        public void Add(Fridge obj)
        {
            _db.Fridge.Add(obj); // Add a new fridge entity
        }

        public void Remove(Fridge obj)
        {
            _db.Fridge.Remove(obj);
        }
    }
}
