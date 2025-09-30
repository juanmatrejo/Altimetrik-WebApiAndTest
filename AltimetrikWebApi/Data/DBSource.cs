namespace AltimetrikWebApi.Data
{
    public class DBSource<T> : IDBSource<T>
    {
        private readonly List<T> _people;

        public DBSource()
        {
            if (_people == null)
            {
                _people = new List<T>();
            }
        }

        public List<T> Get()
        {
            return _people;
        }

        public void Add(T item)
        {
            _people.Add(item);
        }
    }
}
