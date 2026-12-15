using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HotelBooking.Data;
using HotelBooking.Models;

namespace HotelBooking
{
    // admin screen with three tabs: Rooms, Reservations, Settings
    public class AdminDashboardForm : BaseForm
    {
        private readonly RoomAdminRepository _roomRepo = new RoomAdminRepository();
        private readonly ReservationAdminRepository _reservationRepo = new ReservationAdminRepository();
        private readonly SettingsAdminRepository _settingsRepo = new SettingsAdminRepository();
        private readonly DashboardStatsRepository _statsRepo =
    new DashboardStatsRepository();

        // rooms tab
        private readonly DataGridView _roomGrid = new DataGridView();

        // reservations tab
        private readonly DataGridView _reservationGrid = new DataGridView();
        private readonly ComboBox _statusFilter = new ComboBox();
        private readonly DateTimePicker _fromFilter = new DateTimePicker();
        private readonly DateTimePicker _toFilter = new DateTimePicker();

        // settings tab
        private readonly TextBox _hotelNameBox = new TextBox();
        private readonly TextBox _taxBox = new TextBox();
        private readonly Label _settingsMessage = new Label();

        // Dashboard statistics
        private readonly Label _totalRoomsValue = new Label();
        private readonly Label _totalReservationsValue = new Label();
        private readonly Label _confirmedValue = new Label();
        private readonly Label _cancelledValue = new Label();
        private readonly Label _revenueValue = new Label();

        public AdminDashboardForm()
        {
            StartPosition = FormStartPosition.CenterParent;

            // title row: "Admin dashboard" on the left, Log out on the right
            var titleRow = new Panel { Dock = DockStyle.Top, Height = 60 };
            var title = new Label
            {
                Text = "Admin dashboard",
                Dock = DockStyle.Fill,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var logout = new Button { Text = "LOG OUT", Dock = DockStyle.Right, Width = 150 };
            Theme.StyleButton(logout);
            logout.Click += (s, e) => Close();
            titleRow.Controls.Add(title);
            titleRow.Controls.Add(logout);

            var tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.Body(11f) };
            tabs.TabPages.Add(BuildOverviewTab());
            tabs.TabPages.Add(BuildRoomsTab());
            tabs.TabPages.Add(BuildReservationsTab());
            tabs.TabPages.Add(BuildSettingsTab());

            // fill first, then the top row
            ContentPanel.Controls.Add(tabs);
            ContentPanel.Controls.Add(titleRow);

            Shown += (s, e) =>
            {
                LoadDashboardStats();
                LoadRooms();
                LoadReservations();
                LoadSettings();
            };
        }

        // ================= shared helpers =================

        private static TabPage NewPage(string title)
        {
            return new TabPage(title) { BackColor = Theme.Background, UseVisualStyleBackColor = false, Padding = new Padding(12) };
        }

        private static Button NewButton(string text, int width = 170)
        {
            var b = new Button { Text = text, Size = new Size(width, 42), Margin = new Padding(0, 0, 10, 0) };
            Theme.StyleButton(b);
            return b;
        }

        private static void StyleGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Theme.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Primary;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextLight;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(Theme.BodyFont, 10f, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Theme.Surface;
            grid.DefaultCellStyle.ForeColor = Theme.Primary;
            grid.DefaultCellStyle.SelectionBackColor = Theme.Accent;
            grid.DefaultCellStyle.SelectionForeColor = Theme.Primary;
            grid.RowTemplate.Height = 30;
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ================= ROOMS =================



        private TabPage BuildOverviewTab()
        {
            var page = new TabPage("Overview")
            {
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(10)
            };

            var description = new Label
            {
                Text = "Hotel Performance Overview",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 45, 60),
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0)
            };

