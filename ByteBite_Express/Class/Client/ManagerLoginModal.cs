using System;
using System.Drawing;
using System.Windows.Forms;

namespace ByteBite_Express
{
    public sealed class ManagerLoginModal : Form
    {
        // Hardcoded manager credentials (edit these as needed)
        private const string ManagerEmail = "a";//"admin@bytebite.com";
        private const string ManagerPassword = "a"; //"admin123";

        private readonly TextBox _emailBox;
        private readonly TextBox _passwordBox;
        private readonly Label _errorLabel;

        private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
        private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
        private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
        private static readonly Color MutedInk = Color.FromArgb(115, 95, 80);
        private static readonly Color ConfirmBrown = Color.FromArgb(128, 74, 48);
        private static readonly Color CrimsonError = Color.FromArgb(190, 58, 58);
        private static readonly Color DividerColor = Color.FromArgb(222, 212, 198);

        public ManagerLoginModal()
        {
            Text = "Manager Login";
            Size = new Size(420, 390);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;
            KeyPreview = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 20, 24, 20),
                RowCount = 7,
                ColumnCount = 1,
                BackColor = CardSurface,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));  // Header
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));  // Subtitle
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));  // Email field
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));  // Password field
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));  // Show password checkbox
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));  // Error label
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // Action buttons
            root.Paint += (_, e) =>
            {
                using var borderPen = new Pen(DividerColor, 2F);
                e.Graphics.DrawRectangle(borderPen, 1, 1, root.Width - 2, root.Height - 2);
            };
            Controls.Add(root);

            // 1. Top Bar: Title + Close (X)
            var headerBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
            };
            headerBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
            headerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            root.Controls.Add(headerBar, 0, 0);

            headerBar.Controls.Add(new Label
            {
                Text = "Manager Access",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 14F, FontStyle.Bold),
                ForeColor = EspressoInk,
            }, 0, 0);

            var closeBtn = new Button
            {
                Text = "✕",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            closeBtn.Click += (_, _) => CancelAndClose();
            headerBar.Controls.Add(closeBtn, 1, 0);

            // 2. Subtitle
            root.Controls.Add(new Label
            {
                Text = "Sign in with manager credentials to continue.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
            }, 0, 1);

            // 3. Email Field
            var emailGroup = CreateInputGroup("Email Address", out _emailBox, isPassword: false);
            root.Controls.Add(emailGroup, 0, 2);

            // 4. Password Field
            var passwordGroup = CreateInputGroup("Password", out _passwordBox, isPassword: true);
            root.Controls.Add(passwordGroup, 0, 3);

            // 5. Show Password Toggle
            var showPassCheck = new CheckBox
            {
                Text = "Show password",
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiCondensed", 9F),
                ForeColor = MutedInk,
                Cursor = Cursors.Hand,
            };
            showPassCheck.CheckedChanged += (_, _) =>
            {
                _passwordBox.UseSystemPasswordChar = !showPassCheck.Checked;
            };
            root.Controls.Add(showPassCheck, 0, 4);

            // 6. Error Message
            _errorLabel = new Label
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                ForeColor = CrimsonError,
            };
            root.Controls.Add(_errorLabel, 0, 5);

            // 7. Footer Buttons: Cancel | Login
            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 6, 0, 0),
            };
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            root.Controls.Add(footer, 0, 6);

            var cancelBtn = new Button
            {
                Text = "Cancel",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 6, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = CardSurface,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            cancelBtn.FlatAppearance.BorderColor = DividerColor;
            cancelBtn.FlatAppearance.BorderSize = 1;
            cancelBtn.Click += (_, _) => CancelAndClose();
            footer.Controls.Add(cancelBtn, 0, 0);

            var loginBtn = new Button
            {
                Text = "LOGIN",
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 4, 0, 4),
                FlatStyle = FlatStyle.Flat,
                BackColor = ConfirmBrown,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            loginBtn.FlatAppearance.BorderSize = 0;
            loginBtn.Click += (_, _) => AttemptLogin();
            footer.Controls.Add(loginBtn, 1, 0);

            AcceptButton = loginBtn;
            CancelButton = cancelBtn;
        }

        private static Panel CreateInputGroup(string labelText, out TextBox textBox, bool isPassword)
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 2),
            };

            var lbl = new Label
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };

            var inputWrapper = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(10, 7, 10, 6),
                BackColor = CreamBg,
            };
            inputWrapper.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, inputWrapper.Width - 1, inputWrapper.Height - 1);
            };

            textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = CreamBg,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 10.5F),
                UseSystemPasswordChar = isPassword,
            };

            inputWrapper.Controls.Add(textBox);
            container.Controls.Add(inputWrapper);
            container.Controls.Add(lbl);

            return container;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _emailBox.Focus();
        }

        private void AttemptLogin()
        {
            string email = _emailBox.Text.Trim();
            string password = _passwordBox.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                _errorLabel.Text = "Please enter both email and password.";
                return;
            }

            bool isEmailValid = string.Equals(email, ManagerEmail, StringComparison.OrdinalIgnoreCase);
            bool isPasswordValid = password == ManagerPassword;

            if (isEmailValid && isPasswordValid)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _errorLabel.Text = "Invalid email or password.";
                _passwordBox.Clear();
                _passwordBox.Focus();
            }
        }

        private void CancelAndClose()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}