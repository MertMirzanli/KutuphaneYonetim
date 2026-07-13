using Microsoft.EntityFrameworkCore;
using KutuphaneYonetim.DataAccess;
using KutuphaneYonetim.Entities;

namespace KutuphaneYonetim.Business;

// İŞ KATMANI (kurallar + transaction). Veriye DataAccess üzerinden ulaşır.
public class KitapService
{
    // Var olan bir yazara kitap ekler.
    public void Ekle(string kitapAdi, int yazarId, List<int> kategoriIdler)
    {
        using var context = new KutuphaneContext();

        var kategoriler = context.Kategoriler
            .Where(c => kategoriIdler.Contains(c.Id))
            .ToList();

        var kitap = new Kitap
        {
            Ad = kitapAdi,
            YazarId = yazarId,
            Kategoriler = kategoriler
        };

        context.Kitaplar.Add(kitap);
        context.SaveChanges();
    }

    // Yeni bir yazar oluşturup kitabı ona bağlar.
    // === PROJENİN KALBİ ===
    // Yazar ekleme + kitap ekleme TEK bir transaction içinde. Biri patlarsa
    // ikisi de geri alınır, yarım kayıt kalmaz (ACID / atomiklik).
    public void YeniYazarlaEkle(string kitapAdi, string yazarAdSoyad, List<int> kategoriIdler)
    {
        using var context = new KutuphaneContext();
        using var transaction = context.Database.BeginTransaction();
        try
        {
            var yazar = new Yazar { AdSoyad = yazarAdSoyad };
            context.Yazarlar.Add(yazar);
            context.SaveChanges();          // yazar kaydedildi, Id oluştu

            var kategoriler = context.Kategoriler
                .Where(c => kategoriIdler.Contains(c.Id))
                .ToList();

            var kitap = new Kitap
            {
                Ad = kitapAdi,
                YazarId = yazar.Id,
                Kategoriler = kategoriler
            };
            context.Kitaplar.Add(kitap);
            context.SaveChanges();          // kitap kaydedildi

            transaction.Commit();           // her şey yolunda -> onayla
        }
        catch
        {
            transaction.Rollback();         // bir yerde hata -> hepsini geri al
            throw;                          // hatayı üst katmana ilet
        }
    }

    // --- Listeleme / arama / filtreleme ---
    // Include: kitapla birlikte yazarını ve kategorilerini de getir.

    public List<Kitap> Hepsi()
    {
        using var context = new KutuphaneContext();
        return context.Kitaplar
            .Include(k => k.Yazar)
            .Include(k => k.Kategoriler)
            .ToList();
    }

    public List<Kitap> AdaGoreAra(string kelime)
    {
        using var context = new KutuphaneContext();
        return context.Kitaplar
            .Include(k => k.Yazar)
            .Include(k => k.Kategoriler)
            .Where(k => k.Ad.Contains(kelime))
            .ToList();
    }

    public List<Kitap> YazaraGore(int yazarId)
    {
        using var context = new KutuphaneContext();
        return context.Kitaplar
            .Include(k => k.Yazar)
            .Include(k => k.Kategoriler)
            .Where(k => k.YazarId == yazarId)
            .ToList();
    }

    public List<Kitap> KategoriyeGore(int kategoriId)
    {
        using var context = new KutuphaneContext();
        return context.Kitaplar
            .Include(k => k.Yazar)
            .Include(k => k.Kategoriler)
            .Where(k => k.Kategoriler.Any(c => c.Id == kategoriId))
            .ToList();
    }
}
