using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using DataFusion.Core.Models;


namespace DataFusion.Core.Database
{
    public class SqlServerService
    {
        private string connectionString =
            "Server=XIMENA\\SQLEXPRESS;Database=DataFusionDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public void InsertRange(List<DataItem> items)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                if(items.Count > 0)
                    {
                    Console.WriteLine("Primer Source: " + items[0].Source);
                }
                foreach (var item in items)
                {
                    
                    string query = @"INSERT INTO DataItems 
    (Id, Name, Category, Value, Source) 
    VALUES (@Id, @Name, @Category, @Value, @Source)";

                    SqlCommand cmd = new SqlCommand(query, conn);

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
