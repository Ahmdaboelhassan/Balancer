using Domain.IRepository;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Data;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Infrastructure.Repository;
public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbSet<T> _set;
    private readonly AppDbContext _context;

    public Repository(AppDbContext context) 
    {
        _context = context;
        _set = _context.Set<T>();
    }

    // Queries
    public  async Task<T?> Get(int id)
    {
        return await _set.FindAsync(id);
    }
    public Task<T?> Get(Expression<Func<T, bool>> criteria, params string[] includes)
    {
        var query = _set.Where(criteria);
        foreach (var item in includes)
            query = query.Include(item);

        return query.FirstOrDefaultAsync();
    }
    public Task<T?> GetFirst(params string[] includes)
    {
        var query = _set.AsNoTracking();
        foreach (var item in includes)
            query = query.Include(item);

        return query.FirstOrDefaultAsync();
    }
    public Task<T?> GetLastOrderBy<Key>(Expression<Func<T, Key>> orderBy, params string[] includes)
    {
        var query = _set.AsNoTracking(); 
        foreach (var item in includes)
            query = query.Include(item);

        return query.OrderBy(orderBy).LastOrDefaultAsync();
    }
    public Task<T?> GetLast(Expression<Func<T, bool>> criteria, params string[] includes)
    {
        var query = _set.AsNoTracking().Where(criteria); ;
        foreach (var item in includes)
            query = query.Include(item);

        return query.LastOrDefaultAsync();
    }
    public Task<List<T>> GetAll(Expression<Func<T, bool>> criteria, params string[]? includes)
    {
        var query = _set
            .Where(criteria)
            .AsNoTracking();

        foreach (var item in includes)
            query = query.Include(item);

        return query.ToListAsync();
    }
    public Task<List<T>> GetAll(params string[]? includes)
    {
        var query = _set.AsNoTracking();

        foreach (var item in includes)
            query = query.Include(item);

        return query.ToListAsync();
    }
    public Task<List<O>> SelectAll<O>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns)
    {
        var query = _set
            .Where(criteria)
            .AsNoTracking()
            .Select(columns)
            .ToListAsync();

        return query;
    }

    public Task<O?> SelectFirstOrDefault<O>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns)
    {
        return _set
            .AsNoTracking()
            .Where(criteria)
            .Select(columns)
            .FirstOrDefaultAsync();
    }

    public Task<List<O>> SelectAllOrderBy<O, k>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns, Expression<Func<T, k>> orderBy)
    {
        var query = _set
            .AsNoTracking()
            .Where(criteria)
            .OrderBy(orderBy)
            .Select(columns)
            .ToListAsync();

        return query;
    }

    public Task<List<O>> SelectAllOrderByDesc<O, K>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns, Expression<Func<T, K>> orderBy)
    {
        var query = _set
            .AsNoTracking()
            .Where(criteria)
            .OrderByDescending(orderBy)
            .Select(columns)
            .ToListAsync();

        return query;
    }

    public async Task<IEnumerable<O>> SelectSome<O, K>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns, Expression<Func<T, K>> orderBy, int pageNum, int pageSize, params string[]? includes)
    {
        var query = _set
            .AsNoTracking()
            .Where(criteria)
            .OrderByDescending(orderBy)
            .Skip((pageNum - 1) * pageSize)
            .Take(pageSize);

        foreach (var item in includes)
            query = query.Include(item);

        return await query
            .Select(columns)
            .ToListAsync();

    }

    public IQueryable<T> AsQueryable()
    {
        return _set.AsQueryable();
    }

    public async Task<IEnumerable<O>> TakeLastOrderBy<O ,K>(int takeCount , Expression<Func<T, O>> columns, Expression<Func<T, K>> orderBy)
    {
        return await _set.OrderByDescending(orderBy).Take(takeCount).Select(columns).ToListAsync();
    }
    public async Task<bool> Exists(Expression<Func<T, bool>> criteria = null)
    {
        if (criteria == null)
            return await _set.AnyAsync();

        return await _set.AnyAsync(criteria);
    }

    public Task<decimal> Sum(Expression<Func<T, bool>> criteria, Expression<Func<T, decimal>> selector)
    {
        return _set.Where(criteria).SumAsync(selector);
    }

    public Task<int> Sum( Expression<Func<T, bool>> criteria, Expression<Func<T, int>> selector)
    {
        return _set.Where(criteria).SumAsync(selector);
    }

    public Task<int> Count(Expression<Func<T, bool>> criteria)
    {
        return _set.CountAsync(criteria);
    }

    // Commands
    public async Task AddAsync(T element)
    {
        await _set.AddAsync(element);
    }

    public void Add(T element)
    {
        _set.Add(element);
    }
    public async Task AddRange(IEnumerable<T> element)
    {
        await _set.AddRangeAsync(element);
    }

    public void Update(T element)
    {
        _set.Update(element);
    }
    public void Delete(T element)
    {
        _set.Remove(element);
    }
    public void DeleteRange(IEnumerable<T> items)
    {
        _set.RemoveRange(items);
    }
    public void UpdateRange(IEnumerable<T> items)
    {
        _set.UpdateRange(items);
    }
    public async Task ExecuteUpdateAsync(Expression<Func<T, bool>> criteria , Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> update)
    {
       await _set.Where(criteria).ExecuteUpdateAsync(update);
    }

    
}
