using System.Linq.Expressions;
using HomeGuard.Core.Interfaces;
using HomeGuard.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace HomeGuard.Repository.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, params string[] includes)
        => await ApplyIncludes(_dbSet, includes)
            .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public async Task<IReadOnlyList<T>> GetAllAsync(params string[] includes)
        => await ApplyIncludes(_dbSet.AsNoTracking(), includes).ToListAsync();

    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        params string[] includes)
        => await ApplyIncludes(_dbSet.AsNoTracking(), includes)
            .Where(predicate)
            .ToListAsync();

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AnyAsync(predicate);

    public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate is null
            ? await _dbSet.CountAsync()
            : await _dbSet.CountAsync(predicate);

    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Delete(T entity)
        => _dbSet.Remove(entity);

    private static IQueryable<T> ApplyIncludes(IQueryable<T> query, string[] includes)
    {
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return query;
    }
}
