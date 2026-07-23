using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

// Somut sinif: sozlesmeyi EF Core ile dolduruyor.
// Butun veritabani detayi burada sakli.
public class KitapRepository : IKitapRepository
{
    private readonly KutuphaneContext _context;

    public KitapRepository(KutuphaneContext context)
    {
        _context = context;
    }

    
    private IQueryable<Kitap> Sorgu() =>
        _context.Kitaplar
            .Include(k => k.Yazar)
            .Include(k => k.Kategoriler);

    public List<Kitap> Hepsi() => Sorgu().ToList();

    public List<Kitap> AdaGoreAra(string kelime) =>
        Sorgu().Where(k => k.Ad.ToLower().Contains(kelime.ToLower())).ToList();

    public List<Kitap> YazaraGore(int yazarId) =>
        Sorgu().Where(k => k.YazarId == yazarId).ToList();

    public List<Kitap> KategoriyeGore(int kategoriId) =>
        Sorgu().Where(k => k.Kategoriler.Any(c => c.Id == kategoriId)).ToList();

    public Kitap? Getir(int id) => Sorgu().FirstOrDefault(k => k.Id == id);

    public void Ekle(Kitap kitap)
    {
        _context.Kitaplar.Add(kitap);
        _context.SaveChanges();
    }

    public void Guncelle(Kitap kitap)
    {
        _context.Kitaplar.Update(kitap);
        _context.SaveChanges();
    }

    public void Sil(Kitap kitap)
    {
        _context.Kitaplar.Remove(kitap);
        _context.SaveChanges();
    }
}
