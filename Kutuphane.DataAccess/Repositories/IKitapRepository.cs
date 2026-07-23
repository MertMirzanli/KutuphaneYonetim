using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public interface IKitapRepository
{
    List<Kitap> Hepsi();
    List<Kitap> AdaGoreAra(string kelime);
    List<Kitap> YazaraGore(int yazarId);
    List<Kitap> KategoriyeGore(int kategoriId);
    Kitap? Getir(int id);
    void Ekle(Kitap kitap);
    void Guncelle(Kitap kitap);
    void Sil(Kitap kitap);
}
