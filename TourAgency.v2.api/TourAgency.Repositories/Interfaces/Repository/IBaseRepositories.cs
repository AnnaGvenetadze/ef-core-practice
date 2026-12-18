namespace TourAgency.Repositories.Interfaces.Repository;

public interface IBaseRepositories<T>
{
    public T GetById(object id);
    public IEnumerable<T> GetAll();
    public void Insert(T enitity);
    public void Update(T enitity);
    public void Delete(object id);
}
