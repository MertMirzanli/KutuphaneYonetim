using KutuphaneYonetim.DataAccess;
using KutuphaneYonetim.Entities;

namespace KutuphaneYonetim.Business;

public class KategoriService
{
    public void Ekle(string ad)
    {
        using var context = new KutuphaneContext();
        context.Kategoriler.Add(new Kategori { Ad = ad });
        context.SaveChanges();
    }

    public List<Kategori> Hepsi()
    {
        using var context = new KutuphaneContext();
        return context.Kategoriler.ToList();
    }
}
