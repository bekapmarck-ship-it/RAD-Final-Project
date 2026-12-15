using System;
using System.Drawing;
using System.Windows.Forms;
using HotelBooking.Data;
using HotelBooking.Models;

namespace HotelBooking
{
    // pop-up to add a new room (room = null) or edit an existing one
    public class RoomEditForm : BaseForm
    {
        private readonly Room? _room;
        private readonly RoomAdminRepository _repo;

        private readonly TextBox _number = new TextBox();
        private readonly ComboBox _type = new ComboBox();
        private readonly NumericUpDown _capacity = new NumericUpDown();
        private readonly NumericUpDown _price = new NumericUpDown();
        private readonly TextBox _amenities = new TextBox();
        private readonly Label _error = new Label();

        public RoomEditForm(Room? room, RoomAdminRepository repo)
        {
            _room = room;
            _repo = repo;

            MinimumSize = new Size(600, 640);
            ClientSize = new Size(700, 700);
            StartPosition = FormStartPosition.CenterParent;

            var title = new Label
            {
                Text = room == null ? "Add room" : "Edit room",
                Dock = DockStyle.Top,
                Height = 60,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0)
            };

            _number.Width = 360;
            _type.Width = 360;
            _type.DropDownStyle = ComboBoxStyle.DropDown;
            _type.Items.AddRange(new object[] { "Standard", "Deluxe", "Suite" });
            _capacity.Width = 360;
            _capacity.Minimum = 1;
            _capacity.Maximum = 10;
            _capacity.Value = 2;
            _price.Width = 360;
            _price.DecimalPlaces = 2;
            _price.Minimum = 0;
            _price.Maximum = 5000;
            _price.Increment = 5;
            _amenities.Width = 360;

            foreach (Control c in new Control[] { _number, _type, _capacity, _price, _amenities })
            {
                c.Font = Theme.Body(11f);
                c.Margin = new Padding(3, 0, 3, 12);
            }

            AddField(flow, "Room number *", _number);
            AddField(flow, "Room type *", _type);
            AddField(flow, "Capacity (guests) *", _capacity);
            AddField(flow, "Price per night *", _price);
            AddField(flow, "Amenities", _amenities);

            _error.AutoSize = false;
            _error.Width = 360;
            _error.Height = 40;
            _error.ForeColor = Color.Firebrick;
            flow.Controls.Add(_error);

            var save = new Button { Text = "SAVE", Size = new Size(170, 44), Margin = new Padding(3, 3, 12, 3) };
            var cancel = new Button { Text = "CANCEL", Size = new Size(170, 44) };
            Theme.StyleButton(save);
            Theme.StyleButton(cancel);
            save.Click += Save_Click;
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            flow.Controls.Add(buttons);

            ContentPanel.Controls.Add(flow);
            ContentPanel.Controls.Add(title);

            if (room != null)
            {
                _number.Text = room.RoomNumber;
                _type.Text = room.RoomType;
                _capacity.Value = Math.Max(1, Math.Min(10, room.Capacity));
                _price.Value = Math.Max(0, Math.Min(5000, room.PricePerNight));
                _amenities.Text = room.Amenities;
            }
        }

        private static void AddField(FlowLayoutPanel flow, string label, Control box)
        {
            var l = Theme.FieldLabel(label);
            l.Width = 360;
            flow.Controls.Add(l);
            flow.Controls.Add(box);
        }

        private void Save_Click(object? sender, EventArgs e)
        {
            _error.Text = "";

            string number = _number.Text.Trim();
            string type = _type.Text.Trim();

            if (number.Length == 0) { _error.Text = "Please enter a room number."; return; }
            if (type.Length == 0) { _error.Text = "Please enter a room type."; return; }
            if (_price.Value <= 0) { _error.Text = "The price must be more than 0."; return; }

            try
            {
                int excludeId = _room?.RoomId ?? 0;
                if (_repo.RoomNumberExists(number, excludeId))
                {
                    _error.Text = "Another room already uses that number.";
                    return;
                }

                var room = new Room
                {
                    RoomId = excludeId,
                    RoomNumber = number,
                    RoomType = type,
                    Capacity = (int)_capacity.Value,
                    PricePerNight = _price.Value,
                    Amenities = _amenities.Text.Trim()
                };

                if (_room == null) _repo.Add(room);
                else _repo.Update(room);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _error.Text = "Could not save: " + ex.Message;
            }
        }
    }
}
