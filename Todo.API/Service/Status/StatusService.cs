using MySql.Data.MySqlClient;
using ToDo.API.DTOs.Status;
using ToDo.API.Models;

namespace ToDo.API.Service.Status
{
    public class StatusService : IStatusService
    {
        private readonly string _connectionString;
        public StatusService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TodoDb")!;
        }
        public IEnumerable<StatusItem> GetAll()
        {
            var status = new List<StatusItem>();
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_status, name_s from status";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                status.Add(new StatusItem
                {
                    Id_Status = reader.GetInt32("id_status"),
                    Name_s = reader.GetString("name_s")
                });
            }
            return status;
        }

        public StatusItem Add(CreateStatusDto item)
        {
            var newItem = new StatusItem { Name_s = item.Name_s };

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "insert into status (name_s) values (@Name_s)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name_s", newItem.Name_s);

            cmd.ExecuteNonQuery();
            newItem.Id_Status = (int)cmd.LastInsertedId;
            return newItem;
        }
        public StatusItem? Find(int id_status)
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "select id_status, name_s from status where id_status = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_status);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new StatusItem
                {
                    Id_Status = reader.GetInt32("id_status"),
                    Name_s = reader.GetString("name_s")
                };
            }
            return null;
        }
        public StatusItem? Remove(int id_status)
        {
            var existing = Find(id_status);
            if (existing is null) return null;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "delete from status where id_status = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id_status);
            cmd.ExecuteNonQuery();

            return existing;
        }
        public StatusItem? Update(int id_status, UpdateStatusDto item)
        {
            var existing = Find(id_status);
            if (existing is null) return null;

            string newStatus = item.Name_s ?? existing.Name_s;

            using var conn = new MySqlConnection(_connectionString);
            conn.Open();

            string sql = "update status set name_s = @Name_s where id_status = @Id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Name_s", newStatus);
            cmd.Parameters.AddWithValue("@Id", id_status);

            cmd.ExecuteNonQuery();

            existing.Name_s = newStatus;
            return existing;
        }
    }
}
