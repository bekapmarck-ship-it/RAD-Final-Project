using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    // admin login: checks the password against the bcrypt hash in the admins table
    public class AdminRepository
    {
        public bool ValidateLogin(string username, string password)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT password_hash FROM admins WHERE username = @username", connection);
            cmd.Parameters.AddWithValue("@username", username);

            object? value = cmd.ExecuteScalar();
            if (value == null || value == DBNull.Value) return false;

            try
            {
                return global::BCrypt.Net.BCrypt.Verify(password, value.ToString()!);
            }
            catch
            {
                // the stored value is not a valid hash
                return false;
            }
        }
    }
}
