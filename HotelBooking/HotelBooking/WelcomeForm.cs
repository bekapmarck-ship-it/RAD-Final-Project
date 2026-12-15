using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelBooking.Data;
using HotelBooking.Models;
using HotelBooking.Services;

namespace HotelBooking
{
    // search-first screen: find a room bar on top, filters on the left, real room list on the right
    public class WelcomeForm : BaseForm
    {
        private readonly BookingService _service = new BookingService();

        private readonly DateTimePicker _checkIn = new DateTimePicker();
        private readonly DateTimePicker _checkOut = new DateTimePicker();
        private readonly NumericUpDown _guests = new NumericUpDown();
        private readonly Button _searchButton = new Button();
        private readonly Label _resultsLabel = new Label();
        private readonly FlowLayoutPanel _roomList = new FlowLayoutPanel();

        private readonly TextBox _maxPrice = new TextBox();
        private readonly ComboBox _roomType = new ComboBox();

        // what the last search used and found (the filters work on this list)
        private List<Room> _results = new List<Room>();
        private DateTime _searchIn;
        private DateTime _searchOut;
        private int _searchGuests;
        private bool _hasSearched;

        public WelcomeForm()
        {
            var title = new Label
            {
                Text = "Find a room",
                Dock = DockStyle.Top,
                Height = 60,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // body = filters (left) + results (fill)
            var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 24, 0, 0) };

            _resultsLabel.Dock = DockStyle.Top;
            _resultsLabel.Height = 36;
            _resultsLabel.Text = "Pick your dates and click CHECK AVAILABILITY.";
            _resultsLabel.ForeColor = Theme.Primary;
            _resultsLabel.TextAlign = ContentAlignment.MiddleLeft;

            _roomList.Dock = DockStyle.Fill;
            _roomList.FlowDirection = FlowDirection.TopDown;
            _roomList.WrapContents = false;
            _roomList.AutoScroll = true;
            _roomList.Resize += (s, e) => ResizeRows();

            var results = new Panel { Dock = DockStyle.Fill, Padding = new Padding(32, 0, 0, 0) };
            results.Controls.Add(_roomList);
            results.Controls.Add(_resultsLabel);

            body.Controls.Add(results);
            body.Controls.Add(BuildFilters());

            // order: fill first, then the top pieces
            ContentPanel.Controls.Add(body);
            ContentPanel.Controls.Add(BuildSearchBar());
            ContentPanel.Controls.Add(BuildTitleRow(title));
        }

        // title on the left, small "Admin login" link on the right

        private Panel BuildTitleRow(Label title)
        {
            title.Dock = DockStyle.Fill;

            var linksPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 260,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            var bookingsLink = new LinkLabel
            {
                Text = "My Bookings",
                Width = 120,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = Theme.Primary,
                ActiveLinkColor = Theme.Accent,
                Font = Theme.Body(10f)
            };

            bookingsLink.Click += BookingsLink_Click;

            var adminLink = new LinkLabel
            {
                Text = "Admin login",
                Width = 120,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = Theme.Primary,
                ActiveLinkColor = Theme.Accent,
                Font = Theme.Body(10f)
            };

            adminLink.Click += AdminLink_Click;

            linksPanel.Controls.Add(bookingsLink);
            linksPanel.Controls.Add(adminLink);

            var row = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60
            };

            row.Controls.Add(title);
            row.Controls.Add(linksPanel);

