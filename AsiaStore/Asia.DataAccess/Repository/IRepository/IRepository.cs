using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Asia.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        // Retrieves all entities
        IEnumerable<T> GetAll();

        // Retrieves a single entity based on a filter expression
        T Get(Expression<Func<T, bool>> filter);

        // Adds a new entity to the database
        void Add(T entity);

        // Updates an existing entity
        //  void Update(T entity); // Uncommented for entity updates

        // Removes an entity from the database
        void Remove(T entity);

        // Removes a range of entities from the database
        void RemoveRange(IEnumerable<T> entity);
    }
}
