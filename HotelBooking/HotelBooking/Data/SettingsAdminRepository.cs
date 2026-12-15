using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    // saves the hotel name and tax rate (taxRate is a fraction: 0.05 = 5%)
    public class SettingsAdminRepository
    {
        public void Save(string hotelName, decimal taxRate)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(
                "UPDATE settings SET hotel_name = @name, tax_rate = @rate WHERE id = 1", connection);
            cmd.Parameters.AddWithValue("@name", hotelName);
            cmd.Parameters.AddWithValue("@rate", taxRate);
            cmd.ExecuteNonQuery();
        }
    }
}
