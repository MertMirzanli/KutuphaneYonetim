using Kutuphane.DataAccess.Repositories;
using Kutuphane.DTO;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class YazarService
{
    private readonly IYazarRepository _yazarRepo;

    public YazarService(IYazarRepository yazarRepo)
    {
        _yazarRepo = yazarRepo;
    }

    public void Ekle(string adSoyad)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new Exception("Yazar adi bos olamaz.");

        _yazarRepo.Ekle(new Yazar { AdSoyad = adSoyad });
    }

    public void Guncelle(int id, string yeniAdSoyad)
    {
        if (string.IsNullOrWhiteSpace(yeniAdSoyad))
            throw new Exception("Yazar adi bos olamaz.");

        var yazar = _yazarRepo.Getir(id) ?? throw new Exception("Yazar bulunamadi.");
        yazar.AdSoyad = yeniAdSoyad;
        _yazarRepo.Guncelle(yazar);
    }

    // VERI BUTUNLUGU KURALI:
    // Kitabin yazari zorunlu oldugu icin, kitabi olan yazar silinemez.
    // Boyle bir deneme hata verir; sahipsiz kitap olusmaz.
    public void Sil(int id)
    {
        var yazar = _yazarRepo.Getir(id) ?? throw new Exception("Yazar bulunamadi.");

        if (yazar.Kitaplar.Any())
            throw new Exception($"Bu yazarin {yazar.Kitaplar.Count} kitabi var. Yazar silinemez.");

        _yazarRepo.Sil(yazar);
    }

    public List<YazarListeDto> Hepsi() =>
        _yazarRepo.Hepsi().Select(y => new YazarListeDto
        {
            Id = y.Id,
            AdSoyad = y.AdSoyad,
            KitapSayisi = y.Kitaplar.Count
        }).ToList();
}
