using System.Net.Mail;
using HotelBooking.Data;
using HotelBooking.Models;
using MySql.Data.MySqlClient;

namespace HotelBooking.Services
{
    // a message that is safe to show to the customer
    public class BookingException : Exception
    {
        public BookingException(string message) : base(message) { }
    }

    // price breakdown for a stay
    public class BookingQuote
    {
        public int Nights { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Total { get; set; }
    }

    // booking rules: validate, price with tax, and save without double-booking
    public class BookingService
    {
        private readonly RoomRepository _rooms = new RoomRepository();
        private readonly SettingsRepository _settings = new SettingsRepository();
        private readonly CustomerRepository _customers = new CustomerRepository();
        private readonly ReservationRepository _reservations = new ReservationRepository();

        // only a confirmed booking whose check-in is after today can be cancelled
        public static bool CanCancel(string status, DateTime checkIn)
        {
            return status == "Confirmed" && checkIn.Date > DateTime.Today;
        }

        public List<BookingSummary> GetBookingsByEmail(string email)
        {
            email = (email ?? "").Trim();
            if (email.Length == 0 || !MailAddress.TryCreate(email, out _))
                throw new BookingException("Please enter a valid email address.");
            return _reservations.GetByEmail(email);
        }

        // customer cancel: the booking must belong to this email
        public void Cancel(int reservationId, string email)
        {
            Reservation? booking = _reservations.GetById(reservationId);
            if (booking == null)
                throw new BookingException("That booking was not found.");
            if (booking.Status != "Confirmed")
                throw new BookingException("This booking is already cancelled.");
            if (booking.CheckIn.Date <= DateTime.Today)
                throw new BookingException("Only future bookings can be cancelled. This stay starts on "
                    + booking.CheckIn.ToString("MMM d, yyyy") + ".");

            // the UPDATE checks the rules again (and that the email matches),
            // in case the booking changed just now
            if (!_reservations.CancelForCustomer(reservationId, email ?? "", DateTime.Today))
                throw new BookingException("This booking could not be cancelled. Please search again.");
        }

        // returns null when everything is OK, otherwise the message to show
        public static string? ValidateSearch(DateTime checkIn, DateTime checkOut, int guests)
        {
            if (checkIn.Date < DateTime.Today) return "Check-in cannot be in the past.";
            if (checkOut.Date <= checkIn.Date) return "Check-out must be after check-in.";
            if (guests < 1) return "Guests must be at least 1.";
            return null;
        }

        public static string FormatReservationNumber(int reservationId)
        {
            return "R" + reservationId.ToString("D5");
        }

        // nights x price = subtotal, tax = subtotal x rate, total = subtotal + tax (2 decimals)
        // example: 2 nights at 100.00 with rate 0.05 -> 200.00 + 10.00 = 210.00
        public static BookingQuote CalculateQuote(decimal pricePerNight, int nights, decimal taxRate)
        {
            decimal subtotal = Math.Round(pricePerNight * nights, 2, MidpointRounding.AwayFromZero);
            decimal tax = Math.Round(subtotal * taxRate, 2, MidpointRounding.AwayFromZero);
            return new BookingQuote
            {
                Nights = nights,
                Subtotal = subtotal,
                TaxRate = taxRate,
                TaxAmount = tax,
                Total = subtotal + tax
            };
        }

        public List<Room> SearchRooms(DateTime checkIn, DateTime checkOut, int guests)
        {
            string? error = ValidateSearch(checkIn, checkOut, guests);
            if (error != null) throw new BookingException(error);
            return _rooms.GetAvailableRooms(checkIn, checkOut, guests);
        }

        // used to show the price before the customer confirms (tax rate comes from Settings)
        public BookingQuote GetQuote(Room room, DateTime checkIn, DateTime checkOut)
        {
            int nights = (checkOut.Date - checkIn.Date).Days;
            decimal taxRate = _settings.Get().TaxRate;
            return CalculateQuote(room.PricePerNight, nights, taxRate);
        }

