using Kutuphane.Business;
using Kutuphane.DataAccess.Context;
using Kutuphane.DataAccess.Repositories;
using Kutuphane.DTO;

var context = new KutuphaneContext();

var kitapRepo = new KitapRepository(context);
var yazarRepo = new YazarRepository(context);
var kategoriRepo = new KategoriRepository(context);

var kitapService = new KitapService(context, kitapRepo, kategoriRepo);
var yazarService = new YazarService(yazarRepo);
var kategoriService = new KategoriService(kategoriRepo);

while (true)
{
    Console.WriteLine("\n=== KUTUPHANE YONETIM ===");
    Console.WriteLine("1) Kitaplar");
    Console.WriteLine("2) Yazarlar");
    Console.WriteLine("3) Kategoriler");
    Console.WriteLine("0) Cikis");
    Console.Write("Secim: ");

    switch (Console.ReadLine())
    {
        case "1": KitapMenu(); break;
        case "2": YazarMenu(); break;
        case "3": KategoriMenu(); break;
        case "0": return;
        default: Console.WriteLine("Gecersiz secim."); break;
    }
}

void KitapMenu()
{
    while (true)
    {
        Console.WriteLine("\n--- Kitaplar ---");
        Console.WriteLine("1) Tum kitaplari listele");
        Console.WriteLine("2) Kitap adina gore ara");
        Console.WriteLine("3) Yazara gore filtrele");
        Console.WriteLine("4) Kategoriye gore listele");
        Console.WriteLine("5) Kitap ekle");
        Console.WriteLine("6) Kitap guncelle");
        Console.WriteLine("7) Kitap sil");
        Console.WriteLine("0) Geri");
        Console.Write("Secim: ");

        try
        {
            switch (Console.ReadLine())
            {
                case "1":
                    KitaplariYaz(kitapService.GetList());
                    break;

                case "2":
                    Console.Write("Aranacak kelime: ");
                    KitaplariYaz(kitapService.SearchByName(Console.ReadLine() ?? ""));
                    break;

                case "3":
                    YazarlariYaz();
                    Console.Write("Yazar Id: ");
                    if (int.TryParse(Console.ReadLine(), out int yid))
                        KitaplariYaz(kitapService.GetByAuthor(yid));
                    break;

                case "4":
                    KategorileriYaz();
                    Console.Write("Kategori Id: ");
                    if (int.TryParse(Console.ReadLine(), out int cid))
                        KitaplariYaz(kitapService.GetByCategory(cid));
                    break;

                case "5": KitapEkle(); break;
                case "6": KitapGuncelle(); break;
                case "7": KitapSil(); break;
                case "0": return;
                default: Console.WriteLine("Gecersiz secim."); break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Hata: " + ex.Message);
        }
    }
}

void KitapEkle()
{
    Console.Write("Kitap adi: ");
    var ad = Console.ReadLine() ?? "";

    Console.WriteLine("\nYazar sec (0 = yeni yazar olustur):");
    YazarlariYaz();
    Console.Write("Yazar Id: ");
    int.TryParse(Console.ReadLine(), out int yazarId);

    string yeniYazar = "";
    if (yazarId == 0)
    {
        Console.Write("Yeni yazar ad soyad: ");
        yeniYazar = Console.ReadLine() ?? "";
    }

    var kategoriIdler = KategoriIdlerSec();

    var dto = new KitapEkleDto
    {
        Ad = ad,
        YazarId = yazarId,
        YeniYazarAdSoyad = yeniYazar,
        KategoriIdler = kategoriIdler
    };

    kitapService.Create(dto);
    Console.WriteLine(yazarId == 0
        ? "Kitap ve yeni yazar eklendi (tek transaction)."
        : "Kitap eklendi.");
}

void KitapGuncelle()
{
    KitaplariYaz(kitapService.GetList());
    Console.Write("Guncellenecek kitap Id: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) return;

    Console.Write("Yeni kitap adi: ");
    var ad = Console.ReadLine() ?? "";

    YazarlariYaz();
    Console.Write("Yeni yazar Id: ");
    if (!int.TryParse(Console.ReadLine(), out int yazarId)) return;

    var kategoriIdler = KategoriIdlerSec();

    kitapService.Update(id, ad, yazarId, kategoriIdler);
    Console.WriteLine("Kitap guncellendi.");
}

void KitapSil()
{
    KitaplariYaz(kitapService.GetList());
    Console.Write("Silinecek kitap Id: ");
    if (!int.TryParse(Console.ReadLine(), out int id)) return;

    kitapService.Delete(id);
    Console.WriteLine("Kitap silindi.");
}

void KitaplariYaz(List<KitapListeDto> kitaplar)
{
    if (kitaplar.Count == 0)
    {
        Console.WriteLine("Kayit bulunamadi.");
        return;
    }

    Console.WriteLine($"\n{"Id",-4}{"Kitap",-25}{"Yazar",-18}{"Kategoriler",-25}");
    Console.WriteLine(new string('-', 72));
    foreach (var k in kitaplar)
        Console.WriteLine($"{k.Id,-4}{k.KitapAdi,-25}{k.YazarAdi,-18}{k.Kategoriler,-25}");
}

void YazarMenu()
{
    while (true)
    {
        Console.WriteLine("\n--- Yazarlar ---");
        Console.WriteLine("1) Listele");
        Console.WriteLine("2) Ekle");
        Console.WriteLine("3) Guncelle");
        Console.WriteLine("4) Sil");
        Console.WriteLine("0) Geri");
        Console.Write("Secim: ");

        try
        {
            switch (Console.ReadLine())
            {
                case "1":
                    YazarlariYaz();
                    break;

                case "2":
                    Console.Write("Ad soyad: ");
                    yazarService.Create(Console.ReadLine() ?? "");
                    Console.WriteLine("Yazar eklendi.");
                    break;

                case "3":
                    YazarlariYaz();
                    Console.Write("Guncellenecek yazar Id: ");
                    if (int.TryParse(Console.ReadLine(), out int gid))
                    {
                        Console.Write("Yeni ad soyad: ");
                        yazarService.Update(gid, Console.ReadLine() ?? "");
                        Console.WriteLine("Yazar guncellendi.");
                    }
                    break;

                case "4":
                    YazarlariYaz();
                    Console.Write("Silinecek yazar Id: ");
                    if (int.TryParse(Console.ReadLine(), out int sid))
                    {
                        yazarService.Delete(sid);
                        Console.WriteLine("Yazar silindi.");
                    }
                    break;

                case "0": return;
                default: Console.WriteLine("Gecersiz secim."); break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Hata: " + ex.Message);
        }
    }
}

void YazarlariYaz()
{
    var yazarlar = yazarService.GetList();
    if (yazarlar.Count == 0)
    {
        Console.WriteLine("Hic yazar yok.");
        return;
    }

    foreach (var y in yazarlar)
        Console.WriteLine($"  {y.Id}) {y.AdSoyad}  ({y.KitapSayisi} kitap)");
}

void KategoriMenu()
{
    while (true)
    {
        Console.WriteLine("\n--- Kategoriler ---");
        Console.WriteLine("1) Listele");
        Console.WriteLine("2) Ekle");
        Console.WriteLine("3) Guncelle");
        Console.WriteLine("4) Sil");
        Console.WriteLine("0) Geri");
        Console.Write("Secim: ");

        try
        {
            switch (Console.ReadLine())
            {
                case "1":
                    KategorileriYaz();
                    break;

                case "2":
                    Console.Write("Kategori adi: ");
                    kategoriService.Create(Console.ReadLine() ?? "");
                    Console.WriteLine("Kategori eklendi.");
                    break;

                case "3":
                    KategorileriYaz();
                    Console.Write("Guncellenecek kategori Id: ");
                    if (int.TryParse(Console.ReadLine(), out int gid))
                    {
                        Console.Write("Yeni ad: ");
                        kategoriService.Update(gid, Console.ReadLine() ?? "");
                        Console.WriteLine("Kategori guncellendi.");
                    }
                    break;

                case "4":
                    KategorileriYaz();
                    Console.Write("Silinecek kategori Id: ");
                    if (int.TryParse(Console.ReadLine(), out int sid))
                    {
                        kategoriService.Delete(sid);
                        Console.WriteLine("Kategori silindi.");
                    }
                    break;

                case "0": return;
                default: Console.WriteLine("Gecersiz secim."); break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Hata: " + ex.Message);
        }
    }
}

void KategorileriYaz()
{
    var kategoriler = kategoriService.GetList();
    if (kategoriler.Count == 0)
    {
        Console.WriteLine("Hic kategori yok.");
        return;
    }

    foreach (var c in kategoriler)
        Console.WriteLine($"  {c.Id}) {c.Ad}");
}

List<int> KategoriIdlerSec()
{
    Console.WriteLine("\nKategoriler:");
    KategorileriYaz();
    Console.Write("Kategori Id'leri (birden fazlaysa virgulle, orn 1,3): ");
    var girdi = Console.ReadLine() ?? "";
    return girdi
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(p => int.TryParse(p.Trim(), out int n) ? n : -1)
        .Where(n => n > 0)
        .ToList();
}
