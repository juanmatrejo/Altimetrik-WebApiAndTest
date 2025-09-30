namespace AltimetrikWebApi.BusinessLogic
{
    public interface IRepository<T>
    {
        List<T> GetAll();
        T Get(int id);
        int Add(T item);
    }
}
