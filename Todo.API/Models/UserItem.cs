namespace ToDo.API.Models
{
    public class UserItem
    {
        public int Id_User { get; set; }
        public string Login { get; set; } = "";
        [System.Text.Json.Serialization.JsonIgnore]
        public string PasswordHash { get; set; } = "";
    }
}
