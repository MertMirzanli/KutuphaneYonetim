using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public interface IYazarRepository
{
    List<Yazar> Hepsi();
    Yazar? Getir(int id);
    void Ekle(Yazar yazar);
    void Guncelle(Yazar yazar);
    void Sil(Yazar yazar);
}
