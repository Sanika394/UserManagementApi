using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public class UserRepository
    {
        private readonly List<User> _users = new()
        {
            new User { Id = 1, Name = "John Doe", Email = "john@example.com" },
            new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com" }
        };

        public List<User> GetAll()
        {
            return _users;
        }

        public User? GetById(int id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public void Add(User user)
        {
            user.Id = _users.Count + 1;
            _users.Add(user);
        }

        public bool Update(int id, User updatedUser)
        {
            var user = GetById(id);
            if (user == null)
            {
                return false;
            }

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null)
            {
                return false;
            }

            _users.Remove(user);
            return true;
        }
    }
}