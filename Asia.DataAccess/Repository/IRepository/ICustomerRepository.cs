using Asia.Models;
using System.Collections.Generic;
namespace Asia.DataAccess.Repository.IRepository
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        void Update(Customer obj);
        Customer GetCustomerById(int id);
        IEnumerable<Customer> GetAll();
        void Add(Customer obj);
        void Remove(Customer obj);
        void Save();
       
    }
}