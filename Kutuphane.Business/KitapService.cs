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

    public void Create(KitapEkleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Ad))
            throw new Exception("Kitap adi bos olamaz.");

        using var transaction = _context.Database.BeginTransaction();
        try
        {
            int yazarId = dto.YazarId;

            if (yazarId == 0)
            {
                if (string.IsNullOrWhiteSpace(dto.YeniYazarAdSoyad))
                    throw new Exception("Yeni yazar adi bos olamaz.");

                var yeniYazar = new Yazar { AdSoyad = dto.YeniYazarAdSoyad };
                _context.Yazarlar.Add(yeniYazar);
                _context.SaveChanges();
                yazarId = yeniYazar.Id;
            }

            var kategoriler = _kategoriRepo.GetByIds(dto.KategoriIdler);

            var kitap = new Kitap
            {
                Ad = dto.Ad,
                YazarId = yazarId,
                Kategoriler = kategoriler
            };
            _kitapRepo.Create(kitap);

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Update(int id, string yeniAd, int yeniYazarId, List<int> kategoriIdler)
    {
        var kitap = _kitapRepo.GetByIdWithDetails(id) ?? throw new Exception("Kitap bulunamadi.");

        kitap.Ad = yeniAd;
        kitap.YazarId = yeniYazarId;
        kitap.Kategoriler = _kategoriRepo.GetByIds(kategoriIdler);

        _kitapRepo.Update(kitap);
    }

    public void Delete(int id)
    {
        var kitap = _kitapRepo.GetByIdWithDetails(id) ?? throw new Exception("Kitap bulunamadi.");
        _kitapRepo.Delete(kitap);
    }

    public List<KitapListeDto> GetList() => ToDto(_kitapRepo.GetListWithDetails());
    public List<KitapListeDto> SearchByName(string k) => ToDto(_kitapRepo.SearchByName(k));
    public List<KitapListeDto> GetByAuthor(int id) => ToDto(_kitapRepo.GetByAuthor(id));
    public List<KitapListeDto> GetByCategory(int id) => ToDto(_kitapRepo.GetByCategory(id));

    private List<KitapListeDto> ToDto(List<Kitap> kitaplar) =>
        kitaplar.Select(k => new KitapListeDto
        {
            Id = k.Id,
            KitapAdi = k.Ad,
            YazarAdi = k.Yazar.AdSoyad,
            Kategoriler = string.Join(", ", k.Kategoriler.Select(c => c.Ad))
        }).ToList();
}
