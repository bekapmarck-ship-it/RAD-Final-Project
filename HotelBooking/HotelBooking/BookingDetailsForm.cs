using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelBooking.Models;
using HotelBooking.Services;

namespace HotelBooking
{
    // step 2 of booking: customer details + price summary + confirm
    public class BookingDetailsForm : BaseForm
    {
        private readonly Room _room;
        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _guests;
        private readonly BookingService _service = new BookingService();

        private readonly TextBox _name = new TextBox();
        private readonly TextBox _email = new TextBox();
        private readonly TextBox _phone = new TextBox();
        private readonly Label _error = new Label();
        private readonly Button _confirm = new Button();
        private readonly Button _back = new Button();

        private readonly Label _subtotalValue = new Label();
        private readonly Label _taxLabel = new Label();
        private readonly Label _taxValue = new Label();
        private readonly Label _totalValue = new Label();

        public BookingDetailsForm(Room room, DateTime checkIn, DateTime checkOut, int guests)
        {
            _room = room;
            _checkIn = checkIn.Date;
            _checkOut = checkOut.Date;
            _guests = guests;

            StartPosition = FormStartPosition.CenterParent;

            var title = new Label
            {
                Text = "Your details",
                Dock = DockStyle.Top,
                Height = 60,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            body.Controls.Add(BuildForm(), 0, 0);
            body.Controls.Add(BuildSummary(), 1, 0);

            // fill first, then the top piece
            ContentPanel.Controls.Add(body);
            ContentPanel.Controls.Add(title);

            LoadQuote();
        }

        private Control BuildForm()
        {
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 16, 24, 0)
            };

            foreach (var box in new[] { _name, _email, _phone })
            {
                box.Width = 420;
                box.Font = Theme.Body(11f);
                box.BorderStyle = BorderStyle.FixedSingle;
                box.Margin = new Padding(3, 0, 3, 14);
            }

            AddField(flow, "Full name *", _name);
            AddField(flow, "Email *", _email);
            AddField(flow, "Phone (optional)", _phone);

            _error.AutoSize = false;
            _error.Width = 420;
            _error.Height = 48;
            _error.ForeColor = Color.Firebrick;
            _error.Font = Theme.Body(10f);
            flow.Controls.Add(_error);

            _confirm.Text = "CONFIRM BOOKING";
            _confirm.Size = new Size(200, 46);
            Theme.StyleButton(_confirm);
            _confirm.Click += Confirm_Click;

            _back.Text = "BACK";
            _back.Size = new Size(200, 46);
            Theme.StyleButton(_back);
            _back.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            _confirm.Margin = new Padding(0, 0, 12, 0);
            buttons.Controls.Add(_confirm);
            buttons.Controls.Add(_back);
            flow.Controls.Add(buttons);

            AcceptButton = _confirm;
            return flow;
        }

        private static void AddField(FlowLayoutPanel flow, string label, TextBox box)
        {
            var l = Theme.FieldLabel(label);
            l.Width = 420;
            flow.Controls.Add(l);
            flow.Controls.Add(box);
        }

