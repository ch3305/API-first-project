using AutoMapper;
using DTO_s;
using Entities;
using Repositories;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository ur;
        private readonly IMapper mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            ur = userRepository;
            this.mapper = mapper;
        }

        //The assignment asks all functions to use async/await: return Task<UserDTOResponse> and await the repository call
        //The assignment asks to write a log message with ILogger when a user logs in: receive ILogger<UserService> in the constructor and call it here
        public UserDTOResponse Login(LoginUser loginUser)
        {
            var user = ur.Login(loginUser);
            return user == null ? null : mapper.Map<UserDTOResponse>(user);
        }

        //The assignment asks all functions to use async/await: return Task<UserDTOResponse> and await the repository call
        public UserDTOResponse GetUserById(int id)
        {
            var user = ur.GetUserById(id);
            return user == null ? null : mapper.Map<UserDTOResponse>(user);
        }

        public async Task<UserDTOResponse> AddUser(User user)
        {
            var createdUser = await ur.AddUser(user);
            return mapper.Map<UserDTOResponse>(createdUser);
        }

        public async Task<bool> DeleteUser(int id)
        {
            return await ur.DeleteUser(id);
        }

        public Task<bool> Update(User user)
        {
            return ur.UpdateUser(user);
        }
    }
}