namespace WebApplication1.Models
{
    public class Repository : IRepository<User>
    {
        public List<User> Items { get; set; } = new List<User>();
        public void Add(User user) => Items.Add(user);
        public void Remove(User user) => Items.Remove(user);
        public void Update(int id, User user) => GetById(id);
        public IEnumerable<User> GetAll() => Items;
        public User? GetById(int id) => Items.FirstOrDefault(x => x.Id == id);
        public IEnumerable<User> GetByFullName(string firstName, string lastName) => Items.Where(x => x.FirstName == firstName && x.LastName == lastName);
        public IEnumerable<User> GetByFirstName(string firstName) => Items.Where(x => x.FirstName == firstName);
        public IEnumerable<User> GetByLastName(string LastName) => Items.Where(x => x.LastName == LastName);
    }
}
