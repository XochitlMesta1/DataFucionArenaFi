using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataFusion.Core.Models;
using Npgsql;

namespace DataFusion.Core.Database
{
    public class PostgreSqlService
    {
        private string connectionString =
           "Host=localhost;Port=5432;Username=postgres;Password=20017;Database=datafusion";

        public void InsertRange(List<DataItem> items)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                foreach (var item in items)
                {
                    string query = @"INSERT INTO DataItems
                    (Id, Name, Category, Value, Source)
                    VALUES (@Id, @Name, @Category, @Value, @Source)";

                    var cmd = new NpgsqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Id", item.Id);
                    cmd.Parameters.AddWithValue("@Name", item.Name);
                    cmd.Parameters.AddWithValue("@Category", item.Category);
                    cmd.Parameters.AddWithValue("@Value", item.Value);
                    cmd.Parameters.AddWithValue("@Source", item.Source ?? "Desconocido");

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
