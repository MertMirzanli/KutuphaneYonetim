using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public interface IKategoriRepository
{
    List<Kategori> Hepsi();
    Kategori? Getir(int id);
    List<Kategori> IdlereGoreGetir(List<int> idler);
    void Ekle(Kategori kategori);
    void Guncelle(Kategori kategori);
    void Sil(Kategori kategori);
}
