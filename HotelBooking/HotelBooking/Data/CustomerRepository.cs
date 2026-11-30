
using MySql.Data.MySqlClient;
namespace HotelBooking.Data
{
    public class CustomerRepository
    {
        public int FindOrAdd(
            string name,
            string email,
            string phone)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                // Check whether customer already exists.
                string findQuery = @"
                    SELECT customer_id
                    FROM customers
                    WHERE email = @email
                    LIMIT 1";
                using var findCommand = new MySqlCommand(
                    findQuery,
                    connection,
                    transaction);
                findCommand.Parameters.AddWithValue(
                    "@email", email);
                object? existingId = findCommand.ExecuteScalar();
                if (existingId != null &&
                    existingId != DBNull.Value)
                {
                    transaction.Commit();
                    return Convert.ToInt32(existingId);
                }

                // Customer does not exist. Insert them.
                string insertQuery = @"
                    INSERT INTO customers
                    (
                        full_name,
                        email,
                        phone
                    )
                    VALUES
                    (
                        @name,
                        @email,
                        @phone
                    )";
                using var insertCommand = new MySqlCommand(
                    insertQuery,
                    connection,
                    transaction);
                insertCommand.Parameters.AddWithValue(
                    "@name", name);
                insertCommand.Parameters.AddWithValue(
                    "@email", email);
                insertCommand.Parameters.AddWithValue(
                    "@phone",
                    string.IsNullOrWhiteSpace(phone)
                        ? DBNull.Value
                        : phone);
                insertCommand.ExecuteNonQuery();
                int newCustomerId =
                    Convert.ToInt32(insertCommand.LastInsertedId);
                transaction.Commit();
                return newCustomerId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
