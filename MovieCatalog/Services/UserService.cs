using MovieCatalog.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Options;

namespace MovieCatalog.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _users = database.GetCollection<User>(settings.Value.UsersCollectionName);
        }

        public User? Register(string username, string email, string password)
        {
            if (_users.Find(u => u.Username == username).Any()) return null;
            if (_users.Find(u => u.Email == email).Any()) return null;

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            _users.InsertOne(user);

            return user;
        }

        public User? ValidateUser(string username, string password)
        {
            var user = _users.Find(u => u.Username == username).FirstOrDefault();

            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;

            return user;
        }

        public User? GetUser(string username) => _users.Find(u => u.Username == username).FirstOrDefault();
    }
}
