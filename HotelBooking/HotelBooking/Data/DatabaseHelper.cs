using System.Configuration;
using MySql.Data.MySqlClient;
namespace HotelBooking.Data
{
    public static class DatabaseHelper
    {
        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["HotelDb"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new InvalidOperationException(
                        "Database settings were not found. Copy App.config.example to App.config " +
                        "in the same folder as HotelBooking.csproj, then enter your MySQL username and password.");
                }

                return setting.ConnectionString;
            }
        }
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
