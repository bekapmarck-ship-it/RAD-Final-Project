
namespace HotelBooking.Models
{
    // one row on the My Bookings screen: a reservation plus the room details to show with it
    public class BookingSummary
    {
        public int ReservationId { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public int Guests { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "";
    }
}
