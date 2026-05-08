using Microsoft.Data.SqlClient;

namespace MasterPol.Data
{
    public static class Database
    {
        public static SqlConnection CreateConnection()
        {
            var conn = new SqlConnection(App.ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
