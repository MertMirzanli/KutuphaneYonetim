using Microsoft.EntityFrameworkCore;
using Kutuphane.DataAccess.Context;
using Kutuphane.DataAccess.Repositories;
using Kutuphane.DTO;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class KitapService
{
    private readonly KutuphaneContext _context;
    private readonly IKitapRepository _kitapRepo;
    private readonly IKategoriRepository _kategoriRepo;

    public KitapService(KutuphaneContext context,
                        IKitapRepository kitapRepo,
                        IKategoriRepository kategoriRepo)
    {
        _context = context;
        _kitapRepo = kitapRepo;
        _kategoriRepo = kategoriRepo;
    }

       public void Ekle(KitapEkleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Ad))
            throw new Exception("Kitap adi bos olamaz.");

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            int yazarId = dto.YazarId;

            // YazarId 0 ise yeni yazar olustur
            if (yazarId == 0)
            {
                if (string.IsNullOrWhiteSpace(dto.YeniYazarAdSoyad))
                    throw new Exception("Yeni yazar adi bos olamaz.");

                var yeniYazar = new Yazar { AdSoyad = dto.YeniYazarAdSoyad };
                _context.Yazarlar.Add(yeniYazar);
                _context.SaveChanges();      // yazar kaydedildi, Id olustu
                yazarId = yeniYazar.Id;
            }

            var kategoriler = _kategoriRepo.IdlereGoreGetir(dto.KategoriIdler);

            var kitap = new Kitap
            {
                Ad = dto.Ad,
                YazarId = yazarId,
                Kategoriler = kategoriler
            };
            _kitapRepo.Ekle(kitap);          // kitap kaydedildi

            transaction.Commit();            // her sey yolunda -> onayla
        }
        catch
        {
            transaction.Rollback();          // hata -> hepsini geri al
            throw;
        }
    }

    public void Guncelle(int id, string yeniAd, int yeniYazarId, List<int> kategoriIdler)
    {
        var kitap = _kitapRepo.Getir(id) ?? throw new Exception("Kitap bulunamadi.");

        kitap.Ad = yeniAd;
        kitap.YazarId = yeniYazarId;
        kitap.Kategoriler = _kategoriRepo.IdlereGoreGetir(kategoriIdler);

        _kitapRepo.Guncelle(kitap);
    }

    public void Sil(int id)
    {
        var kitap = _kitapRepo.Getir(id) ?? throw new Exception("Kitap bulunamadi.");
        _kitapRepo.Sil(kitap);
    }

    // Listeleme: entity'yi degil, DTO'yu doneriz.
    public List<KitapListeDto> Hepsi() => Cevir(_kitapRepo.Hepsi());
    public List<KitapListeDto> AdaGoreAra(string k) => Cevir(_kitapRepo.AdaGoreAra(k));
    public List<KitapListeDto> YazaraGore(int id) => Cevir(_kitapRepo.YazaraGore(id));
    public List<KitapListeDto> KategoriyeGore(int id) => Cevir(_kitapRepo.KategoriyeGore(id));

    // Entity -> DTO donusumu
    private List<KitapListeDto> Cevir(List<Kitap> kitaplar) =>
        kitaplar.Select(k => new KitapListeDto
        {
            Id = k.Id,
            KitapAdi = k.Ad,
            YazarAdi = k.Yazar.AdSoyad,
            Kategoriler = string.Join(", ", k.Kategoriler.Select(c => c.Ad))
        }).ToList();
}
