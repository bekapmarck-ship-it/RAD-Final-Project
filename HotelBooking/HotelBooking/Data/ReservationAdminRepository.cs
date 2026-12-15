using System.Data;
using HotelBooking.Models;
namespace HotelBooking.Data
{
    /// <summary>
    /// Backwards-compatible adapter for the existing admin form.
    /// Reservation data operations live in ReservationRepository.
    /// </summary>
    public class ReservationAdminRepository
    {
        private readonly ReservationRepository _repository = new ReservationRepository();

        public DataTable GetAll(string status, DateTime? from, DateTime? to)
        {
            return _repository.GetAll(new ReservationFilters
            {
                Status = status,
                FromDate = from,
                ToDate = to
            });
        }
        public bool Cancel(int reservationId)
        {
            return _repository.Cancel(reservationId);
        }
    }
}
