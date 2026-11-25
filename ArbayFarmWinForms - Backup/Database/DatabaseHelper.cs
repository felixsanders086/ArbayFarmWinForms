
using Npgsql;

namespace ArbayFarmWinForms
{
    public class DatabaseHelper
    {
        private static string connectionString =
            "Host=localhost;" +
            "Port=5432;" +
            "Database=arbay_farm_db;" +
            "Username=postgres;" +
            "Password=";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
    