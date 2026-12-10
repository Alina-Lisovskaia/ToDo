using MySql.Data.MySqlClient;
using ToDo.API.DTOs.Todo;
using ToDo.API.Models;

namespace ToDo.API.Service.Todo
{
    public class TodoService : ITodoService
    {
        private readonly string _connectionString;

        public TodoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TodoDb")!;
        }

        public IEnumerable<TodoItem> GetAll(int userId)
        {
            var todos = new List<TodoItem>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_tasks, title, description, id_users, id_categories, id_status from tasks where id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@User", userId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                todos.Add(ReadTodo(reader));
            }
            return todos;
        }

        public TodoItem? Add(CreateTodoDTO item, int userId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            var todo = new TodoItem
            {
                Name = item.Name,
                Description = item.Description,
                Id_Users = userId,
                Id_Categories = item.Id_Categories,
                Id_Status = 2
            };

            string sql = """
                insert into tasks (title, description, id_users, id_categories, id_status)
                select @Title, @Description, @User, c.id_categories, s.id_status
                from categories as c
                cross join status as s
                where c.id_categories = @Category and s.id_status = @Status
                """;
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", todo.Name);
            cmd.Parameters.AddWithValue("@Description", todo.Description);
            cmd.Parameters.AddWithValue("@User", todo.Id_Users);
            cmd.Parameters.AddWithValue("@Category", todo.Id_Categories);
            cmd.Parameters.AddWithValue("@Status", todo.Id_Status);
            if (cmd.ExecuteNonQuery() == 0)
            {
                return null;
            }

            todo.Id_Tasks = (int)cmd.LastInsertedId;
            return todo;
        }

        public TodoItem? Find(int id_tasks, int userId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_tasks, title, description, id_users, id_categories, id_status from tasks where id_tasks = @Id and id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_tasks);
            cmd.Parameters.AddWithValue("@User", userId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return ReadTodo(reader);
            }
            return null;
        }

        public TodoItem? Remove(int id_tasks, int userId)
        {
            var existing = Find(id_tasks, userId);
            if (existing == null)
            {
                return null;
            }

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "delete from tasks where id_tasks = @Id and id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_tasks);
            cmd.Parameters.AddWithValue("@User", userId);
            if (cmd.ExecuteNonQuery() == 0)
            {
                return null;
            }
            return existing;
        }

        public TodoItem? Update(int id_tasks, UpdateTodoDTO item, int userId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = """
                update tasks
                set title = coalesce(@Title, title), description = coalesce(@Description, description),
                    id_categories = coalesce(@Category, id_categories),
                    id_status = coalesce(@Status, id_status)
                where id_tasks = @Id and id_users = @User
                    and (@Category is null or exists (
                        select 1 from categories as c where c.id_categories = @Category
                    ))
                    and (@Status is null or exists (
                        select 1 from status as s where s.id_status = @Status
                    ))
                """;
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Title", item.Name);
            cmd.Parameters.AddWithValue("@Description", item.Description);
            cmd.Parameters.AddWithValue("@Category", item.Id_Categories);
            cmd.Parameters.AddWithValue("@Status", item.Id_Status);
            cmd.Parameters.AddWithValue("@Id", id_tasks);
            cmd.Parameters.AddWithValue("@User", userId);
            if (cmd.ExecuteNonQuery() == 0)
            {
                return null;
            }
            return Find(id_tasks, userId);
        }

        private TodoItem ReadTodo(MySqlDataReader reader)
        {
            int descriptionIndex = reader.GetOrdinal("description");
            return new TodoItem
            {
                Id_Tasks = reader.GetInt32("id_tasks"),
                Name = reader.GetString("title"),
                Description = reader.IsDBNull(descriptionIndex) ? "" : reader.GetString(descriptionIndex),
                Id_Users = reader.GetInt32("id_users"),
                Id_Categories = reader.GetInt32("id_categories"),
                Id_Status = reader.GetInt32("id_status")
            };
        }
    }
}
