namespace Kutuphane.Entities;

public class Kitap
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    
    public int YazarId { get; set; }
    public Yazar Yazar { get; set; } = null!;

    
    public List<Kategori> Kategoriler { get; set; } = new();
}
