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

    public void Create(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new Exception("Kategori adi bos olamaz.");

        _kategoriRepo.Create(new Kategori { Ad = ad });
    }

    public void Update(int id, string yeniAd)
    {
        if (string.IsNullOrWhiteSpace(yeniAd))
            throw new Exception("Kategori adi bos olamaz.");

        var kategori = _kategoriRepo.GetById(id) ?? throw new Exception("Kategori bulunamadi.");
        kategori.Ad = yeniAd;
        _kategoriRepo.Update(kategori);
    }

    public void Delete(int id)
    {
        var kategori = _kategoriRepo.GetByIdWithBooks(id) ?? throw new Exception("Kategori bulunamadi.");

        if (kategori.Kitaplar.Any())
            throw new Exception($"Bu kategoride {kategori.Kitaplar.Count} kitap var. Once kitaplardan cikarin.");

        _kategoriRepo.Delete(kategori);
    }

    public List<KategoriListeDto> GetList() =>
        _kategoriRepo.GetListWithBooks().Select(c => new KategoriListeDto
        {
            Id = c.Id,
            Ad = c.Ad
        }).ToList();
}
