namespace AltimetrikWebApi.Data
{
    public interface IDBSource<T>
    {
        List<T> Get();
        void Add(T item);
    }
}
