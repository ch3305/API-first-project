using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{

    public class UserRepository : IUserRepository
    {
        //Who creates this StoreDbContext? The assignment asks to register it with AddDbContext in Program.cs and receive it in the constructor
        StoreDbContext context = new StoreDbContext();
        //The assignment asks for no trace of the old data file in the code: the repository reads and writes through the DbContext
        static string filePath = "text.txt";
        
        //The assignment asks all functions to use async/await: return Task<User> and await FirstOrDefaultAsync()
        public User GetUserById(int id)
        {
          
            User user = context.Users.FirstOrDefault(u => u.Id == id);
            return user;

        }

        //The assignment asks all functions to use async/await: return Task<User> and await FirstOrDefaultAsync()
        public User Login(LoginUser loginUser)
        {
            User user = context.Users.FirstOrDefault(u => u.Email == loginUser.email && u.Password == loginUser.password);
            return user;
        }
        public async Task<User> AddUser(User user)
        {
            await context.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
           
        }
        private static int passwordValidation(string password)
        {
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write it in the code
            return 3;// Zxcvbn.Core.EvaluatePassword(password).Score;
        }
        public async  Task<bool> UpdateUser(User user)
        {
            //The assignment asks to use async calls on the database: ToList().FirstOrDefault() is synchronous, use await FirstOrDefaultAsync()
            User value =context.Users.ToList().FirstOrDefault(u => u.Id == user.Id);
            if(value == null)
                return false;
            context.Entry(value).CurrentValues.SetValues(user);
            await context.SaveChangesAsync();
            return true;
           
        }
        public async Task<bool> DeleteUser(int id)
        {
            //The assignment asks to use async calls on the database: use await FirstOrDefaultAsync()
            User user = context.Users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
               context.Users.Remove(user);
               await context.SaveChangesAsync();
            }
            return true;
        }
    }
}
