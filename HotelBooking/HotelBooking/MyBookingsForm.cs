
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelBooking.Models;
using HotelBooking.Services;

namespace HotelBooking
{
    // Customer can view all, upcoming and previous bookings.
    public class MyBookingsForm : BaseForm
    {
        private readonly BookingService _service = new BookingService();

        private readonly TextBox _email = new TextBox();
        private readonly Button _find = new Button();
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _message = new Label();
        private readonly Button _cancel = new Button();
        private readonly Button _back = new Button();

        private readonly Button _allButton = new Button();
        private readonly Button _upcomingButton = new Button();
        private readonly Button _previousButton = new Button();

        private List<BookingSummary> _allBookings = new List<BookingSummary>();

        private string _shownEmail = "";
        private string _activeFilter = "All";

        public MyBookingsForm()
        {
            StartPosition = FormStartPosition.CenterParent;

            var title = new Label
            {
                Text = "My bookings",
                Dock = DockStyle.Top,
                Height = 60,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var gridArea = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 15, 0, 0)
            };

            BuildGrid();
            gridArea.Controls.Add(_grid);

            // Build the screen from the bottom and top sections.
            ContentPanel.Controls.Add(gridArea);
            ContentPanel.Controls.Add(BuildBottomBar());
            ContentPanel.Controls.Add(BuildFilterBar());
            ContentPanel.Controls.Add(BuildEmailBar());
            ContentPanel.Controls.Add(title);

            UpdateFilterButtons();
        }

        private Control BuildEmailBar()
        {
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Theme.Surface,
                Padding = new Padding(20, 10, 20, 10),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            var label = Theme.FieldLabel("Email used for the booking");
            label.Width = 220;
            label.Height = 40;
            label.TextAlign = ContentAlignment.MiddleLeft;

            _email.Width = 360;
            _email.Font = Theme.Body(11f);
            _email.BorderStyle = BorderStyle.FixedSingle;
            _email.Margin = new Padding(3, 10, 16, 3);

            _find.Text = "FIND BOOKINGS";
            _find.Size = new Size(180, 40);
            Theme.StyleButton(_find);
            _find.Click += async (s, e) => await FindAsync(_email.Text);

            bar.Controls.Add(label);
            bar.Controls.Add(_email);
            bar.Controls.Add(_find);

            AcceptButton = _find;

            return bar;
        }

        private Control BuildFilterBar()
        {
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 58,
                Padding = new Padding(10, 8, 0, 5),
                BackColor = Theme.Surface,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            _allButton.Text = "ALL";
            _upcomingButton.Text = "UPCOMING";
            _previousButton.Text = "PREVIOUS";

            StyleFilterButton(_allButton);
            StyleFilterButton(_upcomingButton);
            StyleFilterButton(_previousButton);

            _allButton.Click += (s, e) => ApplyFilter("All");
            _upcomingButton.Click += (s, e) => ApplyFilter("Upcoming");
            _previousButton.Click += (s, e) => ApplyFilter("Previous");

            bar.Controls.Add(_allButton);
            bar.Controls.Add(_upcomingButton);
            bar.Controls.Add(_previousButton);

            return bar;
        }

        private void StyleFilterButton(Button button)
        {
            button.Size = new Size(135, 38);
            button.Margin = new Padding(5, 0, 8, 0);
            button.Font = new Font(
                Theme.BodyFont,
                9.5f,
                FontStyle.Bold
            );
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Theme.Accent;
            button.BackColor = Theme.Surface;
            button.ForeColor = Theme.Primary;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void UpdateFilterButtons()
        {
            UpdateFilterButton(_allButton, "All");
            UpdateFilterButton(_upcomingButton, "Upcoming");
            UpdateFilterButton(_previousButton, "Previous");
        }

        private void UpdateFilterButton(Button button, string filter)
        {
            bool selected = _activeFilter == filter;

            button.BackColor = selected ? Theme.Primary : Theme.Surface;
            button.ForeColor = selected ? Theme.TextLight : Theme.Primary;
            button.FlatAppearance.BorderColor = Theme.Accent;
        }

        private void ApplyFilter(string filter)
        {
            _activeFilter = filter;
            UpdateFilterButtons();
            FillGrid(_allBookings);
        }

        private void BuildGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.RowHeadersVisible = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BackgroundColor = Theme.Surface;
            _grid.BorderStyle = BorderStyle.None;
            _grid.Font = Theme.Body(10.5f);
            _grid.RowTemplate.Height = 34;

            // Header in the app colors.
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            _grid.ColumnHeadersDefaultCellStyle.Font =
                new Font(Theme.BodyFont, 10f, FontStyle.Bold);

            _grid.DefaultCellStyle.ForeColor = Theme.Primary;
            _grid.DefaultCellStyle.SelectionBackColor = Theme.Accent;
            _grid.DefaultCellStyle.SelectionForeColor = Theme.Primary;

            _grid.Columns.Add("number", "Reservation #");
            _grid.Columns.Add("room", "Room");
            _grid.Columns.Add("checkIn", "Check-in");
            _grid.Columns.Add("checkOut", "Check-out");
            _grid.Columns.Add("guests", "Guests");
            _grid.Columns.Add("total", "Total");
            _grid.Columns.Add("status", "Status");

            _grid.SelectionChanged += (s, e) => UpdateCancelButton();
        }

