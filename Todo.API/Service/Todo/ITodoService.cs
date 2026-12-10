using System.Collections.Generic;
using ToDo.API.DTOs.Todo;
using ToDo.API.Models;

namespace ToDo.API.Service.Todo
{
    public interface ITodoService
    {
        TodoItem? Add(CreateTodoDTO item, int userId);
        IEnumerable<TodoItem> GetAll(int userId);
        TodoItem? Find(int id_tasks, int userId);
        TodoItem? Remove(int id_tasks, int userId);
        TodoItem? Update(int id_tasks, UpdateTodoDTO item, int userId);
    }
}
