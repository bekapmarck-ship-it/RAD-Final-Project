
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HotelBooking
{
    // Results screen: room photos, room details, Select room and Back buttons.
    public class AvailableRoomsForm : BaseForm
    {
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _emptyLabel = new Label();
        private readonly Button _selectButton = new Button();
        private readonly Button _backButton = new Button();

        private readonly DateTime _checkIn;
        private readonly DateTime _checkOut;
        private readonly int _guests;

        public AvailableRoomsForm(List<RoomListItem> rooms, DateTime checkIn, DateTime checkOut, int guests)
        {
            _checkIn = checkIn;
            _checkOut = checkOut;
            _guests = guests;

            rooms ??= new List<RoomListItem>();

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

            foreach (var roomItem in rooms)
            {
                int rowIndex = _grid.Rows.Add(
                    LoadRoomImage(roomItem.RoomType) ?? new Bitmap(1, 1),
                    roomItem.RoomNumber,
                    roomItem.RoomType,
                    roomItem.Capacity,
                    "$" + roomItem.Price.ToString("0.00"),
                    roomItem.Amenities);

                _grid.Rows[rowIndex].Tag = roomItem;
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

            var bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                Padding = new Padding(0, 20, 0, 0)
            };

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

            ContentPanel.Controls.Add(_grid);
            ContentPanel.Controls.Add(_emptyLabel);
            ContentPanel.Controls.Add(bottom);
            ContentPanel.Controls.Add(summary);
            ContentPanel.Controls.Add(title);

            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    SelectRoom();
            };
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
            _grid.RowTemplate.Height = 85;

            _grid.EnableHeadersVisualStyles = false;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = 42;
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Primary;
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextLight;
            _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Primary;
            _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.TextLight;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font(Theme.BodyFont, 9.5f, FontStyle.Bold);

            _grid.DefaultCellStyle.BackColor = Theme.Surface;
            _grid.DefaultCellStyle.ForeColor = Theme.Primary;
            _grid.DefaultCellStyle.SelectionBackColor = Theme.Accent;
            _grid.DefaultCellStyle.SelectionForeColor = Theme.Primary;
            _grid.DefaultCellStyle.Font = Theme.Body(10.5f);
            _grid.DefaultCellStyle.Padding = new Padding(4);

            var imageColumn = new DataGridViewImageColumn
            {
                HeaderText = "Photo",
                Name = "Photo",
                FillWeight = 18,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            _grid.Columns.Add(imageColumn);

            AddColumn("Room", 12);
            AddColumn("Type", 15);
            AddColumn("Capacity", 11);
            AddColumn("Price / night", 16);
            AddColumn("Amenities", 28);
        }

        private void AddColumn(string header, float weight)
        {
            var column = new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            _grid.Columns.Add(column);
        }

        private static Image? LoadRoomImage(string? roomType)
        {
            string fileName = GetRoomImageFileName(roomType);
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

        private static string GetRoomImageFileName(string? roomType)
        {
            return roomType?.Trim().ToLowerInvariant() switch
            {
                "standard" => "standard.jpg",
                "deluxe" => "deluxe.jpg",
                "suite" => "suite.jpg",
                _ => "standard.jpg"
            };
        }

        private void SelectRoom()
        {
            var roomItem = _grid.CurrentRow?.Tag as RoomListItem;

            if (roomItem?.Room == null)
            {
                MessageBox.Show("Pick a room first.", HotelName);
                return;
            }

            Hide();

            using (var details = new BookingDetailsForm(
                roomItem.Room,
                _checkIn,
                _checkOut,
                _guests))
            {
                details.ShowDialog(this);

                if (details.DialogResult == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
            }

            Show();
        }
    }
}
