using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;

using System.Text;
using System.Threading.Tasks;
using DataFusion.Core.Models;

namespace DataFusion.Core.Database
{
    public class SqliteService
    {
        private string connectionString = "Data Source=datafusion.db";

        public void InitializeDatabase()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                string tableCmd = @"CREATE TABLE IF NOT EXISTS DataItems (
                                    Id TEXT,
                                    Name TEXT,
                                    Category TEXT,
                                    Value REAL,
                                    Source TEXT
                                  );";

                var cmd = new SqliteCommand(tableCmd, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertRange(List<DataItem> items)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();

                foreach (var item in items)
                {
                    string query = @"INSERT INTO DataItems 
                    (Id, Name, Category, Value, Source) 
                    VALUES (@Id, @Name, @Category, @Value, @Source)";

                    var cmd = new SqliteCommand(query, conn);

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
