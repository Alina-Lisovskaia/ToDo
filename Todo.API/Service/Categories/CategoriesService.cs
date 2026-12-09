using MySql.Data.MySqlClient;
using ToDo.API.DTOs.Categories;
using ToDo.API.Models;

namespace ToDo.API.Service.Categories
{
    public class CategoriesService : ICategoriesService
    {
        private readonly string _connectionString;
        public CategoriesService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TodoDb")!;
        }
        public IEnumerable<CategoriesItem> GetAll(int userId)
        {
            var categories = new List<CategoriesItem>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_categories, name_c from categories where id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@User", userId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                categories.Add(new CategoriesItem
                {
                    Id_Categories = reader.GetInt32("id_categories"),
                    Name_c = reader.GetString("name_c")
                });
            }
            return categories;
        }

        public CategoriesItem Add(CreateCategoriesDto item, int userId)
        {
            var newItem = new CategoriesItem { Name_c = item.Name_c };

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "insert into categories (name_c, id_users) values (@Name_c, @User)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name_c", newItem.Name_c);
            cmd.Parameters.AddWithValue("@User", userId);

            cmd.ExecuteNonQuery();
            newItem.Id_Categories = (int)cmd.LastInsertedId;
            return newItem;
        }
        public CategoriesItem? Find(int id_categories, int userId)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_categories, name_c from categories where id_categories = @Id and id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_categories);
            cmd.Parameters.AddWithValue("@User", userId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new CategoriesItem
                {
                    Id_Categories = reader.GetInt32("id_categories"),
                    Name_c = reader.GetString("name_c")
                };
            }
            return null;
        }
        public CategoriesItem? Remove(int id_categories, int userId)
        {
            var existing = Find(id_categories, userId);
            if (existing is null) return null;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "delete from categories where id_categories = @Id and id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_categories);
            cmd.Parameters.AddWithValue("@User", userId);
            if (cmd.ExecuteNonQuery() == 0) return null;

            return existing;
        }
        public CategoriesItem? Update(int id_categories, UpdateCategoriesDto item, int userId)
        {
            var existing = Find(id_categories, userId);
            if (existing is null) return null;

            string newCategories = item.Name_c ?? existing.Name_c;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "update categories set name_c = @Name_c where id_categories = @Id and id_users = @User";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name_c", newCategories);
            cmd.Parameters.AddWithValue("@Id", id_categories);
            cmd.Parameters.AddWithValue("@User", userId);

            cmd.ExecuteNonQuery();

            existing.Name_c = newCategories;
            return existing;
        }
    }
}
