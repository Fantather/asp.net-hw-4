using asp.net_hw_4.Model;

namespace asp.net_hw_4.Interfaces
{
    public interface IUserRepository
    {
        bool Add(User user);
        bool Delete(Guid id);
        User? Get(Guid id);
        bool Update(Guid id, User updatedUser);
        IEnumerable<User> GetAll();
    }
}
