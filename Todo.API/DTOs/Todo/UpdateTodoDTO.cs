namespace ToDo.API.DTOs.Todo
{
    public class UpdateTodoDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? Id_Categories { get; set; }
        public int? Id_Status { get; set; }
    }
}
