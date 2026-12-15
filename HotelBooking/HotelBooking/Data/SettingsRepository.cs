using HotelBooking.Models;
using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    public class SettingsRepository
    {
        public Settings Get()
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                SELECT id, hotel_name, tax_rate
                FROM settings
                WHERE id = @id;";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", 1);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                throw new InvalidOperationException("Hotel settings were not found. Run SQL/starter_data.sql.");

            return new Settings
            {
                Id = reader.GetInt32("id"),
                HotelName = reader.GetString("hotel_name"),
                TaxRate = reader.GetDecimal("tax_rate")
            };
        }
        public void Save(string hotelName, decimal taxRate)
        {
            hotelName = (hotelName ?? string.Empty).Trim();
            if (hotelName.Length == 0)
                throw new ArgumentException("Hotel name cannot be empty.", nameof(hotelName));
            if (hotelName.Length > 100)
                throw new ArgumentException("Hotel name cannot exceed 100 characters.", nameof(hotelName));
            if (taxRate < 0m || taxRate > 1m)
                throw new ArgumentOutOfRangeException(nameof(taxRate), "Tax rate must be between 0 and 1 (0% to 100%).");
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            const string sql = @"
                UPDATE settings
                SET hotel_name = @hotelName,
                    tax_rate = @taxRate
                WHERE id = @id;";
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@hotelName", hotelName);
            command.Parameters.AddWithValue("@taxRate", taxRate);
            command.Parameters.AddWithValue("@id", 1);
            int affectedRows = command.ExecuteNonQuery();
            if (affectedRows == 0)
            {         
                using var check = new MySqlCommand(
                    "SELECT COUNT(*) FROM settings WHERE id = @id;", connection);
                check.Parameters.AddWithValue("@id", 1);
                if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    throw new InvalidOperationException("Hotel settings row (id = 1) does not exist.");
            }
        }
    }
}