            var cards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                AutoScroll = true,
                WrapContents = true,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            cards.Controls.Add(CreateStatCard("TOTAL ROOMS", _totalRoomsValue));
            cards.Controls.Add(CreateStatCard("TOTAL RESERVATIONS", _totalReservationsValue));
            cards.Controls.Add(CreateStatCard("CONFIRMED RESERVATIONS", _confirmedValue));
            cards.Controls.Add(CreateStatCard("CANCELLED RESERVATIONS", _cancelledValue));
            cards.Controls.Add(CreateStatCard("CONFIRMED BOOKING VALUE", _revenueValue));

            page.Controls.Add(cards);
            page.Controls.Add(description);

            return page;
        }

        private Panel CreateStatCard(string heading, Label valueLabel)
        {
            var card = new Panel
            {
                Width = 310,
                Height = 155,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(18),
                Margin = new Padding(12)
            };

            var headingLabel = new Label
            {
                Text = heading,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(65, 75, 90),
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = ContentAlignment.MiddleLeft
            };

            valueLabel.Text = "Loading...";
            valueLabel.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(31, 95, 168);
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(valueLabel);
            card.Controls.Add(headingLabel);

            return card;
        }


        private void LoadDashboardStats()
        {
            try
            {
                DataTable data = _statsRepo.GetSummary();

                if (data.Rows.Count == 0)
                {
                    return;
                }

                DataRow row = data.Rows[0];

                _totalRoomsValue.Text =
                    Convert.ToString(row["TotalRooms"]);

                _totalReservationsValue.Text =
                    Convert.ToString(row["TotalReservations"]);

                _confirmedValue.Text =
                    Convert.ToString(row["ConfirmedReservations"]);

                _cancelledValue.Text =
                    Convert.ToString(row["CancelledReservations"]);

                _revenueValue.Text =
                    Convert.ToDecimal(row["ConfirmedRevenue"]).ToString("C2");
            }
            catch (Exception ex)
            {
                ShowError("Could not load dashboard statistics: " + ex.Message);
            }
        }


        private TabPage BuildRoomsTab()
        {
            var page = NewPage("Rooms");

            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(0, 6, 0, 0) };
            var add = NewButton("ADD ROOM");
            var edit = NewButton("EDIT");
            var toggle = NewButton("OUT OF SERVICE / BACK", 230);
            var delete = NewButton("DELETE");
            var refresh = NewButton("REFRESH");
            add.Click += (s, e) => AddRoom();
            edit.Click += (s, e) => EditRoom();
            toggle.Click += (s, e) => ToggleRoomStatus();
            delete.Click += (s, e) => DeleteRoom();
            refresh.Click += (s, e) => LoadRooms();
            toolbar.Controls.AddRange(new Control[] { add, edit, toggle, delete, refresh });

