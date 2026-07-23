using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public class YazarRepository : IYazarRepository
{
    private readonly KutuphaneContext _context;

    public YazarRepository(KutuphaneContext context)
    {
        _context = context;
    }

    public List<Yazar> Hepsi() =>
        _context.Yazarlar.Include(y => y.Kitaplar).ToList();

    public Yazar? Getir(int id) =>
        _context.Yazarlar.Include(y => y.Kitaplar).FirstOrDefault(y => y.Id == id);

    public void Ekle(Yazar yazar)
    {
        _context.Yazarlar.Add(yazar);
        _context.SaveChanges();
    }

    public void Guncelle(Yazar yazar)
    {
        _context.Yazarlar.Update(yazar);
        _context.SaveChanges();
    }

    public void Sil(Yazar yazar)
    {
        _context.Yazarlar.Remove(yazar);
        _context.SaveChanges();
    }
}
