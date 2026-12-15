using System;
using System.Drawing;
using System.Windows.Forms;
using HotelBooking.Models;
using HotelBooking.Services;

namespace HotelBooking
{
    // step 3 of booking: shows the reservation number and the totals
    public class ConfirmationForm : BaseForm
    {
        public ConfirmationForm(Reservation booking, string customerName, Room room)
        {
            StartPosition = FormStartPosition.CenterParent;

            var title = new Label
            {
                Text = "Booking confirmed",
                Dock = DockStyle.Top,
                Height = 60,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(32) };

            var number = new Label
            {
                Text = "Reservation number: " + BookingService.FormatReservationNumber(booking.ReservationId),
                Dock = DockStyle.Top,
                Height = 48,
                Font = Theme.Heading(20f),
                ForeColor = Theme.Primary
            };

            var table = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            int nights = (booking.CheckOut - booking.CheckIn).Days;
            Row(table, "Guest", customerName, false);
            Row(table, "Room", room.RoomType + " (Room " + room.RoomNumber + ")", false);
            Row(table, "Check-in", booking.CheckIn.ToString("ddd, MMM d, yyyy"), false);
            Row(table, "Check-out", booking.CheckOut.ToString("ddd, MMM d, yyyy"), false);
            Row(table, "Nights", nights.ToString(), false);
            Row(table, "Guests", booking.Guests.ToString(), false);
            Row(table, "Subtotal", booking.Subtotal.ToString("C2"), false);
            Row(table, "Tax (" + (booking.TaxRate * 100m).ToString("0.##") + "%)", booking.TaxAmount.ToString("C2"), false);
            Row(table, "Total", booking.TotalPrice.ToString("C2"), true);

            // the button sits in its own bottom strip so it keeps its 220px width
            // (docking the button itself would stretch it across the whole card)
            var home = new Button { Text = "BACK TO HOME", Size = new Size(220, 46) };
            Theme.StyleButton(home);
            home.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            var buttonBar = new Panel { Dock = DockStyle.Bottom, Height = 46 };
            buttonBar.Controls.Add(home);

            // fill first, then top pieces, then bottom button
            card.Controls.Add(table);
            card.Controls.Add(number);
            card.Controls.Add(buttonBar);

            ContentPanel.Controls.Add(card);
            ContentPanel.Controls.Add(title);
            AcceptButton = home;
        }

        private static void Row(TableLayoutPanel table, string label, string value, bool bold)
        {
            var font = new Font(Theme.BodyFont, bold ? 12f : 10.5f, bold ? FontStyle.Bold : FontStyle.Regular);
            table.Controls.Add(new Label { Text = label, AutoSize = true, Font = font, ForeColor = Theme.Primary, Margin = new Padding(0, 6, 0, 6) });
            table.Controls.Add(new Label { Text = value, AutoSize = true, Font = font, ForeColor = Theme.Primary, Margin = new Padding(0, 6, 0, 6) });
        }
    }
}
