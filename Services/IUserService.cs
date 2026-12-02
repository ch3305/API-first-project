
using DTO_s;
using Entities;
using Repositories;


    public interface IUserService
    {
        Task<UserDTORequest> AddUser(User user);
        void DeleteUser(int id);

        UserDTOPResponeById GetUserById(int id);
        User Login(LoginUser loginUser);
        Task<bool> Update(User user);
    }
