using HotelBooking.Data;
using System.Windows.Forms;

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

                MessageBox.Show(
                    "Database connection successful!",
                    "Connection Test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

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
