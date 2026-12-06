using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Entities;
using AutoMapper;
using DTO_s;

namespace Services
{
    public class UserService : IUserService
    {

        IUserRepository ur;
        IMapper mapper;
        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            ur= userRepository;
            this.mapper = mapper;
        }
        //public IEnumerable<User> GetAllUsers()
        //{
        //    return ur.GetAllUsers();
        //}
        //The assignment asks to write a log message with ILogger when a user logs in: receive ILogger<UserService> in the constructor and call it here
        public User Login(LoginUser loginUser)
        {
            User user = ur.Login(loginUser);
            if (user != null)
                return user;
            return null;
        }
        public UserDTOPResponeById GetUserById(int id)
        {
            var user = ur.GetUserById(id);
            return mapper.Map<UserDTOPResponeById>(user);
        }
        public Task<UserDTORequest> AddUser(User user)
        {
            var createdUser = ur.AddUser(user);
            return Task.FromResult(mapper.Map<UserDTORequest>(createdUser));
        }

        public void DeleteUser(int id)
        {
            ur.DeleteUser(id);
        }

        public Task<bool> Update(User user)
        {
            return ur.UpdateUser(user);
        }

    }
}
