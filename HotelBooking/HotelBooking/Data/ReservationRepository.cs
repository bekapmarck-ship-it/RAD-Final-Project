using System.Data;
using HotelBooking.Models;
using MySql.Data.MySqlClient;
namespace HotelBooking.Data
{
    public class ReservationRepository
    {
        public int Add(Reservation reservation)
        {
            ArgumentNullException.ThrowIfNull(reservation);

            if (reservation.CheckOut.Date <= reservation.CheckIn.Date)
                throw new ArgumentException("Check-out must be after check-in.", nameof(reservation));
            if (reservation.Guests < 1)
                throw new ArgumentException("Guests must be at least one.", nameof(reservation));
            if (reservation.CustomerId < 1 || reservation.RoomId < 1)
                throw new ArgumentException("A valid customer and room are required.", nameof(reservation));
            if (reservation.Subtotal < 0m || reservation.TaxRate < 0m || reservation.TaxRate > 1m || reservation.TaxAmount < 0m)
                throw new ArgumentException("Reservation price and tax values are invalid.", nameof(reservation));
            if (reservation.TotalPrice != reservation.Subtotal + reservation.TaxAmount)
                throw new ArgumentException("Total price must equal subtotal plus tax amount.", nameof(reservation));

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                int capacity;
                string roomStatus;
                const string roomSql = @"
                    SELECT capacity, status
                    FROM rooms
                    WHERE room_id = @roomId
                    FOR UPDATE;";
                using (var roomCommand = new MySqlCommand(roomSql, connection, transaction))
                {
                    roomCommand.Parameters.AddWithValue("@roomId", reservation.RoomId);
                    using var reader = roomCommand.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException("The selected room no longer exists.");
                    capacity = reader.GetInt32("capacity");
                    roomStatus = reader.GetString("status");
                }

                if (roomStatus != "InService")
                    throw new InvalidOperationException("The selected room is out of service.");
                if (reservation.Guests > capacity)
                    throw new InvalidOperationException("The selected room does not have enough guest capacity.");
                const string overlapSql = @"
                    SELECT COUNT(*)
                    FROM reservations
                    WHERE room_id = @roomId
                      AND status = @confirmedStatus
                      AND check_in < @checkOut
                      AND check_out > @checkIn;";
                using (var overlapCommand = new MySqlCommand(overlapSql, connection, transaction))
                {
                    overlapCommand.Parameters.AddWithValue("@roomId", reservation.RoomId);
                    overlapCommand.Parameters.AddWithValue("@confirmedStatus", "Confirmed");
                    overlapCommand.Parameters.AddWithValue("@checkIn", reservation.CheckIn.Date);
                    overlapCommand.Parameters.AddWithValue("@checkOut", reservation.CheckOut.Date);
                    if (Convert.ToInt64(overlapCommand.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("This room already has a confirmed booking for some or all of those dates.");
                }
                const string insertSql = @"
                    INSERT INTO reservations
                    (customer_id, room_id, check_in, check_out, guests,
                     subtotal, tax_rate, tax_amount, total_price, status)
                    VALUES
                    (@customerId, @roomId, @checkIn, @checkOut, @guests,
                     @subtotal, @taxRate, @taxAmount, @totalPrice, @status);";
                using var command = new MySqlCommand(insertSql, connection, transaction);
                command.Parameters.AddWithValue("@customerId", reservation.CustomerId);
                command.Parameters.AddWithValue("@roomId", reservation.RoomId);
                command.Parameters.AddWithValue("@checkIn", reservation.CheckIn.Date);
                command.Parameters.AddWithValue("@checkOut", reservation.CheckOut.Date);
                command.Parameters.AddWithValue("@guests", reservation.Guests);
                command.Parameters.AddWithValue("@subtotal", reservation.Subtotal);
                command.Parameters.AddWithValue("@taxRate", reservation.TaxRate);
                command.Parameters.AddWithValue("@taxAmount", reservation.TaxAmount);
                command.Parameters.AddWithValue("@totalPrice", reservation.TotalPrice);
                command.Parameters.AddWithValue("@status", "Confirmed");
                command.ExecuteNonQuery();

                int reservationId = Convert.ToInt32(command.LastInsertedId);
                transaction.Commit();
                return reservationId;
            }
            catch
            {
                try { transaction.Rollback(); } catch { /* preserve the original exception */ }
                throw;
            }
        }
                public DataTable GetAll(ReservationFilters? filters = null)
        {
            filters ??= new ReservationFilters();
            string status = string.IsNullOrWhiteSpace(filters.Status) ? "All" : filters.Status.Trim();
            if (status != "All" && status != "Confirmed" && status != "Cancelled")
                throw new ArgumentException("Status must be All, Confirmed, or Cancelled.", nameof(filters));
            if (filters.FromDate.HasValue && filters.ToDate.HasValue && filters.FromDate.Value.Date > filters.ToDate.Value.Date)
                throw new ArgumentException("The start date cannot be after the end date.", nameof(filters));
            const string sql = @"
                SELECT r.reservation_id AS `ID`,
                       c.full_name AS `Guest`,
                       c.email AS `Email`,
                       rm.room_number AS `Room`,
                       r.check_in AS `Check-in`,
                       r.check_out AS `Check-out`,
                       r.guests AS `Guests`,
                       r.subtotal AS `Subtotal`,
                       r.tax_amount AS `Tax`,
                       r.total_price AS `Total`,
                       r.status AS `Status`
                FROM reservations r
                INNER JOIN customers c ON c.customer_id = r.customer_id
                INNER JOIN rooms rm ON rm.room_id = r.room_id
                WHERE (@status = @allStatus OR r.status = @status)
                  AND (@fromDate IS NULL OR r.check_out >= @fromDate)
                  AND (@toDate IS NULL OR r.check_in <= @toDate)
                  AND (@roomNumber IS NULL OR rm.room_number = @roomNumber)
                ORDER BY r.check_in DESC, r.reservation_id DESC
                LIMIT @limit;";
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@allStatus", "All");
            command.Parameters.Add("@fromDate", MySqlDbType.Date).Value =
                filters.FromDate.HasValue ? filters.FromDate.Value.Date : DBNull.Value;
            command.Parameters.Add("@toDate", MySqlDbType.Date).Value =
                filters.ToDate.HasValue ? filters.ToDate.Value.Date : DBNull.Value;
            string roomNumber = (filters.RoomNumber ?? string.Empty).Trim();
            command.Parameters.Add("@roomNumber", MySqlDbType.VarChar).Value =
                roomNumber.Length == 0 ? DBNull.Value : roomNumber;
            command.Parameters.AddWithValue("@limit", 2000);

            using var reader = command.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            return table;
        }

        public bool Cancel(int reservationId)
        {
            if (reservationId < 1)
                throw new ArgumentOutOfRangeException(nameof(reservationId));

            const string sql = @"
                UPDATE reservations
                SET status = @cancelledStatus
                WHERE reservation_id = @reservationId
                  AND status = @confirmedStatus;";
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            using var command = new MySqlCommand(sql, connection);
            command.Parameters.AddWithValue("@cancelledStatus", "Cancelled");
            command.Parameters.AddWithValue("@reservationId", reservationId);
            command.Parameters.AddWithValue("@confirmedStatus", "Confirmed");
            return command.ExecuteNonQuery() > 0;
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
                WHERE LOWER(TRIM(c.email)) = LOWER(TRIM(@email))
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

        // customer cancel: sets a booking to Cancelled, but only if it belongs to this email,
        // is still Confirmed and has not started. the rules are in the WHERE so they hold
        // even if the booking changed since it was read. returns false if nothing was changed.
        public bool CancelForCustomer(int reservationId, string email, DateTime today)
        {
            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            string query = @"
                UPDATE reservations r
                JOIN customers c ON c.customer_id = r.customer_id
                SET r.status = 'Cancelled'
                WHERE r.reservation_id = @id
                  AND LOWER(TRIM(c.email)) = LOWER(TRIM(@email))
                  AND r.status = 'Confirmed'
                  AND r.check_in > @today";
            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", reservationId);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@today", today.Date);
            return command.ExecuteNonQuery() == 1;
        }
    }
}
