using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        //The assignment asks all functions to use async/await: return Task<User> and await FirstOrDefaultAsync()
        User GetUserById(int id);
        User Login(LoginUser loginUser);
        Task<User> AddUser(User user);
        Task<bool> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
    }
}