
using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    public class MyBookingsRepository
    {
        // Retrieve all reservations belonging to a customer
        // using the email address provided during booking.
        public DataTable GetByEmail(string email)
        {
            string query = @"
                SELECT
                    r.reservation_id AS `Reservation ID`,
                    rm.room_number AS `Room`,
                    rm.room_type AS `Room Type`,
                    r.check_in AS `Check-in`,
                    r.check_out AS `Check-out`,
                    r.guests AS `Guests`,
                    r.subtotal AS `Subtotal`,
                    r.tax_amount AS `Tax`,
                    r.total_price AS `Total`,
                    r.status AS `Status`,
                    CASE
                        WHEN r.check_out > CURDATE()
                        THEN 'Upcoming'
                        ELSE 'Past'
                    END AS `Booking Period`
                FROM reservations r
                INNER JOIN customers c
                    ON c.customer_id = r.customer_id
                INNER JOIN rooms rm
                    ON rm.room_id = r.room_id
                WHERE LOWER(TRIM(c.email)) = LOWER(TRIM(@email))
                ORDER BY r.check_in DESC";

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@email", email.Trim());

            using var reader = command.ExecuteReader();

            DataTable bookings = new DataTable();
            bookings.Load(reader);

            return bookings;
        }

        // Customers can cancel their own confirmed
        // reservations before the check-in date.
        public bool CancelCustomerReservation(
            int reservationId,
            string email)
        {
            string query = @"
                UPDATE reservations r
                INNER JOIN customers c
                    ON c.customer_id = r.customer_id
                SET r.status = 'Cancelled'
                WHERE r.reservation_id = @reservationId
                  AND LOWER(TRIM(c.email)) = LOWER(TRIM(@email))
                  AND r.status = 'Confirmed'
                  AND r.check_in > CURDATE()";

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var command = new MySqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@reservationId", reservationId);

            command.Parameters.AddWithValue(
                "@email", email.Trim());

            return command.ExecuteNonQuery() > 0;
        }
    }
}
