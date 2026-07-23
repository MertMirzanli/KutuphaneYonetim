using Kutuphane.DataAccess.Repositories;
using Kutuphane.DTO;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class KategoriService
{
    private readonly IKategoriRepository _kategoriRepo;

    public KategoriService(IKategoriRepository kategoriRepo)
    {
        _kategoriRepo = kategoriRepo;
    }

    public void Ekle(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new Exception("Kategori adi bos olamaz.");

        _kategoriRepo.Ekle(new Kategori { Ad = ad });
    }

    public void Guncelle(int id, string yeniAd)
    {
        if (string.IsNullOrWhiteSpace(yeniAd))
            throw new Exception("Kategori adi bos olamaz.");

        var kategori = _kategoriRepo.Getir(id) ?? throw new Exception("Kategori bulunamadi.");
        kategori.Ad = yeniAd;
        _kategoriRepo.Guncelle(kategori);
    }

    
    public void Sil(int id)
    {
        var kategori = _kategoriRepo.Getir(id) ?? throw new Exception("Kategori bulunamadi.");

        if (kategori.Kitaplar.Any())
            throw new Exception($"Bu kategoride {kategori.Kitaplar.Count} kitap var. Once kitaplardan cikarin.");

        _kategoriRepo.Sil(kategori);
    }

    public List<KategoriListeDto> Hepsi() =>
        _kategoriRepo.Hepsi().Select(c => new KategoriListeDto
        {
            Id = c.Id,
            Ad = c.Ad
        }).ToList();
}
