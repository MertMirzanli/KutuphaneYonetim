namespace KutuphaneYonetim.Entities;

public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    public List<Kitap> Kitaplar { get; set; } = new();
}
