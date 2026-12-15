
using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelBooking.Data;

namespace HotelBooking
{
    // Shared look for every screen.
    public class BaseForm : Form
    {
        protected readonly Panel HeaderPanel = new Panel();
        protected readonly Panel ContentPanel = new Panel();
        protected readonly PictureBox LogoBox = new PictureBox();
        protected readonly Label HotelNameLabel = new Label();

        private string _hotelName = "The Hotel";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string HotelName
        {
            get => _hotelName;
            set
            {
                _hotelName = string.IsNullOrWhiteSpace(value)
                    ? "The Hotel"
                    : value.Trim();

                HotelNameLabel.Text = _hotelName.ToUpperInvariant();
                Text = _hotelName;
            }
        }

        public BaseForm()
        {
            BackColor = Theme.Background;
            ForeColor = Theme.Primary;
            Font = Theme.Body();
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1100, 720);
            MinimumSize = new Size(900, 600);

            LoadIcon();

            // Header
            HeaderPanel.Dock = DockStyle.Top;
            HeaderPanel.Height = 84;
            HeaderPanel.BackColor = Theme.Primary;
            HeaderPanel.Padding = new Padding(30, 10, 30, 10);

            LogoBox.Dock = DockStyle.Left;
            LogoBox.Width = 90;
            LogoBox.SizeMode = PictureBoxSizeMode.Zoom;
            LogoBox.BackColor = Color.Transparent;

            LoadLogo();

            HotelNameLabel.Dock = DockStyle.Fill;
            HotelNameLabel.Text = _hotelName.ToUpperInvariant();
            HotelNameLabel.Font = Theme.Heading(22f);
            HotelNameLabel.ForeColor = Theme.TextLight;
            HotelNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            HotelNameLabel.Padding = new Padding(15, 0, 0, 0);

            var line = new Panel
            {
                Dock = DockStyle.Top,
                Height = 2,
                BackColor = Theme.Accent
            };

            HeaderPanel.Controls.Add(HotelNameLabel);
            HeaderPanel.Controls.Add(LogoBox);

            // Content area
            ContentPanel.Dock = DockStyle.Fill;
            ContentPanel.BackColor = Theme.Background;
            ContentPanel.Padding = new Padding(40, 24, 40, 24);

            Controls.Add(ContentPanel);
            Controls.Add(line);
            Controls.Add(HeaderPanel);
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode)
                return;

            try
            {
                var settings = await Task.Run(
                    () => new SettingsRepository().Get()
                );

                HotelName = settings.HotelName;
            }
            catch
            {
                // Keep the default hotel name if the database is unavailable.
            }
        }

        private void LoadLogo()
        {
            try
            {
                string? path = Theme.AssetPath("logo_icon.png");

                if (path != null)
                {
                    LogoBox.Image = Image.FromFile(path);
                }
            }
            catch
            {
                // The application still runs without the logo.
            }
        }

        private void LoadIcon()
        {
            try
            {
                string? path = Theme.AssetPath("app_icon.ico");

                if (path != null)
                {
                    Icon = new Icon(path);
                }
            }
            catch
            {
                // The application still runs without the icon.
            }
        }
    }
}
