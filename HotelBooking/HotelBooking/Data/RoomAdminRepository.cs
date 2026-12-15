using HotelBooking.Models;
using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    // room management for the admin: list, add, edit, change status, delete
    public class RoomAdminRepository
    {
        public List<Room> GetAll()
        {
            var rooms = new List<Room>();

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(@"
                SELECT room_id, room_number, room_type, capacity, price_per_night,
                       amenities, status, image_path
                FROM rooms
                ORDER BY room_number", connection);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                rooms.Add(new Room
                {
                    RoomId = reader.GetInt32("room_id"),
                    RoomNumber = reader.GetString("room_number"),
                    RoomType = reader.GetString("room_type"),
                    Capacity = reader.GetInt32("capacity"),
                    PricePerNight = reader.GetDecimal("price_per_night"),
                    Amenities = reader.IsDBNull(reader.GetOrdinal("amenities")) ? "" : reader.GetString("amenities"),
                    Status = reader.GetString("status"),
                    ImagePath = reader.IsDBNull(reader.GetOrdinal("image_path")) ? null : reader.GetString("image_path")
                });
            }
            return rooms;
        }

        public bool RoomNumberExists(string roomNumber, int excludeRoomId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM rooms WHERE room_number = @number AND room_id <> @id", connection);
            cmd.Parameters.AddWithValue("@number", roomNumber);
            cmd.Parameters.AddWithValue("@id", excludeRoomId);
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        public int Add(Room room)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(@"
                INSERT INTO rooms (room_number, room_type, capacity, price_per_night, amenities, status)
                VALUES (@number, @type, @capacity, @price, @amenities, 'InService')", connection);
            cmd.Parameters.AddWithValue("@number", room.RoomNumber);
            cmd.Parameters.AddWithValue("@type", room.RoomType);
            cmd.Parameters.AddWithValue("@capacity", room.Capacity);
            cmd.Parameters.AddWithValue("@price", room.PricePerNight);
            cmd.Parameters.AddWithValue("@amenities", room.Amenities);
            cmd.ExecuteNonQuery();
            return Convert.ToInt32(cmd.LastInsertedId);
        }

        public void Update(Room room)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(@"
                UPDATE rooms
                SET room_number = @number, room_type = @type, capacity = @capacity,
                    price_per_night = @price, amenities = @amenities
                WHERE room_id = @id", connection);
            cmd.Parameters.AddWithValue("@number", room.RoomNumber);
            cmd.Parameters.AddWithValue("@type", room.RoomType);
            cmd.Parameters.AddWithValue("@capacity", room.Capacity);
            cmd.Parameters.AddWithValue("@price", room.PricePerNight);
            cmd.Parameters.AddWithValue("@amenities", room.Amenities);
            cmd.Parameters.AddWithValue("@id", room.RoomId);
            cmd.ExecuteNonQuery();
        }

        // status is "InService" or "OutOfService"
        public void SetStatus(int roomId, string status)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(
                "UPDATE rooms SET status = @status WHERE room_id = @id", connection);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", roomId);
            cmd.ExecuteNonQuery();
        }

        // a room that has bookings cannot be deleted (set it out of service instead)
        public void Delete(int roomId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using (var check = new MySqlCommand(
                "SELECT COUNT(*) FROM reservations WHERE room_id = @id", connection))
            {
                check.Parameters.AddWithValue("@id", roomId);
                if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "This room has bookings, so it cannot be deleted. Set it out of service instead.");
            }

            using var cmd = new MySqlCommand("DELETE FROM rooms WHERE room_id = @id", connection);
            cmd.Parameters.AddWithValue("@id", roomId);
            cmd.ExecuteNonQuery();
        }
    }
}
