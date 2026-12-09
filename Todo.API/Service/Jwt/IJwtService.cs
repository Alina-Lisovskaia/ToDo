using ToDo.API.Models;

namespace ToDo.API.Service.Jwt
{
    public interface IJwtService
    {
        string CreateToken(UserItem user);
    }
}