            return row;
        }


        private async void BookingsLink_Click(object? sender, EventArgs e)
        {
            using (var bookings = new MyBookingsForm())
            {
                bookings.ShowDialog(this);
            }
            // a cancelled booking frees its room, so refresh the results
            if (_hasSearched) await RunSearchAsync();
        }


        private void AdminLink_Click(object? sender, EventArgs e)
        {
            using (var login = new AdminLoginForm())
            {
                if (login.ShowDialog(this) != DialogResult.OK) return;
            }

            using (var dashboard = new AdminDashboardForm())
            {
                dashboard.ShowDialog(this);
            }

            // the admin may have changed the hotel name
            try { HotelName = new SettingsRepository().Get().HotelName; } catch { }
        }

        // search bar: check-in, check-out, guests, button
        private Panel BuildSearchBar()
        {
            var bar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Surface,
                Padding = new Padding(20, 12, 20, 16)
            };
            // thin gold border (panel inside a gold panel)
            var border = new Panel { Dock = DockStyle.Top, Height = 104, BackColor = Theme.Accent, Padding = new Padding(1) };

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2 };
            for (int i = 0; i < 4; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _checkIn.Format = DateTimePickerFormat.Short;
            _checkIn.MinDate = DateTime.Today;
            _checkOut.Format = DateTimePickerFormat.Short;
            _checkOut.MinDate = DateTime.Today.AddDays(1);
            _checkOut.Value = DateTime.Today.AddDays(1);
            _guests.Minimum = 1;
            _guests.Maximum = 10;
            _guests.Value = 2;

            // keep check-out after check-in
            _checkIn.ValueChanged += (s, e) =>
            {
                if (_checkOut.Value.Date <= _checkIn.Value.Date)
                    _checkOut.Value = _checkIn.Value.Date.AddDays(1);
            };

            foreach (Control c in new Control[] { _checkIn, _checkOut, _guests })
            {
                c.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                c.Margin = new Padding(0, 0, 16, 0);
                c.Font = Theme.Body(11f);
            }

            _searchButton.Text = "CHECK AVAILABILITY";
            _searchButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _searchButton.Height = 40;
            Theme.StyleButton(_searchButton);
            _searchButton.Click += SearchButton_Click;

            table.Controls.Add(Theme.FieldLabel("Check-in"), 0, 0);
            table.Controls.Add(Theme.FieldLabel("Check-out"), 1, 0);
            table.Controls.Add(Theme.FieldLabel("Guests"), 2, 0);
            table.Controls.Add(_checkIn, 0, 1);
            table.Controls.Add(_checkOut, 1, 1);
            table.Controls.Add(_guests, 2, 1);
            table.Controls.Add(_searchButton, 3, 1);

            bar.Controls.Add(table);
            border.Controls.Add(bar);
            AcceptButton = _searchButton;
            return border;
        }

        // filters panel on the left: work on the rooms from the last search
        private Panel BuildFilters()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = Theme.Surface,
                Padding = new Padding(20)
            };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };

            var heading = Theme.FieldLabel("Filters");
            heading.Width = 196;

            _maxPrice.Width = 196;
            _maxPrice.PlaceholderText = "e.g. 150";
            _maxPrice.BorderStyle = BorderStyle.FixedSingle;
            _maxPrice.TextChanged += (s, e) => RenderRooms();

            _roomType.Width = 196;
            _roomType.DropDownStyle = ComboBoxStyle.DropDownList;
            _roomType.Items.Add("Any");
            _roomType.Items.Add("Standard");
            _roomType.Items.Add("Deluxe");
            _roomType.Items.Add("Suite");
            _roomType.SelectedIndex = 0;
            _roomType.SelectedIndexChanged += (s, e) => RenderRooms();

            flow.Controls.Add(heading);

            foreach (var item in new (string, Control)[] { ("Max price per night", _maxPrice), ("Room type", _roomType) })
            {
                var l = Theme.FieldLabel(item.Item1);
                l.Width = 196;
                flow.Controls.Add(l);
                item.Item2.Margin = new Padding(3, 0, 3, 10);
                flow.Controls.Add(item.Item2);
            }

            panel.Controls.Add(flow);
            return panel;
        }

        // ---------------- searching ----------------

        private async void SearchButton_Click(object? sender, EventArgs e)
        {
            await RunSearchAsync();
        }

        private async Task RunSearchAsync()
        {
            DateTime checkIn = _checkIn.Value.Date;
            DateTime checkOut = _checkOut.Value.Date;
            int guests = (int)_guests.Value;

            string? problem = BookingService.ValidateSearch(checkIn, checkOut, guests);
            if (problem != null)
            {
                MessageBox.Show(problem, HotelName);
                return;
            }

            _searchButton.Enabled = false;
            _resultsLabel.Text = "Loading...";

            try
            {
                // run the database query off the screen thread so the window does not freeze
                List<Room> rooms = await Task.Run(() => _service.SearchRooms(checkIn, checkOut, guests));

                _results = rooms;
                _searchIn = checkIn;
                _searchOut = checkOut;
                _searchGuests = guests;
                _hasSearched = true;

                UpdateRoomTypeFilter();
                RenderRooms();
            }
            catch (BookingException ex)
            {
                _resultsLabel.Text = ex.Message;
            }
            catch (Exception ex)
            {
                _resultsLabel.Text = "Could not load rooms: " + ex.Message;
            }
            finally
            {
                _searchButton.Enabled = true;
            }
        }

        // room type list = types found in the last search
        private void UpdateRoomTypeFilter()
        {
            // keep the fixed types, and add any new type found in the results
            foreach (string type in _results.Select(r => r.RoomType).Distinct().OrderBy(t => t))
            {
                if (!_roomType.Items.Contains(type))
                    _roomType.Items.Add(type);
            }
        }

        // shows the rooms from the last search, after the filters
        private void RenderRooms()
        {
            if (!_hasSearched) return;

            IEnumerable<Room> rooms = _results;

            string priceText = _maxPrice.Text.Replace("$", "").Trim();
            if (decimal.TryParse(priceText, out decimal max) && max > 0)
                rooms = rooms.Where(r => r.PricePerNight <= max);

            string type = _roomType.SelectedItem?.ToString() ?? "Any";
            if (type != "Any")
                rooms = rooms.Where(r => r.RoomType == type);

            List<Room> shown = rooms.ToList();

            _roomList.SuspendLayout();
            _roomList.Controls.Clear();
            foreach (Room room in shown)
                _roomList.Controls.Add(BuildRoomRow(room));
            ResizeRows();
            _roomList.ResumeLayout();

            int nights = (_searchOut - _searchIn).Days;
            if (shown.Count == 0)
            {
                _resultsLabel.Text = _results.Count > 0
                    ? "No rooms match your filters. Try a higher price or a different room type."
                    : "No rooms available for those dates.";
            }
            else
            {
                _resultsLabel.Text = shown.Count + (shown.Count == 1 ? " room" : " rooms") + " available for "
                    + nights + (nights == 1 ? " night" : " nights")
                    + " (" + _searchIn.ToString("MMM d") + " to " + _searchOut.ToString("MMM d") + ")";
            }
        }

        // one room row: photo placeholder, details, price + reserve button
        private Panel BuildRoomRow(Room room)
        {
            var row = new Panel { Height = 130, BackColor = Theme.Surface, Margin = new Padding(0, 0, 0, 16) };

            var photo = new Label
            {
                Dock = DockStyle.Left,
                Width = 200,
                Text = "ROOM " + room.RoomNumber,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = Theme.Body(12f),
                ForeColor = Theme.Primary,
                BackColor = Theme.Background,
                BorderStyle = BorderStyle.FixedSingle
            };

            var actions = new Panel { Dock = DockStyle.Right, Width = 210, Padding = new Padding(0, 18, 20, 18) };
            var priceLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Text = room.PricePerNight.ToString("C2") + " / night",
                TextAlign = ContentAlignment.MiddleRight,
                Font = Theme.Body(11f),
                ForeColor = Theme.Primary
            };
            var reserve = new Button { Text = "RESERVE", Dock = DockStyle.Bottom, Height = 44 };
            Theme.StyleButton(reserve);
            reserve.Click += async (s, e) => await ReserveAsync(room);
            actions.Controls.Add(reserve);
            actions.Controls.Add(priceLabel);

            var details = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 22, 0, 0) };
            var name = new Label { Dock = DockStyle.Top, Height = 40, Text = room.RoomType, Font = Theme.Heading(20f), ForeColor = Theme.Primary };
            var desc = new Label
            {
                Dock = DockStyle.Top,
                Height = 56,
                Text = "Room " + room.RoomNumber + "  |  Sleeps " + room.Capacity + "\n" + room.Amenities,
                ForeColor = Theme.Primary
            };
            details.Controls.Add(desc);
            details.Controls.Add(name);

            // fill first, then right, then left
            row.Controls.Add(details);
            row.Controls.Add(actions);
            row.Controls.Add(photo);
            return row;
        }

        private async Task ReserveAsync(Room room)
        {
            using (var details = new BookingDetailsForm(room, _searchIn, _searchOut, _searchGuests))
            {
                if (details.ShowDialog(this) == DialogResult.OK)
                    await RunSearchAsync();   // the booked room disappears from the list
            }
        }

        // keep rows as wide as the list (minus the scrollbar)
        private void ResizeRows()
        {
            int w = _roomList.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
            if (w < 300) return;
            foreach (Control c in _roomList.Controls) c.Width = w;
        }
    }
}
