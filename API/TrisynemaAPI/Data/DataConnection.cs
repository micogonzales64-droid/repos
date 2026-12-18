
using Microsoft.Data.SqlClient;

namespace TrisynemaAPI.Data
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=TRISYNEMA;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
