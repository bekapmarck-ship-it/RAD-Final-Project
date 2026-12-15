namespace HotelBooking.Models
{
    /// Optional filters used by the administrator reservation list.
    public class ReservationFilters
    {
        public string Status { get; set; } = "All";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? RoomNumber { get; set; }
    }
}
