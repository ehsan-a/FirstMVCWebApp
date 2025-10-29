namespace WebApplication1.Models
{
    public interface IRepository<T>
    {
        List<T> Items { get; set; }
        void Add(T item);
        void Remove(T item);
        void Update(int id, T item);
        public IEnumerable<T> GetAll();
        public T? GetById(int id);
        IEnumerable<T> GetByFullName(string firstName, string lastName);
    }
}
