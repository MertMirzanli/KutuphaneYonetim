namespace Kutuphane.Entities;

public class Yazar
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";

    
    public List<Kitap> Kitaplar { get; set; } = new();
}
