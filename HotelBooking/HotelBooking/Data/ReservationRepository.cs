
using MySql.Data.MySqlClient;
using HotelBooking.Models;
namespace HotelBooking.Data
{
    public class ReservationRepository
    {
        public int Add(Reservation reservation)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            string query = @"
                INSERT INTO reservations
                (
                    customer_id,
                    room_id,
                    check_in,
                    check_out,
                    guests,
                    subtotal,
                    tax_rate,
                    tax_amount,
                    total_price,
                    status
                )
                VALUES
                (
                    @customerId,
                    @roomId,
                    @checkIn,
                    @checkOut,
                    @guests,
                    @subtotal,
                    @taxRate,
                    @taxAmount,
                    @totalPrice,
                    @status
                )";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue(
                "@customerId", reservation.CustomerId);
            command.Parameters.AddWithValue(
                "@roomId", reservation.RoomId);
            command.Parameters.AddWithValue(
                "@checkIn", reservation.CheckIn.Date);
            command.Parameters.AddWithValue(
                "@checkOut", reservation.CheckOut.Date);
            command.Parameters.AddWithValue(
                "@guests", reservation.Guests);
            command.Parameters.AddWithValue(
                "@subtotal", reservation.Subtotal);
            command.Parameters.AddWithValue(
                "@taxRate", reservation.TaxRate);
            command.Parameters.AddWithValue(
                "@taxAmount", reservation.TaxAmount);
            command.Parameters.AddWithValue(
                "@totalPrice", reservation.TotalPrice);
            command.Parameters.AddWithValue(
                "@status", "Confirmed");
            command.ExecuteNonQuery();
            return Convert.ToInt32(command.LastInsertedId);
        }

        // all bookings for one email, newest stay first (My Bookings screen)
        public List<BookingSummary> GetByEmail(string email)
        {
            var bookings = new List<BookingSummary>();
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            string query = @"
                SELECT
                    res.reservation_id,
                    r.room_number,
                    r.room_type,
                    res.check_in,
                    res.check_out,
                    res.guests,
                    res.total_price,
                    res.status
                FROM reservations res
                JOIN customers c ON c.customer_id = res.customer_id
                JOIN rooms r     ON r.room_id     = res.room_id
                WHERE c.email = @email
                ORDER BY res.check_in DESC";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@email", email);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                bookings.Add(new BookingSummary
                {
                    ReservationId = reader.GetInt32("reservation_id"),
                    RoomNumber = reader.GetString("room_number"),
                    RoomType = reader.GetString("room_type"),
                    CheckIn = reader.GetDateTime("check_in"),
                    CheckOut = reader.GetDateTime("check_out"),
                    Guests = reader.GetInt32("guests"),
                    TotalPrice = reader.GetDecimal("total_price"),
                    Status = reader.GetString("status")
                });
            }
            return bookings;
        }

        // one reservation, or null if the id does not exist
        public Reservation? GetById(int reservationId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            string query = @"
                SELECT reservation_id, customer_id, room_id, check_in, check_out, guests,
                       subtotal, tax_rate, tax_amount, total_price, status, created_at
                FROM reservations
                WHERE reservation_id = @id";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", reservationId);
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;
            return new Reservation
            {
                ReservationId = reader.GetInt32("reservation_id"),
                CustomerId = reader.GetInt32("customer_id"),
                RoomId = reader.GetInt32("room_id"),
                CheckIn = reader.GetDateTime("check_in"),
                CheckOut = reader.GetDateTime("check_out"),
                Guests = reader.GetInt32("guests"),
                Subtotal = reader.GetDecimal("subtotal"),
                TaxRate = reader.GetDecimal("tax_rate"),
                TaxAmount = reader.GetDecimal("tax_amount"),
                TotalPrice = reader.GetDecimal("total_price"),
                Status = reader.GetString("status"),
                CreatedAt = reader.GetDateTime("created_at")
            };
        }

        // sets a booking to Cancelled, but only if it is still Confirmed and has not started.
        // the rule is in the WHERE so it holds even if the booking changed since it was read.
        // returns false if nothing was changed.
        public bool Cancel(int reservationId, DateTime today)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            string query = @"
                UPDATE reservations
                SET status = 'Cancelled'
                WHERE reservation_id = @id
                  AND status = 'Confirmed'
                  AND check_in > @today";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", reservationId);
            command.Parameters.AddWithValue("@today", today.Date);
            return command.ExecuteNonQuery() == 1;
        }
    }
}