        private Control BuildSummary()
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(28) };

            var roomPhoto = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 190,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Theme.Background,
                Margin = new Padding(0, 0, 0, 16)
            };

            roomPhoto.Image = LoadRoomImage(_room.RoomType);

            var table = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));

            int nights = (_checkOut - _checkIn).Days;
            AddRow(table, "Room", _room.RoomType + " (Room " + _room.RoomNumber + ")");
            AddRow(table, "Check-in", _checkIn.ToString("ddd, MMM d, yyyy"));
            AddRow(table, "Check-out", _checkOut.ToString("ddd, MMM d, yyyy"));
            AddRow(table, "Nights", nights.ToString());
            AddRow(table, "Guests", _guests.ToString());
            AddRow(table, "Price per night", _room.PricePerNight.ToString("C2"));

            AddValueRow(table, "Subtotal", _subtotalValue, false);
            _taxLabel.Text = "Tax";
            AddValueRow(table, _taxLabel, _taxValue, false);
            AddValueRow(table, "Total", _totalValue, true);

            var heading = new Label
            {
                Text = "Booking summary",
                Dock = DockStyle.Top,
                Height = 44,
                Font = Theme.Heading(18f),
                ForeColor = Theme.Primary
            };

            card.Controls.Add(table);
            card.Controls.Add(heading);
            card.Controls.Add(roomPhoto);
            return card;
        }

        private static void AddRow(TableLayoutPanel table, string label, string value)
        {
            var v = new Label { Text = value, AutoSize = true, ForeColor = Theme.Primary, Font = Theme.Body(10.5f) };
            AddValueRow(table, label, v, false);
        }

        private static void AddValueRow(TableLayoutPanel table, string label, Label value, bool bold)
        {
            AddValueRow(table, new Label { Text = label }, value, bold);
        }

        private static void AddValueRow(TableLayoutPanel table, Label left, Label value, bool bold)
        {
            left.AutoSize = true;
            left.ForeColor = Theme.Primary;
            left.Font = new Font(Theme.BodyFont, bold ? 12f : 10.5f, bold ? FontStyle.Bold : FontStyle.Regular);
            left.Margin = new Padding(0, 6, 0, 6);
            value.AutoSize = true;
            value.ForeColor = Theme.Primary;
            value.Font = new Font(Theme.BodyFont, bold ? 12f : 10.5f, bold ? FontStyle.Bold : FontStyle.Regular);
            value.Margin = new Padding(0, 6, 0, 6);
            table.Controls.Add(left);
            table.Controls.Add(value);
        }

        private void LoadQuote()
        {
            try
            {
                BookingQuote quote = _service.GetQuote(_room, _checkIn, _checkOut);
                _subtotalValue.Text = quote.Subtotal.ToString("C2");
                _taxLabel.Text = "Tax (" + (quote.TaxRate * 100m).ToString("0.##") + "%)";
                _taxValue.Text = quote.TaxAmount.ToString("C2");
                _totalValue.Text = quote.Total.ToString("C2");
            }
            catch (Exception ex)
            {
                _error.Text = "Could not load the price: " + ex.Message;
                _confirm.Enabled = false;
            }
        }

        private async void Confirm_Click(object? sender, EventArgs e)
        {
            _error.Text = "";
            _confirm.Enabled = false;
            _confirm.Text = "SAVING...";

            string name = _name.Text, email = _email.Text, phone = _phone.Text;
            Reservation booking;
            try
            {
                booking = await Task.Run(() =>
                    _service.CreateBooking(name, email, phone, _room, _checkIn, _checkOut, _guests));
            }
            catch (BookingException ex)
            {
                _error.Text = ex.Message;
                _confirm.Enabled = true;
                _confirm.Text = "CONFIRM BOOKING";
                return;
            }
            catch (Exception ex)
            {
                _error.Text = "Something went wrong: " + ex.Message;
                _confirm.Enabled = true;
                _confirm.Text = "CONFIRM BOOKING";
                return;
            }

            // the booking is saved now. if the confirmation screen fails we must not
            // turn Confirm back on, or a second click would try to book the room again.
            try
            {
                using (var confirmation = new ConfirmationForm(booking, name.Trim(), _room))
                {
                    confirmation.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Your booking was saved. Reservation number: " +
                    BookingService.FormatReservationNumber(booking.ReservationId) +
                    "\n\n(The confirmation screen could not open: " + ex.Message + ")",
                    "Booking confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private static Image? LoadRoomImage(string? roomType)
        {
            string fileName = roomType?.Trim().ToLowerInvariant() switch
            {
                "standard" => "standard.jpg",
                "deluxe" => "deluxe.jpg",
                "suite" => "suite.jpg",
                _ => "standard.jpg"
            };

            string? path = Theme.AssetPath(Path.Combine("Rooms", fileName));

            if (path == null)
                return null;

            try
            {
                using (var source = Image.FromFile(path))
                {
                    return new Bitmap(source);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