        private Control BuildBottomBar()
        {
            var bar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 110,
                Padding = new Padding(0, 12, 0, 0)
            };

            _message.Dock = DockStyle.Top;
            _message.Height = 40;
            _message.ForeColor = Theme.Primary;
            _message.TextAlign = ContentAlignment.MiddleLeft;

            _cancel.Text = "CANCEL BOOKING";
            _cancel.Size = new Size(200, 46);
            _cancel.Enabled = false;
            Theme.StyleButton(_cancel);
            _cancel.Click += Cancel_Click;

            _back.Text = "BACK TO HOME";
            _back.Size = new Size(200, 46);
            Theme.StyleButton(_back);
            _back.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                FlowDirection = FlowDirection.LeftToRight
            };

            _cancel.Margin = new Padding(0, 0, 12, 0);

            buttons.Controls.Add(_cancel);
            buttons.Controls.Add(_back);

            bar.Controls.Add(buttons);
            bar.Controls.Add(_message);

            return bar;
        }

        private async Task FindAsync(string email, string? messageAfter = null)
        {
            ShowMessage("Loading...", false);

            _find.Enabled = false;
            _cancel.Enabled = false;

            try
            {
                List<BookingSummary> bookings =
                    await Task.Run(() => _service.GetBookingsByEmail(email));

                _shownEmail = email.Trim();
                _allBookings = bookings;

                FillGrid(_allBookings);

                if (messageAfter != null)
                {
                    ShowMessage(messageAfter, false);
                }
                else if (bookings.Count == 0)
                {
                    ShowMessage("No bookings found for that email.", false);
                }
                else
                {
                    ShowMessage(
                        bookings.Count +
                        (bookings.Count == 1
                            ? " booking found."
                            : " bookings found.") +
                        " Select an upcoming booking to cancel it.",
                        false
                    );
                }
            }
            catch (BookingException ex)
            {
                ShowMessage(ex.Message, true);
            }
            catch (Exception ex)
            {
                ShowMessage("Could not load bookings: " + ex.Message, true);
            }
            finally
            {
                _find.Enabled = true;
                UpdateCancelButton();
            }
        }

        private void FillGrid(List<BookingSummary> bookings)
        {
            _grid.Rows.Clear();

            DateTime today = DateTime.Today;

            foreach (BookingSummary b in bookings)
            {
                bool isUpcoming =
                    b.CheckOut.Date >= today &&
                    !string.Equals(
                        b.Status,
                        "Cancelled",
                        StringComparison.OrdinalIgnoreCase
                    );

                bool isPrevious = b.CheckOut.Date < today;

                if (_activeFilter == "Upcoming" && !isUpcoming)
                    continue;

                if (_activeFilter == "Previous" && !isPrevious)
                    continue;

                int i = _grid.Rows.Add(
                    BookingService.FormatReservationNumber(b.ReservationId),
                    b.RoomType + " (Room " + b.RoomNumber + ")",
                    b.CheckIn.ToString("MMM d, yyyy"),
                    b.CheckOut.ToString("MMM d, yyyy"),
                    b.Guests,
                    b.TotalPrice.ToString("C2"),
                    b.Status
                );

                _grid.Rows[i].Tag = b;

                if (string.Equals(
                    b.Status,
                    "Cancelled",
                    StringComparison.OrdinalIgnoreCase))
                {
                    _grid.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }

            UpdateCancelButton();

            if (bookings.Count > 0 && _grid.Rows.Count == 0)
            {
                ShowMessage("No " + _activeFilter.ToLower() +
                    " bookings found.", false);
            }
        }

        private BookingSummary? SelectedBooking()
        {
            if (_grid.SelectedRows.Count == 0)
                return null;

            return _grid.SelectedRows[0].Tag as BookingSummary;
        }

        private void UpdateCancelButton()
        {
            BookingSummary? b = SelectedBooking();

            _cancel.Enabled =
                b != null &&
                BookingService.CanCancel(b.Status, b.CheckIn);
        }

        private async void Cancel_Click(object? sender, EventArgs e)
        {
            BookingSummary? b = SelectedBooking();

            if (b == null)
                return;

            string number =
                BookingService.FormatReservationNumber(b.ReservationId);

            var answer = MessageBox.Show(
                this,
                "Cancel booking " + number + "?\n\n" +
                b.RoomType + " (Room " + b.RoomNumber + ")\n" +
                b.CheckIn.ToString("MMM d, yyyy") + " to " +
                b.CheckOut.ToString("MMM d, yyyy") + "\n\n" +
                "This cannot be undone.",
                "Cancel booking",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (answer != DialogResult.Yes)
                return;

            _cancel.Enabled = false;

            try
            {
                int id = b.ReservationId;
                string email = _shownEmail;

                await Task.Run(() => _service.Cancel(id, email));

                await FindAsync(
                    _shownEmail,
                    "Booking " + number + " was cancelled."
                );
            }
            catch (BookingException ex)
            {
                ShowMessage(ex.Message, true);
                UpdateCancelButton();
            }
            catch (Exception ex)
            {
                ShowMessage("Could not cancel: " + ex.Message, true);
                UpdateCancelButton();
            }
        }

        private void ShowMessage(string text, bool isError)
        {
            _message.Text = text;
            _message.ForeColor =
                isError ? Color.Firebrick : Theme.Primary;
        }
    }
}
