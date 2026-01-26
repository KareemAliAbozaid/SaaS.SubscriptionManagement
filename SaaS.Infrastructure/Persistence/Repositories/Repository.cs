using Microsoft.EntityFrameworkCore;
using SaaS.Application.Interfaces;
using SaaS.Domain.Base;
using SaaS.Infrastructure.Persistence.SaaSDbContext;
using System.Linq.Expressions;
namespace SaaS.Infrastructure.Persistence.Repositories
{
    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;


        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }


        public async Task<T?> GetByIdAsync(Guid id)
        => await _dbSet.FirstOrDefaultAsync(x => x.Id == id);


        public async Task<IReadOnlyList<T>> GetAllAsync()
        => await _dbSet.ToListAsync();

        public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().FirstOrDefaultAsync(predicate);
        }

        public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);


        public void Update(T entity)
        => _dbSet.Update(entity);


        public void Delete(T entity)
        {
            entity.MarkAsDeleted();
            _dbSet.Update(entity);
        }
    }
}
