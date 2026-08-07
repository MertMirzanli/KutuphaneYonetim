using Kutuphane.Entities;

namespace Kutuphane.DataAccess.Repositories;

public interface IYazarRepository : IGenericRepository<Yazar>
{
    List<Yazar> GetListWithBooks();
    Yazar? GetByIdWithBooks(int id);
}
