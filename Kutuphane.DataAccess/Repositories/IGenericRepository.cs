namespace Kutuphane.DataAccess.Repositories;

public interface IGenericRepository<T> where T : class
{
    List<T> GetList();
    T? GetById(int id);
    void Create(T entity);
    void Update(T entity);
    void Delete(T entity);
}