            StyleGrid(_roomGrid);
            _roomGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditRoom(); };

            // fill first, then the toolbar
            page.Controls.Add(_roomGrid);
            page.Controls.Add(toolbar);
            return page;
        }

        private Room? SelectedRoom()
        {
            var room = _roomGrid.CurrentRow?.DataBoundItem as Room;
            if (room == null) MessageBox.Show("Please select a room first.");
            return room;
        }

        private void LoadRooms()
        {
            try
            {
                List<Room> rooms = _roomRepo.GetAll();
                _roomGrid.DataSource = rooms;

                HideColumn(_roomGrid, "RoomId");
                HideColumn(_roomGrid, "ImagePath");
                Rename(_roomGrid, "RoomNumber", "Room");
                Rename(_roomGrid, "RoomType", "Type");
                Rename(_roomGrid, "Capacity", "Sleeps");
                Rename(_roomGrid, "PricePerNight", "Price / night");
                if (_roomGrid.Columns["PricePerNight"] != null)
                    _roomGrid.Columns["PricePerNight"]!.DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                ShowError("Could not load rooms: " + ex.Message);
            }
        }

        private static void HideColumn(DataGridView grid, string name)
        {
            if (grid.Columns[name] != null) grid.Columns[name]!.Visible = false;
        }

        private static void Rename(DataGridView grid, string name, string header)
        {
            if (grid.Columns[name] != null) grid.Columns[name]!.HeaderText = header;
        }

        private void AddRoom()
        {
            using var dialog = new RoomEditForm(null, _roomRepo);
            if (dialog.ShowDialog(this) == DialogResult.OK) LoadRooms();
        }

        private void EditRoom()
        {
            Room? room = SelectedRoom();
            if (room == null) return;
            using var dialog = new RoomEditForm(room, _roomRepo);
            if (dialog.ShowDialog(this) == DialogResult.OK) LoadRooms();
        }

        private void ToggleRoomStatus()
        {
            Room? room = SelectedRoom();
            if (room == null) return;
            string newStatus = room.Status == "InService" ? "OutOfService" : "InService";
            try
            {
                _roomRepo.SetStatus(room.RoomId, newStatus);
                LoadRooms();
            }
            catch (Exception ex)
            {
                ShowError("Could not change the status: " + ex.Message);
            }
        }

        private void DeleteRoom()
        {
            Room? room = SelectedRoom();
            if (room == null) return;

            var answer = MessageBox.Show("Delete room " + room.RoomNumber + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _roomRepo.Delete(room.RoomId);
                LoadRooms();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete");
            }
            catch (Exception ex)
            {
                ShowError("Could not delete the room: " + ex.Message);
            }
        }

        // ================= RESERVATIONS =================

        private TabPage BuildReservationsTab()
        {
            var page = NewPage("Reservations");

            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 112, Padding = new Padding(0, 6, 0, 0) };

            _statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            _statusFilter.Items.AddRange(new object[] { "All", "Confirmed", "Cancelled" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.Width = 130;
            _statusFilter.Margin = new Padding(0, 6, 14, 0);

            foreach (var picker in new[] { _fromFilter, _toFilter })
            {
                picker.ShowCheckBox = true;
                picker.Checked = false;
                picker.Format = DateTimePickerFormat.Short;
                picker.Width = 150;
                picker.Margin = new Padding(0, 6, 14, 0);
            }

            var search = NewButton("SEARCH", 130);
            var cancel = NewButton("CANCEL RESERVATION", 230);
            search.Click += (s, e) => LoadReservations();
            cancel.Click += (s, e) => CancelSelectedReservation();

            toolbar.Controls.Add(new Label { Text = "Status", AutoSize = true, Margin = new Padding(0, 12, 6, 0) });
            toolbar.Controls.Add(_statusFilter);
            toolbar.Controls.Add(new Label { Text = "From", AutoSize = true, Margin = new Padding(0, 12, 6, 0) });
            toolbar.Controls.Add(_fromFilter);
            toolbar.Controls.Add(new Label { Text = "To", AutoSize = true, Margin = new Padding(0, 12, 6, 0) });
            toolbar.Controls.Add(_toFilter);
            toolbar.Controls.Add(search);
            toolbar.Controls.Add(cancel);

            StyleGrid(_reservationGrid);

            page.Controls.Add(_reservationGrid);
            page.Controls.Add(toolbar);
            return page;
        }

        private void LoadReservations()
        {
            try
            {
                string status = _statusFilter.SelectedItem?.ToString() ?? "All";
                DateTime? from = _fromFilter.Checked ? _fromFilter.Value.Date : (DateTime?)null;
                DateTime? to = _toFilter.Checked ? _toFilter.Value.Date : (DateTime?)null;

                DataTable table = _reservationRepo.GetAll(status, from, to);
                _reservationGrid.DataSource = table;
                _reservationGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                if (_reservationGrid.Columns["Check-in"] != null)
                    _reservationGrid.Columns["Check-in"]!.DefaultCellStyle.Format = "yyyy-MM-dd";
                if (_reservationGrid.Columns["Check-out"] != null)
                    _reservationGrid.Columns["Check-out"]!.DefaultCellStyle.Format = "yyyy-MM-dd";
                if (_reservationGrid.Columns["Total"] != null)
                    _reservationGrid.Columns["Total"]!.DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                ShowError("Could not load reservations: " + ex.Message);
            }
        }

        private void CancelSelectedReservation()
        {
            var row = _reservationGrid.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Please select a reservation first.");
                return;
            }

            int id = Convert.ToInt32(row.Cells["ID"].Value);
            string status = Convert.ToString(row.Cells["Status"].Value) ?? "";
            if (status == "Cancelled")
            {
                MessageBox.Show("That reservation is already cancelled.");
                return;
            }

            var answer = MessageBox.Show("Cancel reservation " + id + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            try
            {
                _reservationRepo.Cancel(id);
                LoadReservations();
            }
            catch (Exception ex)
            {
                ShowError("Could not cancel the reservation: " + ex.Message);
            }
        }

        // ================= SETTINGS =================

        private TabPage BuildSettingsTab()
        {
            var page = NewPage("Settings");

            var card = new Panel { Dock = DockStyle.Top, Height = 330, BackColor = Theme.Surface, Padding = new Padding(30) };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };

            _hotelNameBox.Width = 420;
            _taxBox.Width = 420;
            foreach (var box in new[] { _hotelNameBox, _taxBox })
            {
                box.Font = Theme.Body(11f);
                box.BorderStyle = BorderStyle.FixedSingle;
                box.Margin = new Padding(3, 0, 3, 14);
            }

            var nameLabel = Theme.FieldLabel("Hotel name");
            nameLabel.Width = 420;
            var taxLabel = Theme.FieldLabel("Local tax rate (%)");
            taxLabel.Width = 420;

            _settingsMessage.AutoSize = false;
            _settingsMessage.Width = 420;
            _settingsMessage.Height = 40;
            _settingsMessage.ForeColor = Theme.Primary;

            var save = NewButton("SAVE SETTINGS", 220);
            save.Click += (s, e) => SaveSettings();

            flow.Controls.Add(nameLabel);
            flow.Controls.Add(_hotelNameBox);
            flow.Controls.Add(taxLabel);
            flow.Controls.Add(_taxBox);
            flow.Controls.Add(_settingsMessage);
            flow.Controls.Add(save);
            card.Controls.Add(flow);

            page.Controls.Add(card);
            return page;
        }

        private void LoadSettings()
        {
            try
            {
                Settings settings = new SettingsRepository().Get();
                _hotelNameBox.Text = settings.HotelName;
                _taxBox.Text = (settings.TaxRate * 100m).ToString("0.##");
            }
            catch (Exception ex)
            {
                _settingsMessage.ForeColor = Color.Firebrick;
                _settingsMessage.Text = "Could not load settings: " + ex.Message;
            }
        }

        private void SaveSettings()
        {
            string name = _hotelNameBox.Text.Trim();
            if (name.Length == 0)
            {
                _settingsMessage.ForeColor = Color.Firebrick;
                _settingsMessage.Text = "Please enter a hotel name.";
                return;
            }

            if (!decimal.TryParse(_taxBox.Text.Trim().Replace("%", ""), out decimal percent)
                || percent < 0 || percent > 100)
            {
                _settingsMessage.ForeColor = Color.Firebrick;
                _settingsMessage.Text = "Tax rate must be a number from 0 to 100.";
                return;
            }

            try
            {
                _settingsRepo.Save(name, percent / 100m);
                HotelName = name;   // updates this window's header right away
                _settingsMessage.ForeColor = Theme.Primary;
                _settingsMessage.Text = "Saved. New bookings use " + percent.ToString("0.##") + "% tax.";
            }
            catch (Exception ex)
            {
                _settingsMessage.ForeColor = Color.Firebrick;
                _settingsMessage.Text = "Could not save: " + ex.Message;
            }
        }
    }
}
