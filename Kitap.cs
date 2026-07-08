namespace KutuphaneYonetim.Entities;


public class Kitap
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    // tek bir yazar en az bir yazar 
    public int YazarId { get; set; }
    public Yazar Yazar { get; set; } = null!;

    // kategori birden fazla olabilir
    public List<Kategori> Kategoriler { get; set; } = new();
}
