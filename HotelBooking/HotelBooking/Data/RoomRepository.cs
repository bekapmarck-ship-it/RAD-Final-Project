
using MySql.Data.MySqlClient;
using HotelBooking.Models;

namespace HotelBooking.Data
{
    public class RoomRepository
    {
        public List<Room> GetAvailableRooms(
            DateTime checkIn,
            DateTime checkOut,
            int guests)
        {
            var rooms = new List<Room>();

            using var connection = DatabaseHelper.GetConnection();

            connection.Open();

            string query = @"
                SELECT
                    r.room_id,
                    r.room_number,
                    r.room_type,
                    r.capacity,
                    r.price_per_night,
                    r.amenities,
                    r.status,
                    r.image_path

                FROM rooms r

                WHERE r.status = @status
                AND r.capacity >= @guests
                AND NOT EXISTS
                (
                    SELECT 1
                    FROM reservations res
                    WHERE res.room_id = r.room_id
                    AND res.status = @confirmed
                    AND res.check_in < @checkOut
                    AND res.check_out > @checkIn
                )
                ORDER BY r.price_per_night ASC";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue(
                "@status", "InService");
            command.Parameters.AddWithValue(
                "@guests", guests);
            command.Parameters.AddWithValue(
                "@confirmed", "Confirmed");
            command.Parameters.AddWithValue(
                "@checkIn", checkIn.Date);
            command.Parameters.AddWithValue(
                "@checkOut", checkOut.Date);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var room = new Room
                {
                    RoomId = reader.GetInt32("room_id"),
                    RoomNumber = reader.GetString("room_number"),
                    RoomType = reader.GetString("room_type"),
                    Capacity = reader.GetInt32("capacity"),
                    PricePerNight = reader.GetDecimal("price_per_night"),
                    Amenities = reader.IsDBNull(
                        reader.GetOrdinal("amenities"))
                        ? ""
                        : reader.GetString("amenities"),
                    Status = reader.GetString("status"),
                    ImagePath = reader.IsDBNull(
                        reader.GetOrdinal("image_path"))
                        ? null
                        : reader.GetString("image_path")
                };
                rooms.Add(room);
            }
            return rooms;
        }
    }
}
