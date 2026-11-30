
using MySql.Data.MySqlClient;
namespace HotelBooking.Data
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            System.Configuration.ConfigurationManager
                .ConnectionStrings["HotelDb"]
                .ConnectionString;
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}
