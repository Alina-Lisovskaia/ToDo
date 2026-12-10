namespace ToDo.API.Models
{
    public class TodoItem
    {
        public int Id_Tasks { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public int Id_Users { get; set; }
        public int Id_Categories { get; set; }
        public int Id_Status { get; set; }

    }
}
