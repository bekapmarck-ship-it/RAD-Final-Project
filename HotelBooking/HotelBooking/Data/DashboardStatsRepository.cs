
using System.Data;
using MySql.Data.MySqlClient;

namespace HotelBooking.Data
{
    public class DashboardStatsRepository
    {
        public DataTable GetSummary()
        {
            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM rooms)
                        AS TotalRooms,

                    (SELECT COUNT(*) FROM reservations)
                        AS TotalReservations,

                    (SELECT COUNT(*)
                     FROM reservations
                     WHERE status = 'Confirmed')
                        AS ConfirmedReservations,

                    (SELECT COUNT(*)
                     FROM reservations
                     WHERE status = 'Cancelled')
                        AS CancelledReservations,

                    COALESCE(
                        (SELECT SUM(total_price)
                         FROM reservations
                         WHERE status = 'Confirmed'),
                        0
                    ) AS ConfirmedRevenue";

            using var connection = DatabaseHelper.GetConnection();
            connection.Open();

            using var command = new MySqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            DataTable result = new DataTable();
            result.Load(reader);

            return result;
        }
    }
}
