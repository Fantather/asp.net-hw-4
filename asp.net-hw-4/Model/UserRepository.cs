using asp.net_hw_4.Interfaces;
using System.Collections.Concurrent;

namespace asp.net_hw_4.Model
{
    public class UserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<Guid, User> _users = new ConcurrentDictionary<Guid, User>();

        public UserRepository()
        {
            var initialUsers = new List<User>
            {
                new User("Alice Smith", "+1-555-0101", 25),
                new User("Bob Jones", "+1-555-0102", 30),
                new User("Charlie Day", "+1-555-0103", 35),
                new User("Diana Prince", "+1-555-0104", 28),
                new User("Evan Peters", "+1-555-0105", 40)
            };

            foreach (var user in initialUsers)
            {
                _users.TryAdd(user.Id, user);
            }
        }

        public bool Add(User user)
        {
            return _users.TryAdd(user.Id, user);
        }

        public bool Delete(Guid id)
        {
            return _users.TryRemove(id, out _);
        }

        public User? Get(Guid id)
        {
            return _users.TryGetValue(id, out var user) ? user : null;
        }

        public bool Update(Guid id, User updatedUser)
        {
            if(!_users.ContainsKey(id)) return false;

            _users[id] = updatedUser with {Id = id };
                
            return true;
        }

        public IEnumerable<User> GetAll()
        {
            return _users.Values;
        }
    }
}
