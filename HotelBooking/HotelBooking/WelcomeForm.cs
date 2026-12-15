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