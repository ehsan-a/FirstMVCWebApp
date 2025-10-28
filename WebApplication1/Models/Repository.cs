namespace WebApplication1.Models
{
    public class Repository
    {
        private List<User> _users = new List<User>();
        public void Add(User user) => _users.Add(user);
        public void Remove(User user) => _users.Remove(user);
        public IEnumerable<User> GetAll() => _users;
        public User? GetById(int id) => _users.FirstOrDefault(x => x.Id == id);
        public IEnumerable<User> GetByFullName(string firstName, string lastName) => _users.Where(x => x.FirstName == firstName && x.LastName == lastName);
        public IEnumerable<User> GetByFirstName(string firstName) => _users.Where(x => x.FirstName == firstName);
        public IEnumerable<User> GetByLastName(string LastName) => _users.Where(x => x.LastName == LastName);
    }
}
