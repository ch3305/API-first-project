
using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        Task<User> AddUser(User user);
        Task<bool> DeleteUser(int id);
        //The assignment asks all functions to use async/await: return Task<User> here too
        User GetUserById(int id);
        //The assignment asks all functions to use async/await: return Task<User> here too
        User Login(LoginUser loginUser);
        Task<bool> UpdateUser(User user);
    }
}