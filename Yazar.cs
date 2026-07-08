namespace KutuphaneYonetim.Entities;

//  Bir yazarın birden çok kitabı olabilir 
public class Yazar
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";

    public List<Kitap> Kitaplar { get; set; } = new();
}
