using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly StoreDbContext context;

        public UserRepository(StoreDbContext context)
        {
            this.context = context;
        }

        //The assignment asks all functions to use async/await: return Task<User> and await FirstOrDefaultAsync()
        public User GetUserById(int id)
        {
            return context.Users.FirstOrDefault(u => u.Id == id);
        }

        //The assignment asks all functions to use async/await: return Task<User> and await FirstOrDefaultAsync()
        public User Login(LoginUser loginUser)
        {
            return context.Users.FirstOrDefault(u => u.Email == loginUser.email && u.Password == loginUser.password);
        }

        public async Task<User> AddUser(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> UpdateUser(User user)
        {
            var value = await context.Users.FindAsync(user.Id);
            if (value == null)
                return false;
            context.Entry(value).CurrentValues.SetValues(user);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null)
                return false;
            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }
    }
}