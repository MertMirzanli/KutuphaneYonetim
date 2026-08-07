using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public class YazarRepository : GenericRepository<Yazar>, IYazarRepository
{
    public YazarRepository(KutuphaneContext context) : base(context) { }

    public List<Yazar> GetListWithBooks() =>
        _dbSet.Include(y => y.Kitaplar).ToList();

    public Yazar? GetByIdWithBooks(int id) =>
        _dbSet.Include(y => y.Kitaplar).FirstOrDefault(y => y.Id == id);
}
