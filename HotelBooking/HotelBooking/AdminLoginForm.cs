using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelBooking.Data;

namespace HotelBooking
{
    // admin login. closes with DialogResult.OK when the password is right.
    public class AdminLoginForm : BaseForm
    {
        private readonly TextBox _username = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly Label _error = new Label();
        private readonly Button _login = new Button();
        private readonly Button _cancel = new Button();
        private readonly Panel _card = new Panel();

        public AdminLoginForm()
        {
            StartPosition = FormStartPosition.CenterParent;

            var title = new Label
            {
                Text = "Admin login",
                Dock = DockStyle.Top,
                Height = 60,
                Font = Theme.Heading(28f),
                ForeColor = Theme.Primary,
                TextAlign = ContentAlignment.MiddleLeft
            };

            _card.Size = new Size(440, 330);
            _card.BackColor = Theme.Surface;
            _card.Padding = new Padding(30);

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            foreach (var box in new[] { _username, _password })
            {
                box.Width = 360;
                box.Font = Theme.Body(11f);
                box.BorderStyle = BorderStyle.FixedSingle;
                box.Margin = new Padding(3, 0, 3, 12);
            }
            _password.UseSystemPasswordChar = true;

            var userLabel = Theme.FieldLabel("Username");
            userLabel.Width = 360;
            var passLabel = Theme.FieldLabel("Password");
            passLabel.Width = 360;

            _error.AutoSize = false;
            _error.Width = 360;
            _error.Height = 40;
            _error.ForeColor = Color.Firebrick;

            _login.Text = "LOG IN";
            _login.Size = new Size(170, 44);
            _login.Margin = new Padding(3, 3, 12, 3);
            Theme.StyleButton(_login);
            _login.Click += Login_Click;

            _cancel.Text = "CANCEL";
            _cancel.Size = new Size(170, 44);
            Theme.StyleButton(_cancel);
            _cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            buttons.Controls.Add(_login);
            buttons.Controls.Add(_cancel);

            flow.Controls.Add(userLabel);
            flow.Controls.Add(_username);
            flow.Controls.Add(passLabel);
            flow.Controls.Add(_password);
            flow.Controls.Add(_error);
            flow.Controls.Add(buttons);
            _card.Controls.Add(flow);

            ContentPanel.Controls.Add(_card);
            ContentPanel.Controls.Add(title);
            ContentPanel.Resize += (s, e) => CenterCard();
            Shown += (s, e) => { CenterCard(); _username.Focus(); };

            AcceptButton = _login;
        }

        private void CenterCard()
        {
            _card.Left = Math.Max(0, (ContentPanel.ClientSize.Width - _card.Width) / 2);
            _card.Top = 90;
        }

        private async void Login_Click(object? sender, EventArgs e)
        {
            _error.Text = "";
            string user = _username.Text.Trim();
            string pass = _password.Text;

            if (user.Length == 0 || pass.Length == 0)
            {
                _error.Text = "Please enter your username and password.";
                return;
            }

            _login.Enabled = false;
            try
            {
                bool ok = await Task.Run(() => new AdminRepository().ValidateLogin(user, pass));
                if (ok)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    _error.Text = "Wrong username or password.";
                    _password.Clear();
                    _password.Focus();
                }
            }
            catch (Exception ex)
            {
                _error.Text = "Could not check the login: " + ex.Message;
            }
            finally
            {
                _login.Enabled = true;
            }
        }
    }
}
