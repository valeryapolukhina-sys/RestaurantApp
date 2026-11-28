using MySql.Data.MySqlClient;

namespace RestaurantApp
{
    public static class DbConnection
    {
        private static string connectionString =
            "server=localhost;port=3306;database=restaurant_db;uid=root;pwd=123456;SslMode=Preferred;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}