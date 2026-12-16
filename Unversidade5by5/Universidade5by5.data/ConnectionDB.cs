using Microsoft.Data.SqlClient;

namespace Universidade5by5.data
{
    public static class ConnectionDB
    {
        private static string connectionString;

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
