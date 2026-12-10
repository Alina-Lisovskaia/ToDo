namespace ToDo.API.DTOs.User
{
    public class CreateUserDto
    {
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = ToDo.API.Models.UserRoles.User;
    }
}
