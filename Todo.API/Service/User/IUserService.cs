using ToDo.API.DTOs.User;
using ToDo.API.Models;

namespace ToDo.API.Service.User
{
    public interface IUserService
    {
        UserItem? Add(CreateUserDto item);
        IEnumerable<UserItem> GetAll();
        UserItem? Find(int id_user);
        string? FindRole(int userId);
        UserItem? Login(LoginUserDto item);
        UserItem Remove(int id_user);
        UserItem? Update(int id_user, UpdateUserDto item);
    }
}
