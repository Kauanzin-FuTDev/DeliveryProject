using System.Linq.Expressions;
using Domain.Repository;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;
public class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly AppDbContext _context;
    public BaseRepository(AppDbContext context)
    {
        _context = context;
    }

    public virtual async Task<List<T>> GetAllAsync( CancellationToken cancellationToken)
    {
        return await _context.Set<T>().ToListAsync(cancellationToken);
    }

    public virtual async Task<List<T>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await _context.Set<T>()
            .Where(e => EF.Functions.Like(EF.Property<string>(e, "Name"), $"%{name}%"))
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _context.Set<T>().FindAsync(id, cancellationToken);
    }

    public virtual async Task<List<T>> GetAllByFilter(Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken)
    {
        return await _context.Set<T>().Where(predicate).ToListAsync(cancellationToken);
    }

    public virtual async Task<bool> CreateAsync(T entity, CancellationToken cancellationToken)
    {
        await _context.Set<T>().AddAsync(entity, cancellationToken);
        return await _context.SaveChangesAsync(cancellationToken) > 0;
    }

    public virtual async Task<bool> UpdateAsync(int id ,T entity, CancellationToken cancellationToken)
    {
        var existingEntity = await _context.Set<T>().FindAsync(new object[]{id},cancellationToken);
        
       _context.Entry(existingEntity).CurrentValues.SetValues(entity);
       return await _context.SaveChangesAsync(cancellationToken) > 0;
    }

    
}