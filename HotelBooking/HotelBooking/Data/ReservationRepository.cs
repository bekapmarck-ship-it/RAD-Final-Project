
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
    }
}
