using KutuphaneYonetim.Business;
using KutuphaneYonetim.Entities;

// SUNUM KATMANI
// Sadece kullanıcıyla konuşur (menü, ekran). Kural içermez; işleri servislere verir.

var kitapService = new KitapService();
var yazarService = new YazarService();
var kategoriService = new KategoriService();

while (true)
{
    Console.WriteLine("\n=== KÜTÜPHANE YÖNETİM ===");
    Console.WriteLine("1) Kitaplar");
    Console.WriteLine("2) Yazarlar");
    Console.WriteLine("3) Kategoriler");
    Console.WriteLine("0) Çıkış");
    Console.Write("Seçim: ");

    switch (Console.ReadLine())
    {
        case "1": KitapMenu(); break;
        case "2": YazarMenu(); break;
        case "3": KategoriMenu(); break;
        case "0": return;
        default: Console.WriteLine("Geçersiz seçim."); break;
    }
}

// ---------------- KİTAP MENÜSÜ (listeleme bölümü + ekleme) ----------------
void KitapMenu()
{
    while (true)
    {
        Console.WriteLine("\n--- Kitaplar ---");
        Console.WriteLine("1) Tüm kitapları listele");
        Console.WriteLine("2) Kitap adına göre ara");
        Console.WriteLine("3) Yazara göre filtrele");
        Console.WriteLine("4) Kategoriye göre listele");
        Console.WriteLine("5) Kitap ekle");
        Console.WriteLine("0) Geri");
        Console.Write("Seçim: ");

        switch (Console.ReadLine())
        {
            case "1":
                KitaplariYaz(kitapService.Hepsi());
                break;
            case "2":
                Console.Write("Aranacak kelime: ");
                KitaplariYaz(kitapService.AdaGoreAra(Console.ReadLine() ?? ""));
                break;
            case "3":
                var yazar = YazarSec();
                if (yazar != null) KitaplariYaz(kitapService.YazaraGore(yazar.Id));
                break;
            case "4":
                var kategori = KategoriSec();
                if (kategori != null) KitaplariYaz(kitapService.KategoriyeGore(kategori.Id));
                break;
            case "5":
                KitapEkle();
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }
}

void KitapEkle()
{
    Console.Write("Kitap adı: ");
    var ad = Console.ReadLine() ?? "";

    // Yazar: var olanı seç ya da yeni oluştur (0)
    Console.WriteLine("\nYazar seç (0 = yeni yazar oluştur):");
    foreach (var y in yazarService.Hepsi())
        Console.WriteLine($"  {y.Id}) {y.AdSoyad}");
    Console.Write("Yazar Id (yeni için 0): ");
    int.TryParse(Console.ReadLine(), out int yazarId);

    // Kategoriler: birden fazla seçilebilir
    var kategoriIdler = KategoriIdlerSec();

    try
    {
        if (yazarId == 0)
        {
            Console.Write("Yeni yazar ad soyad: ");
            var yeniYazar = Console.ReadLine() ?? "";
            kitapService.YeniYazarlaEkle(ad, yeniYazar, kategoriIdler);
            Console.WriteLine("Kitap ve yeni yazar eklendi (tek transaction).");
        }
        else
        {
            kitapService.Ekle(ad, yazarId, kategoriIdler);
            Console.WriteLine("Kitap eklendi.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Hata: " + ex.Message);
    }
}

// Kitapları hizalı tablo halinde yazar. Yazar ve kategori adları (id değil) gösterilir.
void KitaplariYaz(List<Kitap> kitaplar)
{
    if (kitaplar.Count == 0)
    {
        Console.WriteLine("Kayıt bulunamadı.");
        return;
    }

    Console.WriteLine($"\n{"Id",-4}{"Kitap",-25}{"Yazar",-18}{"Kategoriler",-25}");
    Console.WriteLine(new string('-', 72));
    foreach (var k in kitaplar)
    {
        var kategoriler = string.Join(", ", k.Kategoriler.Select(c => c.Ad));
        Console.WriteLine($"{k.Id,-4}{k.Ad,-25}{k.Yazar.AdSoyad,-18}{kategoriler,-25}");
    }
}

// ---------------- YAZAR MENÜSÜ ----------------
void YazarMenu()
{
    while (true)
    {
        Console.WriteLine("\n--- Yazarlar ---");
        Console.WriteLine("1) Listele");
        Console.WriteLine("2) Ekle");
        Console.WriteLine("3) Sil");
        Console.WriteLine("0) Geri");
        Console.Write("Seçim: ");

        switch (Console.ReadLine())
        {
            case "1":
                foreach (var y in yazarService.Hepsi())
                    Console.WriteLine($"  {y.Id}) {y.AdSoyad}  ({y.Kitaplar.Count} kitap)");
                break;
            case "2":
                Console.Write("Ad soyad: ");
                yazarService.Ekle(Console.ReadLine() ?? "");
                Console.WriteLine("Eklendi.");
                break;
            case "3":
                Console.Write("Silinecek yazar Id: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    try
                    {
                        yazarService.Sil(id);
                        Console.WriteLine("Silindi.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Hata: " + ex.Message);
                    }
                }
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }
}

// ---------------- KATEGORİ MENÜSÜ ----------------
void KategoriMenu()
{
    while (true)
    {
        Console.WriteLine("\n--- Kategoriler ---");
        Console.WriteLine("1) Listele");
        Console.WriteLine("2) Ekle");
        Console.WriteLine("0) Geri");
        Console.Write("Seçim: ");

        switch (Console.ReadLine())
        {
            case "1":
                foreach (var c in kategoriService.Hepsi())
                    Console.WriteLine($"  {c.Id}) {c.Ad}");
                break;
            case "2":
                Console.Write("Kategori adı: ");
                kategoriService.Ekle(Console.ReadLine() ?? "");
                Console.WriteLine("Eklendi.");
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }
}

// ---------------- Yardımcılar ----------------
Yazar? YazarSec()
{
    var yazarlar = yazarService.Hepsi();
    if (yazarlar.Count == 0) { Console.WriteLine("Hiç yazar yok."); return null; }
    foreach (var y in yazarlar) Console.WriteLine($"  {y.Id}) {y.AdSoyad}");
    Console.Write("Yazar Id: ");
    int.TryParse(Console.ReadLine(), out int id);
    return yazarlar.FirstOrDefault(y => y.Id == id);
}

Kategori? KategoriSec()
{
    var kategoriler = kategoriService.Hepsi();
    if (kategoriler.Count == 0) { Console.WriteLine("Hiç kategori yok."); return null; }
    foreach (var c in kategoriler) Console.WriteLine($"  {c.Id}) {c.Ad}");
    Console.Write("Kategori Id: ");
    int.TryParse(Console.ReadLine(), out int id);
    return kategoriler.FirstOrDefault(c => c.Id == id);
}

List<int> KategoriIdlerSec()
{
    Console.WriteLine("\nKategoriler:");
    foreach (var c in kategoriService.Hepsi())
        Console.WriteLine($"  {c.Id}) {c.Ad}");
    Console.Write("Kategori Id'leri (birden fazlaysa virgülle, örn 1,3): ");
    var girdi = Console.ReadLine() ?? "";
    return girdi
        .Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(p => int.TryParse(p.Trim(), out int n) ? n : -1)
        .Where(n => n > 0)
        .ToList();
}
