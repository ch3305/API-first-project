using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        User GetUserById(int id);
        User Login(LoginUser loginUser);
        Task<User> AddUser(User user);
        Task<bool> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
    }
}