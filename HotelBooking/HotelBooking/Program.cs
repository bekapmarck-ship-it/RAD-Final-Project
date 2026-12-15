using HotelBooking.Data;
using System.Windows.Forms;

namespace HotelBooking
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Fail early with a clear message if the local MySQL configuration is missing
                // or the database cannot be reached. No success popup is shown during normal use.
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                }

                Application.Run(new WelcomeForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The application could not connect to the hotel database.\n\n" + ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
