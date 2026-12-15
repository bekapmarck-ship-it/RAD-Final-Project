using System.Data;
using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    // reservation list and cancel for the admin
    public class ReservationAdminRepository
    {
        // status: "All", "Confirmed" or "Cancelled". from/to are optional (null = no limit).
        public DataTable GetAll(string status, DateTime? from, DateTime? to)
        {
            string sql = @"
                SELECT CONCAT('R', LPAD(r.reservation_id, 5, '0')) AS `ID`,
                       c.full_name      AS `Guest`,
                       c.email          AS `Email`,
                       rm.room_number   AS `Room`,
                       r.check_in       AS `Check-in`,
                       r.check_out      AS `Check-out`,
                       r.guests         AS `Guests`,
                       r.total_price    AS `Total`,
                       r.status         AS `Status`
                FROM reservations r
                JOIN customers c ON c.customer_id = r.customer_id
                JOIN rooms rm    ON rm.room_id = r.room_id
                WHERE 1 = 1";

            if (status != "All") sql += " AND r.status = @status";
            if (from.HasValue) sql += " AND r.check_out >= @from";
            if (to.HasValue) sql += " AND r.check_in <= @to";
            sql += " ORDER BY r.check_in DESC LIMIT 500";

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(sql, connection);
            if (status != "All") cmd.Parameters.AddWithValue("@status", status);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.Date);
            if (to.HasValue) cmd.Parameters.AddWithValue("@to", to.Value.Date);

            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }

        // returns false if it was already cancelled
        public bool Cancel(int reservationId)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var cmd = new MySqlCommand(@"
                UPDATE reservations SET status = 'Cancelled'
                WHERE reservation_id = @id AND status = 'Confirmed'", connection);
            cmd.Parameters.AddWithValue("@id", reservationId);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
