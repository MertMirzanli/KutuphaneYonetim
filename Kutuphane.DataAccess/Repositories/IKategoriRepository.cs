using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public interface IKategoriRepository : IGenericRepository<Kategori>
{
    List<Kategori> GetListWithBooks();
    Kategori? GetByIdWithBooks(int id);
    List<Kategori> GetByIds(List<int> idler);
}
