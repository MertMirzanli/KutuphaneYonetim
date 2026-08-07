using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public class KategoriRepository : GenericRepository<Kategori>, IKategoriRepository
{
    public KategoriRepository(KutuphaneContext context) : base(context) { }

    public List<Kategori> GetListWithBooks() =>
        _dbSet.Include(c => c.Kitaplar).ToList();

    public Kategori? GetByIdWithBooks(int id) =>
        _dbSet.Include(c => c.Kitaplar).FirstOrDefault(c => c.Id == id);

    public List<Kategori> GetByIds(List<int> idler) =>
        _dbSet.Where(c => idler.Contains(c.Id)).ToList();
}
