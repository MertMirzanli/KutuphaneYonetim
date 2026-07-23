namespace Kutuphane.DTO;


public class KitapEkleDto
{
    public string Ad { get; set; } = "";
    public int YazarId { get; set; }
    public string YeniYazarAdSoyad { get; set; } = "";
    public List<int> KategoriIdler { get; set; } = new();
}
