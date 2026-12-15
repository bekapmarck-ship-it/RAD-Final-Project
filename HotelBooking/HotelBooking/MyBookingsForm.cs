
using System;
using System.Drawing;
using System.Windows.Forms;
using HotelBooking.Data;

namespace HotelBooking
{
    public class MyBookingsForm : BaseForm
    {
        private readonly MyBookingsRepository _repository =
            new MyBookingsRepository();

        private readonly TextBox _email = new TextBox();
        private readonly DataGridView _bookings = new DataGridView();
        private readonly Button _searchButton = new Button();
        private readonly Button _cancelButton = new Button();
        private readonly Label _message = new Label();

        public MyBookingsForm()
        {
            Text = "My Bookings";
            BuildInterface();
        }

        private void BuildInterface()
        {
            var title = new Label
            {
                Text = "My Bookings",
                Dock = DockStyle.Top,
                Height = 55,
                Font = Theme.Heading(26f),
                ForeColor = Theme.Primary
            };

            var instructions = new Label
            {
                Text = "Enter the email address used when making your reservation.",
                Dock = DockStyle.Top,
                Height = 35,
                ForeColor = Theme.Primary
            };

            _email.Width = 350;
            _email.Font = Theme.Body(11f);

            _searchButton.Text = "FIND BOOKINGS";
            _searchButton.Size = new Size(160, 40);
            Theme.StyleButton(_searchButton);
            _searchButton.Click += SearchButton_Click;

            var searchPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 65,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            searchPanel.Controls.Add(_email);
            searchPanel.Controls.Add(_searchButton);

            _bookings.Dock = DockStyle.Fill;
            _bookings.ReadOnly = true;
            _bookings.AllowUserToAddRows = false;
            _bookings.AllowUserToDeleteRows = false;
            _bookings.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            _bookings.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            _bookings.MultiSelect = false;
            _bookings.RowHeadersVisible = false;
            _bookings.BackgroundColor = Theme.Surface;
            _bookings.BorderStyle = BorderStyle.None;

            _cancelButton.Text = "CANCEL SELECTED BOOKING";
            _cancelButton.Size = new Size(240, 44);
            Theme.StyleButton(_cancelButton);
            _cancelButton.Click += CancelButton_Click;

            _message.Dock = DockStyle.Top;
            _message.Height = 45;
            _message.ForeColor = Theme.Primary;
            _message.TextAlign = ContentAlignment.MiddleLeft;

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65
            };

            bottomPanel.Controls.Add(_cancelButton);

            ContentPanel.Controls.Add(_bookings);
            ContentPanel.Controls.Add(bottomPanel);
            ContentPanel.Controls.Add(_message);
            ContentPanel.Controls.Add(searchPanel);
            ContentPanel.Controls.Add(instructions);
            ContentPanel.Controls.Add(title);
        }

        private void SearchButton_Click(object? sender, EventArgs e)
        {
            SearchBookings();
        }

        private void SearchBookings()
        {
            string email = _email.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please enter your booking email address.",
                    HotelName);

                return;
            }

            try
            {
                _bookings.DataSource =
                    _repository.GetByEmail(email);

                _message.Text = _bookings.Rows.Count == 0
                    ? "No bookings were found for this email."
                    : _bookings.Rows.Count + " booking(s) found.";

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not retrieve bookings: " + ex.Message,
                    HotelName);
            }
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            if (_bookings.CurrentRow == null ||
                _bookings.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Please select a reservation first.",
                    HotelName);

                return;
            }

            int reservationId = Convert.ToInt32(
                _bookings.CurrentRow.Cells["Reservation ID"].Value);

            string status = Convert.ToString(
                _bookings.CurrentRow.Cells["Status"].Value) ?? "";

            if (status != "Confirmed")
            {
                MessageBox.Show(
                    "Only confirmed reservations can be cancelled.",
                    HotelName);

                return;
            }

            var answer = MessageBox.Show(
                "Are you sure you want to cancel this reservation?",
                HotelName,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                bool cancelled =
                    _repository.CancelCustomerReservation(
                        reservationId,
                        _email.Text.Trim());

                if (cancelled)
                {
                    MessageBox.Show(
                        "Your reservation has been cancelled.",
                        HotelName);

                    SearchBookings();
                }
                else
                {
                    MessageBox.Show(
                        "This reservation cannot be cancelled. " +
                        "It may already have been cancelled or its check-in date has arrived.",
                        HotelName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cancellation failed: " + ex.Message,
                    HotelName);
            }
        }
    }
}
