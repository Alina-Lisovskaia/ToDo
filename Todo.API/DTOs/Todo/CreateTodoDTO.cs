namespace ToDo.API.DTOs.Todo
{
    public class CreateTodoDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Id_Categories { get; set; }
    }
}
