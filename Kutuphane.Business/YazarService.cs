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

    public void Create(string adSoyad)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new Exception("Yazar adi bos olamaz.");

        _yazarRepo.Create(new Yazar { AdSoyad = adSoyad });
    }

    public void Update(int id, string yeniAdSoyad)
    {
        if (string.IsNullOrWhiteSpace(yeniAdSoyad))
            throw new Exception("Yazar adi bos olamaz.");

        var yazar = _yazarRepo.GetById(id) ?? throw new Exception("Yazar bulunamadi.");
        yazar.AdSoyad = yeniAdSoyad;
        _yazarRepo.Update(yazar);
    }

    public void Delete(int id)
    {
        var yazar = _yazarRepo.GetByIdWithBooks(id) ?? throw new Exception("Yazar bulunamadi.");

        if (yazar.Kitaplar.Any())
            throw new Exception($"Bu yazarin {yazar.Kitaplar.Count} kitabi var. Yazar silinemez.");

        _yazarRepo.Delete(yazar);
    }

    public List<YazarListeDto> GetList() =>
        _yazarRepo.GetListWithBooks().Select(y => new YazarListeDto
        {
            Id = y.Id,
            AdSoyad = y.AdSoyad,
            KitapSayisi = y.Kitaplar.Count
        }).ToList();
}
