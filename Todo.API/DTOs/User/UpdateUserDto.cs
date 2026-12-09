namespace ToDo.API.DTOs.User
{
    public class UpdateUserDto
    {
        public string? Login { get; set; } = "";
        public string? PasswordHash { get; set; } = "";
    }
}
