using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    public class CustomerRepository
    {
        public int FindOrAdd(string name, string email, string phone)
        {
            name = (name ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();
            phone = (phone ?? string.Empty).Trim();

            if (name.Length == 0)
                throw new ArgumentException("Customer name cannot be empty.", nameof(name));
            if (email.Length == 0)
                throw new ArgumentException("Customer email cannot be empty.", nameof(email));
            if (name.Length > 100)
                throw new ArgumentException("Customer name cannot exceed 100 characters.", nameof(name));
            if (email.Length > 150)
                throw new ArgumentException("Customer email cannot exceed 150 characters.", nameof(email));
            if (phone.Length > 30)
                throw new ArgumentException("Customer phone cannot exceed 30 characters.", nameof(phone));

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            const string sql = @"
                INSERT INTO customers (full_name, email, phone)
                VALUES (@name, @email, @phone)
                ON DUPLICATE KEY UPDATE customer_id = LAST_INSERT_ID(customer_id);";

            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(phone) ? DBNull.Value : phone);
            command.ExecuteNonQuery();

            return Convert.ToInt32(command.LastInsertedId);
        }
    }
}
