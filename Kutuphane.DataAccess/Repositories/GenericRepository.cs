using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;

namespace Kutuphane.DataAccess.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly KutuphaneContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(KutuphaneContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public List<T> GetList() => _dbSet.ToList();

    public T? GetById(int id) => _dbSet.Find(id);

    public void Create(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChanges();
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
        _context.SaveChanges();
    }
}
