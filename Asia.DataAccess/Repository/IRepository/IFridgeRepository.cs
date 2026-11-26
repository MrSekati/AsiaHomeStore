using Asia.Models;
using System.Collections.Generic;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IFridgeRepository
    {
        IEnumerable<Fridge> GetAll();
        Fridge GetFridgeById(int id);
        void Add(Fridge obj);
        void Update(Fridge obj);
        void Remove(Fridge obj);
        void Save();
    }
}
