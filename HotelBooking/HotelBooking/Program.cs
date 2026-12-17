using System;
using System.Windows.Forms;
using HotelBooking.Data;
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
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                }

                
                Application.Run(new WelcomeForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database connection failed:\n" + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
