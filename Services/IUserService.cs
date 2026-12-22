using DTO_s;
using Entities;

namespace Services
{
    public interface IUserService
    {
        //The assignment asks controller actions to use DTOs (for example UserDTORequest), not the entity User
        Task<UserDTOResponse> AddUser(User user);
        Task<bool> DeleteUser(int id);
        //The assignment asks all functions to use async/await: return Task<UserDTOResponse>
        UserDTOResponse GetUserById(int id);
        UserDTOResponse Login(LoginUser loginUser);
        Task<bool> Update(User user);
    }
}