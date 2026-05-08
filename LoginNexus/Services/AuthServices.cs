using LoginNexus.Models;

namespace LoginNexus.Services
{
    public class AuthService
    {
        private readonly List<User> _users = new()
    {
        new User { Email = "caua@nexus.mendes", Password = "123", Role = "Professor", Name = "Dr. Caua" },
        new User { Email = "alunocaua@nexus.mendes", Password = "123", Role = "Student", Name = "Estudante 007" }
    };

        public User? Authenticate(string email, string password)
        {
            return _users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }
    }
}