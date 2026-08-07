using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public class KitapRepository : GenericRepository<Kitap>, IKitapRepository
{
    public KitapRepository(KutuphaneContext context) : base(context) { }

    private IQueryable<Kitap> Query() =>
        _dbSet.Include(k => k.Yazar).Include(k => k.Kategoriler);

    public List<Kitap> GetListWithDetails() => Query().ToList();

    public List<Kitap> SearchByName(string kelime) =>
        Query().Where(k => k.Ad.ToLower().Contains(kelime.ToLower())).ToList();

    public List<Kitap> GetByAuthor(int yazarId) =>
        Query().Where(k => k.YazarId == yazarId).ToList();

    public List<Kitap> GetByCategory(int kategoriId) =>
        Query().Where(k => k.Kategoriler.Any(c => c.Id == kategoriId)).ToList();

    public Kitap? GetByIdWithDetails(int id) =>
        Query().FirstOrDefault(k => k.Id == id);
}
