using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataFusion.Core.Models;
using MySql.Data.MySqlClient;
using Microsoft.Data.SqlClient;

namespace DataFusion.Core.Database
{
    public class MySqlService
    {
        private string connectionString =
            "Server=127.0.0.1;Database=datafusion;Uid=root;Pwd=20017;";

        public void InsertRange(List<DataItem> items)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                foreach (var item in items)
                {
                    string query = @"INSERT INTO DataItems
                    (Id, Name, Category, Value, Source)
                    VALUES (@Id, @Name, @Category, @Value, @Source)";

                    var cmd = new MySqlCommand(query, conn);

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
