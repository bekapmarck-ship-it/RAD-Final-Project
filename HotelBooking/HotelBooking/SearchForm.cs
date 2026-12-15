using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBooking
{
    // search screen: dates + guests, Search and Back buttons, one label for errors and "Loading..."
    public class SearchForm : BaseForm
    {
        private readonly DateTimePicker _checkIn = new DateTimePicker();
        private readonly DateTimePicker _checkOut = new DateTimePicker();
        private readonly NumericUpDown _guests = new NumericUpDown();
        private readonly Button _searchButton = new Button();
        private readonly Button _backButton = new Button();
        private readonly Label _messageLabel = new Label();
        private readonly Panel _cardBorder = new Panel();

        public SearchForm()
        {
            Text = "Search rooms - The Hotel Reservations";
            ContentPanel.AutoScroll = true;

            // card with a thin gold border, centered at the top of the page
            _cardBorder.Size = new Size(520, 480);
            _cardBorder.BackColor = Theme.Accent;
            _cardBorder.Padding = new Padding(1);

            var card = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(30) };
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            var title = new Label
            {
                Text = "Find a room",
                Width = 440,
                Height = 52,
                Font = Theme.Heading(24f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var hint = new Label
            {
                Text = "Choose your dates and number of guests.",
                Width = 440,
                Height = 30,
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _checkIn.Value = DateTime.Today;
            _checkOut.Value = DateTime.Today.AddDays(1);
            foreach (var picker in new[] { _checkIn, _checkOut })
            {
                picker.Format = DateTimePickerFormat.Short;
            }
            _guests.Minimum = 0; // 0 is allowed so the "at least 1" message can be tested
            _guests.Maximum = 20;
            _guests.Value = 2;

            flow.Controls.Add(title);
            flow.Controls.Add(hint);
            AddField(flow, "Check-in", _checkIn);
            AddField(flow, "Check-out", _checkOut);
            AddField(flow, "Guests", _guests);

            // one label for both errors (red) and "Loading..." (green)
            _messageLabel.Width = 440;
            _messageLabel.Height = 44;
            _messageLabel.Margin = new Padding(3, 4, 3, 8);
            _messageLabel.TextAlign = ContentAlignment.MiddleLeft;
            flow.Controls.Add(_messageLabel);

            // buttons side by side
            var buttons = new Panel { Width = 440, Height = 48 };
            _searchButton.Text = "SEARCH";
            _searchButton.Size = new Size(215, 46);
            _searchButton.Location = new Point(0, 0);
            Theme.StyleButton(_searchButton);
            _searchButton.Click += async (s, e) => await RunSearchAsync();

            _backButton.Text = "BACK";
            _backButton.Size = new Size(215, 46);
            _backButton.Location = new Point(225, 0);
            Theme.StyleSecondaryButton(_backButton);
            _backButton.Click += (s, e) => Close();

            buttons.Controls.Add(_searchButton);
            buttons.Controls.Add(_backButton);
            flow.Controls.Add(buttons);

            card.Controls.Add(flow);
            _cardBorder.Controls.Add(card);
            ContentPanel.Controls.Add(_cardBorder);

            ContentPanel.Resize += (s, e) => CenterCard();
            CenterCard();
            AcceptButton = _searchButton;
        }

        // label above, input below, same width
        private static void AddField(FlowLayoutPanel flow, string label, Control input)
        {
            var l = Theme.FieldLabel(label);
            l.Width = 440;
            input.Width = 440;
            input.Font = Theme.Body(11f);
            input.Margin = new Padding(3, 0, 3, 12);
            flow.Controls.Add(l);
            flow.Controls.Add(input);
        }

        private void CenterCard()
        {
            _cardBorder.Left = Math.Max(0, (ContentPanel.ClientSize.Width - _cardBorder.Width) / 2);
            _cardBorder.Top = 0;
        }

        private void ShowMessage(string text, bool isError)
        {
            _messageLabel.ForeColor = isError ? Theme.Error : Theme.Primary;
            _messageLabel.Text = text;
        }

        // locks the inputs while the search is running
        private void SetBusy(bool busy)
        {
            _searchButton.Enabled = !busy;
            _checkIn.Enabled = !busy;
            _checkOut.Enabled = !busy;
            _guests.Enabled = !busy;
            UseWaitCursor = busy;
        }

        // async so the window stays responsive while the database works
        private async Task RunSearchAsync()
        {
            DateTime checkIn = _checkIn.Value.Date;
            DateTime checkOut = _checkOut.Value.Date;
            int guests = (int)_guests.Value;

            // Validate before searching the database.
            string? validationError = HotelBooking.Services.BookingService.ValidateSearch(
                checkIn,
                checkOut,
                guests
            );

            if (validationError != null)
            {
                ShowMessage(validationError, true);
                return;
            }

            ShowMessage("Loading...", false);
            SetBusy(true);
            try
            {
                List<RoomListItem> rooms = await ScreenData.SearchRoomsAsync(checkIn, checkOut, guests);
                if (IsDisposed) return; // window was closed while loading

                ShowMessage("", false);
                SetBusy(false);

                Hide();

                using (var results = new AvailableRoomsForm(
                    rooms, checkIn, checkOut, guests))
                {
                    results.ShowDialog(this);

                    if (results.DialogResult == DialogResult.OK)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                }

                Show();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                SetBusy(false);
                ShowMessage(ex.Message, true);
            }
        }
    }
}
