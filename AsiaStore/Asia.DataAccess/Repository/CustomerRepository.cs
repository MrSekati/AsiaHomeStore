using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Asia.Models;
using Asia.DataAccess.Data;
using Asia.Models;
namespace Asia.DataAccess.Repository
{
    public class CustomerRepository : Repository<Customer>, ICustomerRepository   
    {         private ApplicationDbContext _db;    
        public CustomerRepository(ApplicationDbContext db) : base(db)    
        {            
            _db = db;    
        }     
        public void Save()       
        {           
            _db.SaveChanges();    
        }         
        public void Update(Customer obj)   
        {         
            _db.Customer.Update(obj);   
        }       
        public Customer GetCustomerById(int id)   
        {           
            return _db.Customer.Find(id);   
        }      
        public IEnumerable<Customer> GetAll()   
        {            
            return _db.Customer.ToList();   
        }        
        public void Add(Customer obj)    
        {           
            _db.Customer.Add(obj);     
        }         
        public void Remove(Customer obj)     
        {          
            _db.Customer.Remove(obj);    
        }     }
}
