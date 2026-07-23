using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public class KategoriRepository : IKategoriRepository
{
    private readonly KutuphaneContext _context;

    public KategoriRepository(KutuphaneContext context)
    {
        _context = context;
    }

    public List<Kategori> Hepsi() =>
        _context.Kategoriler.Include(c => c.Kitaplar).ToList();

    public Kategori? Getir(int id) =>
        _context.Kategoriler.Include(c => c.Kitaplar).FirstOrDefault(c => c.Id == id);

    public List<Kategori> IdlereGoreGetir(List<int> idler) =>
        _context.Kategoriler.Where(c => idler.Contains(c.Id)).ToList();

    public void Ekle(Kategori kategori)
    {
        _context.Kategoriler.Add(kategori);
        _context.SaveChanges();
    }

    public void Guncelle(Kategori kategori)
    {
        _context.Kategoriler.Update(kategori);
        _context.SaveChanges();
    }

    public void Sil(Kategori kategori)
    {
        _context.Kategoriler.Remove(kategori);
        _context.SaveChanges();
    }
}
