using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public interface IKitapRepository : IGenericRepository<Kitap>
{
    List<Kitap> GetListWithDetails();
    List<Kitap> SearchByName(string kelime);
    List<Kitap> GetByAuthor(int yazarId);
    List<Kitap> GetByCategory(int kategoriId);
    Kitap? GetByIdWithDetails(int id);
}
