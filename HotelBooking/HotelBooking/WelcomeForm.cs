using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBooking
{
    // first screen: big logo, tagline, Book a room button
    public class WelcomeForm : BaseForm
    {
        public WelcomeForm()
        {
            Text = "Welcome - The Hotel Reservations";

            // table layout so everything stays centered when resizing
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 14));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28));

            // the logo has cream text, so it sits on a dark green block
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
                string p = Theme.AssetPath("logo.png");
                if (!string.IsNullOrEmpty(p)) logo.Image = Image.FromFile(p);
            }
            catch { } // page still works without the picture
            logoBlock.Controls.Add(logo);

            var tagline = new Label
            {
                Text = "Welcome. Find and book your room in a few clicks.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.Body(12f),
                ForeColor = Theme.Primary
            };

            var bookButton = new Button { Text = "BOOK A ROOM", Size = new Size(260, 52), Anchor = AnchorStyles.None };
            Theme.StyleButton(bookButton);
            bookButton.Font = new Font(Theme.BodyFont, 11f, FontStyle.Bold);
            bookButton.Click += (s, e) => OpenSearch();

            layout.Controls.Add(logoBlock, 0, 0);
            layout.Controls.Add(tagline, 0, 1);
            layout.Controls.Add(bookButton, 0, 2);

            ContentPanel.Controls.Add(layout);
            AcceptButton = bookButton;
        }

        // hides the welcome screen while the search screen is open, shows it again when that closes
        private void OpenSearch()
        {
            Hide();
            using (var search = new SearchForm())
            {
                search.ShowDialog(this);
            }
            Show();
        }
    }
}
