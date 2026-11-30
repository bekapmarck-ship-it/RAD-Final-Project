
using MySql.Data.MySqlClient;
using HotelBooking.Models;

namespace HotelBooking.Data
{
    public class SettingsRepository
    {
        public Settings Get()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            string query = @"
                SELECT id, hotel_name, tax_rate
                FROM settings
                WHERE id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", 1);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                throw new Exception("Hotel settings were not found.");
            }
            return new Settings
            {
                Id = reader.GetInt32("id"),
                HotelName = reader.GetString("hotel_name"),
                TaxRate = reader.GetDecimal("tax_rate")
            };
        }
    }
}
