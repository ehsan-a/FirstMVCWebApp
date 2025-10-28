namespace WebApplication1.Models
{
    public class User
    {
        public int Id { get; set; }
        private static int _nextId = 1;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public User()
        {
            Id = _nextId++;
        }
    }
}
