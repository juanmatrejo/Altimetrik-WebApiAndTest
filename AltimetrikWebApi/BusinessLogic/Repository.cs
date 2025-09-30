using AltimetrikWebApi.Data;

namespace AltimetrikWebApi.BusinessLogic
{
    public class Repository<T> : IRepository<T> where T : Person
    {
        private readonly IDBSource<T> _dBSource;

        public Repository(IDBSource<T> dbSource)
        {
            _dBSource = dbSource;
        }

        public List<T> GetAll()
        {
            return _dBSource.Get();
        }

        public T Get(int id)
        {
            T item = _dBSource.Get().Where(x => x.Id.Equals(id)).FirstOrDefault();

            if (item == null)
            {
                throw new Exception($"id person {id} doesn't exists.");
            }

            return item;
        }

        public int Add(T item)
        {
            if (_dBSource.Get().Count.Equals(0))
            {
                item.Id = 1;
            }
            else
            {
                item.Id = _dBSource.Get().Max(x => x.Id) + 1;
            }

            _dBSource.Add(item);
            return item.Id;
        }
    }
}
