using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HotelBooking
{
    // results screen: grid of rooms, Select room and Back buttons
    // shows "No rooms available" when the list is empty
    public class AvailableRoomsForm : BaseForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _emptyLabel = new Label();
        private readonly Button _selectButton = new Button();
        private readonly Button _backButton = new Button();

        // kept so they can be passed to the booking details screen later
        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _guests;

        public AvailableRoomsForm(List<RoomListItem> rooms, DateTime checkIn, DateTime checkOut, int guests)
        {
            _checkIn = checkIn;
            _checkOut = checkOut;
            _guests = guests;
            if (rooms == null) rooms = new List<RoomListItem>();

            Text = "Available rooms - The Hotel Reservations";

            var title = new Label
            {
                Text = "Available rooms",
                Dock = DockStyle.Top,
                Height = 56,
                Font = Theme.Heading(26f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var summary = new Label
            {
                Text = checkIn.ToString("MMM d") + " to " + checkOut.ToString("MMM d, yyyy")
                       + "  |  " + guests + (guests == 1 ? " guest" : " guests"),
                Dock = DockStyle.Top,
                Height = 34,
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            SetUpGrid();
            foreach (var r in rooms)
            {
                int i = _grid.Rows.Add(r.RoomNumber, r.RoomType, r.Capacity, "$" + r.Price.ToString("0.00"), r.Amenities);
                _grid.Rows[i].Tag = r;
            }

            _emptyLabel.Text = "No rooms available";
            _emptyLabel.Dock = DockStyle.Fill;
            _emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            _emptyLabel.Font = Theme.Heading(20f);
            _emptyLabel.ForeColor = Theme.Primary;
            _emptyLabel.BackColor = Theme.Surface;

            bool hasRooms = rooms.Count > 0;
            _grid.Visible = hasRooms;
            _emptyLabel.Visible = !hasRooms;

            // buttons along the bottom
            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 70, Padding = new Padding(0, 20, 0, 0) };
            _selectButton.Text = "SELECT ROOM";
            _selectButton.Dock = DockStyle.Right;
            _selectButton.Width = 220;
            _selectButton.Enabled = hasRooms;
            Theme.StyleButton(_selectButton);
            _selectButton.Click += (s, e) => SelectRoom();

            _backButton.Text = "BACK";
            _backButton.Dock = DockStyle.Left;
            _backButton.Width = 160;
            Theme.StyleSecondaryButton(_backButton);
            _backButton.Click += (s, e) => Close();

            bottom.Controls.Add(_selectButton);
            bottom.Controls.Add(_backButton);

            // order: fill first, then bottom, then the top pieces
            ContentPanel.Controls.Add(_grid);
            ContentPanel.Controls.Add(_emptyLabel);
            ContentPanel.Controls.Add(bottom);
            ContentPanel.Controls.Add(summary);
            ContentPanel.Controls.Add(title);

            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) SelectRoom(); };
        }

        private void SetUpGrid()
        {
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.RowHeadersVisible = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.BorderStyle = BorderStyle.None;
            _grid.BackgroundColor = Theme.Surface;
            _grid.GridColor = Theme.Background;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.RowTemplate.Height = 42;

            // header row: green with cream text
            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 42;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Primary;
            _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextLight;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font(Theme.BodyFont, 9.5f, FontStyle.Bold);

            // body rows: cream, gold when selected
            _grid.DefaultCellStyle.BackColor = Theme.Surface;
            _grid.DefaultCellStyle.ForeColor = Theme.Primary;
            _grid.DefaultCellStyle.SelectionBackColor = Theme.Accent;
            _grid.DefaultCellStyle.SelectionForeColor = Theme.Primary;
            _grid.DefaultCellStyle.Font = Theme.Body(10.5f);

            AddColumn("Room", 12);
            AddColumn("Type", 18);
            AddColumn("Capacity", 12);
            AddColumn("Price / night", 16);
            AddColumn("Amenities", 42);
        }

        private void AddColumn(string header, float weight)
        {
            var col = new DataGridViewTextBoxColumn { HeaderText = header, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable };
            _grid.Columns.Add(col);
        }

        private void SelectRoom()
        {
            var room = _grid.CurrentRow?.Tag as RoomListItem;
            if (room == null)
            {
                MessageBox.Show("Pick a room first.", HotelName);
                return;
            }

            // TODO (after Kevin's BookingDetailsForm is merged): replace the message box with
            //   Hide();
            //   using (var details = new BookingDetailsForm(room.RoomId, _checkIn, _checkOut, _guests))
            //       details.ShowDialog(this);
            //   Show();
            // (match the constructor to whatever Kevin's form takes)
            MessageBox.Show("Room " + room.RoomNumber + " selected for " + _checkIn.ToString("MMM d") + " to "
                + _checkOut.ToString("MMM d") + ", " + _guests + (_guests == 1 ? " guest" : " guests")
                + ".\n\nThe booking details screen comes from Kevin's part.", HotelName);
        }
    }
}
