using MySql.Data.MySqlClient;
using System.Configuration;

namespace HotelBooking.Data
{
    public static class DatabaseHelper
    {
        // read the connection string when it is needed (not at startup),
        // so a missing App.config gives a clear message instead of a crash
        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["HotelDb"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new InvalidOperationException(
                        "Database settings not found. Copy App.config.example to App.config " +
                        "in the HotelBooking project folder (next to HotelBooking.csproj) " +
                        "and enter your MySQL user and password.");
                }
                return setting.ConnectionString;
            }
        }

        // returns a NEW connection that is NOT open yet. callers use "using" and call Open().
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
