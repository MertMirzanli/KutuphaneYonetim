using Microsoft.EntityFrameworkCore;
using KutuphaneYonetim.DataAccess;
using KutuphaneYonetim.Entities;

namespace KutuphaneYonetim.Business;

public class YazarService
{
    public void Ekle(string adSoyad)
    {
        using var context = new KutuphaneContext();
        context.Yazarlar.Add(new Yazar { AdSoyad = adSoyad });
        context.SaveChanges();
    }

    public List<Yazar> Hepsi()
    {
        using var context = new KutuphaneContext();
        return context.Yazarlar.Include(y => y.Kitaplar).ToList();
    }

    // Kitabı olan yazar silinemez -> hata verir.
    // (Veri bütünlüğü: kitabın yazarı zorunlu olduğu için sahipsiz kitap oluşamaz.)
    public void Sil(int id)
    {
        using var context = new KutuphaneContext();
        var yazar = context.Yazarlar
            .Include(y => y.Kitaplar)
            .FirstOrDefault(y => y.Id == id);

        if (yazar == null)
            throw new Exception("Yazar bulunamadı.");

        if (yazar.Kitaplar.Any())
            throw new Exception("Bu yazarın kitapları var. Yazar doğrudan silinemez.");

        context.Yazarlar.Remove(yazar);
        context.SaveChanges();
    }
}
