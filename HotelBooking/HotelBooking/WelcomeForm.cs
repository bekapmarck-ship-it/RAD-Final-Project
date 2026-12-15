
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBooking
{
    // First screen: welcome message and main navigation links.
    public class WelcomeForm : BaseForm
    {
        public WelcomeForm()
        {
            Text = "Welcome - The Hotel Reservations";

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent,
                Padding = new Padding(20, 10, 20, 10)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100)
            );

            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 14));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 12));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 16));

            // Logo area
            var logoBlock = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Primary,
                Padding = new Padding(30),
                Margin = new Padding(100, 0, 100, 12)
            };

            var logo = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            try
            {
                string? path = Theme.AssetPath("logo.png");

                if (path != null)
                    logo.Image = Image.FromFile(path);
            }
            catch
            {
                // Welcome screen still works without the logo.
            }

            logoBlock.Controls.Add(logo);

            // Welcome message
            var tagline = new Label
            {
                Text = "Welcome. Find and book your room in a few clicks.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.Body(12f),
                ForeColor = Theme.Primary
            };

            // Navigation links
            var linksPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Anchor = AnchorStyles.None,
                AutoSize = true
            };

            var myBookingsLink = new LinkLabel
            {
                Text = "My Bookings",
                AutoSize = true,
                Font = Theme.Body(11f),
                LinkColor = Theme.Primary,
                ActiveLinkColor = Theme.Accent,
                VisitedLinkColor = Theme.Primary,
                Margin = new Padding(20, 12, 35, 5)
            };

            myBookingsLink.Click += (s, e) => OpenMyBookings();

            var adminLink = new LinkLabel
            {
                Text = "Admin Login",
                AutoSize = true,
                Font = Theme.Body(11f),
                LinkColor = Theme.Primary,
                ActiveLinkColor = Theme.Accent,
                VisitedLinkColor = Theme.Primary,
                Margin = new Padding(35, 12, 20, 5)
            };

            adminLink.Click += AdminLink_Click;

            linksPanel.Controls.Add(myBookingsLink);
            linksPanel.Controls.Add(adminLink);

            // Booking button
            var bookButton = new Button
            {
                Text = "BOOK A ROOM",
                Size = new Size(260, 52),
                Anchor = AnchorStyles.None
            };

            Theme.StyleButton(bookButton);
            bookButton.Font = new Font(
                Theme.BodyFont,
                11f,
                FontStyle.Bold
            );

            bookButton.Click += (s, e) => OpenSearch();

            layout.Controls.Add(logoBlock, 0, 0);
            layout.Controls.Add(tagline, 0, 1);
            layout.Controls.Add(linksPanel, 0, 2);
            layout.Controls.Add(bookButton, 0, 3);

            ContentPanel.Controls.Add(layout);

            AcceptButton = bookButton;
        }

        // Opens the room search screen.
        private void OpenSearch()
        {
            Hide();

            using (var search = new SearchForm())
            {
                search.ShowDialog(this);
            }

            Show();
        }

        // Opens customer bookings.
        private void OpenMyBookings()
        {
            Hide();

            using (var bookings = new MyBookingsForm())
            {
                bookings.ShowDialog(this);
            }

            Show();
        }

        // Opens the admin login and dashboard.
        private void AdminLink_Click(object? sender, EventArgs e)
        {
            using (var login = new AdminLoginForm())
            {
                if (login.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            using (var dashboard = new AdminDashboardForm())
            {
                dashboard.ShowDialog(this);
            }

            // Refresh the hotel name in case the admin changed settings.
            var settings = new HotelBooking.Data.SettingsRepository().Get();
            HotelName = settings.HotelName;
        }
    }
}
