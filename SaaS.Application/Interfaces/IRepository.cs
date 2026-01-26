using SaaS.Domain.Base;
using System.Linq.Expressions;

namespace SaaS.Application.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        // Read
        Task<T?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate);


        // Create
        Task AddAsync(T entity);


        // Update
        void Update(T entity);


        // Delete (Soft Delete)
        void Delete(T entity);
    }
}
