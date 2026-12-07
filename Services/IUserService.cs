using DTO_s;
using Entities;

namespace Services
{
    public interface IUserService
    {
        Task<UserDTOResponse> AddUser(User user);
        Task<bool> DeleteUser(int id);
        UserDTOResponse GetUserById(int id);
        UserDTOResponse Login(LoginUser loginUser);
        Task<bool> Update(User user);
    }
}