        // saves a booking. the room row is locked inside a transaction, so two people
        // booking the same room at the same time cannot both succeed.
        public Reservation CreateBooking(string name, string email, string phone,
            Room room, DateTime checkIn, DateTime checkOut, int guests)
        {
            name = (name ?? "").Trim();
            email = (email ?? "").Trim();
            phone = (phone ?? "").Trim();

            if (name.Length == 0) throw new BookingException("Please enter your name.");
            if (email.Length == 0 || !MailAddress.TryCreate(email, out _))
                throw new BookingException("Please enter a valid email address.");

            string? error = ValidateSearch(checkIn, checkOut, guests);
            if (error != null) throw new BookingException(error);
            if (guests > room.Capacity)
                throw new BookingException("This room sleeps up to " + room.Capacity + " guests.");

            int customerId = _customers.FindOrAdd(name, email, phone);

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();
            // READ COMMITTED: after we get the lock we see bookings the other person just saved
            using var tx = connection.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            try
            {
                decimal pricePerNight;

                // 1. lock this room. a second booking for the same room waits here.
                using (var cmd = new MySqlCommand(
                    "SELECT price_per_night, status FROM rooms WHERE room_id = @roomId FOR UPDATE",
                    connection, tx))
                {
                    cmd.Parameters.AddWithValue("@roomId", room.RoomId);
                    using var reader = cmd.ExecuteReader();
                    if (!reader.Read()) throw new BookingException("This room no longer exists.");
                    if (reader.GetString("status") != "InService")
                        throw new BookingException("This room is not available.");
                    pricePerNight = reader.GetDecimal("price_per_night");
                }

                // 2. current tax rate
                decimal taxRate;
                using (var cmd = new MySqlCommand(
                    "SELECT tax_rate FROM settings WHERE id = 1", connection, tx))
                {
                    object? value = cmd.ExecuteScalar();
                    if (value == null || value == DBNull.Value)
                        throw new BookingException("Hotel settings are missing.");
                    taxRate = Convert.ToDecimal(value);
                }

                // 3. check again that nobody booked it for these dates
                using (var cmd = new MySqlCommand(@"
                    SELECT COUNT(*) FROM reservations
                    WHERE room_id = @roomId
                      AND status = 'Confirmed'
                      AND check_in < @checkOut
                      AND check_out > @checkIn", connection, tx))
                {
                    cmd.Parameters.AddWithValue("@roomId", room.RoomId);
                    cmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
                    cmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
                    long overlaps = Convert.ToInt64(cmd.ExecuteScalar());
                    if (overlaps > 0)
                        throw new BookingException(
                            "Sorry, this room was just booked for those dates. Please search again.");
                }

                // 4. save the reservation (price and tax are saved with it)
                int nights = (checkOut.Date - checkIn.Date).Days;
                BookingQuote quote = CalculateQuote(pricePerNight, nights, taxRate);
                int reservationId;

                using (var cmd = new MySqlCommand(@"
                    INSERT INTO reservations
                        (customer_id, room_id, check_in, check_out, guests,
                         subtotal, tax_rate, tax_amount, total_price, status)
                    VALUES
                        (@customerId, @roomId, @checkIn, @checkOut, @guests,
                         @subtotal, @taxRate, @taxAmount, @totalPrice, 'Confirmed')", connection, tx))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
                    cmd.Parameters.AddWithValue("@roomId", room.RoomId);
                    cmd.Parameters.AddWithValue("@checkIn", checkIn.Date);
                    cmd.Parameters.AddWithValue("@checkOut", checkOut.Date);
                    cmd.Parameters.AddWithValue("@guests", guests);
                    cmd.Parameters.AddWithValue("@subtotal", quote.Subtotal);
                    cmd.Parameters.AddWithValue("@taxRate", quote.TaxRate);
                    cmd.Parameters.AddWithValue("@taxAmount", quote.TaxAmount);
                    cmd.Parameters.AddWithValue("@totalPrice", quote.Total);
                    cmd.ExecuteNonQuery();
                    reservationId = Convert.ToInt32(cmd.LastInsertedId);
                }

                tx.Commit();

                return new Reservation
                {
                    ReservationId = reservationId,
                    CustomerId = customerId,
                    RoomId = room.RoomId,
                    CheckIn = checkIn.Date,
                    CheckOut = checkOut.Date,
                    Guests = guests,
                    Subtotal = quote.Subtotal,
                    TaxRate = quote.TaxRate,
                    TaxAmount = quote.TaxAmount,
                    TotalPrice = quote.Total,
                    Status = "Confirmed",
                    CreatedAt = DateTime.Now
                };
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }
    }
}
