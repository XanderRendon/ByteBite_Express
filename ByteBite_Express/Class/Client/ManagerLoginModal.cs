using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ByteBite_Express.Class;

namespace ByteBite_Express
{
    public sealed class ManagerLoginModal : Form
    {
        private readonly Panel _storeNameGroup;
        private readonly Panel _confirmPasswordGroup;
        private readonly TextBox _storeNameBox;
        private readonly TextBox _emailBox;
        private readonly TextBox _passwordBox;
        private readonly TextBox _confirmPasswordBox;
        private readonly CheckBox _showPassCheck;
        private readonly Label _errorLabel;
        private readonly Button _signInTabBtn;
        private readonly Button _createAccountTabBtn;
        private readonly Button _submitBtn;
        private readonly Label _subtitleLabel;

        private bool _isCreateAccountMode;

        private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
        private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
        private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
        private static readonly Color MutedInk = Color.FromArgb(115, 95, 80);
        private static readonly Color ConfirmBrown = Color.FromArgb(128, 74, 48);
        private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
        private static readonly Color CrimsonError = Color.FromArgb(190, 58, 58);
        private static readonly Color DividerColor = Color.FromArgb(222, 212, 198);

        public ManagerLoginModal()
        {
            Text = "Manager Access";
            Size = new Size(440, 585);
            MinimumSize = new Size(440, 585);
            MaximumSize = new Size(440, 585);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;
            KeyPreview = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 18, 24, 18),
                RowCount = 8,
                ColumnCount = 1,
                BackColor = CardSurface,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));  // 0: Header
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));  // 1: Mode tabs
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));  // 2: Subtitle
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));  // 3: Store / Kiosk Name
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));  // 4: Email
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));  // 5: Password
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));  // 6: Confirm Password
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F)); // 7: Fixed-height bottom area
            root.Paint += (_, e) =>
            {
                using var borderPen = new Pen(DividerColor, 2F);
                e.Graphics.DrawRectangle(borderPen, 1, 1, root.Width - 2, root.Height - 2);
            };
            Controls.Add(root);

            // 0. Header Bar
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

            // 1. Mode Tabs: Sign In | Create Account
            var tabBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 2, 0, 4),
            };
            tabBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            root.Controls.Add(tabBar, 0, 1);

            _signInTabBtn = CreateTabButton("Sign In");
            _signInTabBtn.Click += (_, _) => SetMode(createAccount: false);
            tabBar.Controls.Add(_signInTabBtn, 0, 0);

            _createAccountTabBtn = CreateTabButton("Create Account");
            _createAccountTabBtn.Click += (_, _) => SetMode(createAccount: true);
            tabBar.Controls.Add(_createAccountTabBtn, 1, 0);

            // 2. Subtitle
            _subtitleLabel = new Label
            {
                Text = "Sign in with your manager account to open the workspace.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
            };
            root.Controls.Add(_subtitleLabel, 0, 2);

            // 3. Store / Kiosk Name (Create Account only)
            _storeNameGroup = CreateInputGroup("Store / Kiosk Name", out _storeNameBox, isPassword: false);
            root.Controls.Add(_storeNameGroup, 0, 3);

            // 4. Email Address
            var emailGroup = CreateInputGroup("Email Address", out _emailBox, isPassword: false);
            root.Controls.Add(emailGroup, 0, 4);

            // 5. Password
            var passwordGroup = CreateInputGroup("Password", out _passwordBox, isPassword: true);
            root.Controls.Add(passwordGroup, 0, 5);

            // 6. Confirm Password (Create Account only)
            _confirmPasswordGroup = CreateInputGroup("Confirm Password", out _confirmPasswordBox, isPassword: true);
            root.Controls.Add(_confirmPasswordGroup, 0, 6);

            // 7. Fixed Bottom Area: Show password + Error + Fixed-Height Buttons
            var bottomPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Margin = new Padding(0, 4, 0, 0),
            };
            bottomPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            bottomPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            bottomPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            root.Controls.Add(bottomPanel, 0, 7);

            _showPassCheck = new CheckBox
            {
                Text = "Show password",
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiCondensed", 9F),
                ForeColor = MutedInk,
                Cursor = Cursors.Hand,
                Margin = Padding.Empty,
            };
            _showPassCheck.CheckedChanged += (_, _) => SyncPasswordMask();
            bottomPanel.Controls.Add(_showPassCheck, 0, 0);

            _errorLabel = new Label
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                ForeColor = CrimsonError,
                Margin = Padding.Empty,
            };
            bottomPanel.Controls.Add(_errorLabel, 0, 1);

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 4, 0, 0),
            };
            footer.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            bottomPanel.Controls.Add(footer, 0, 2);

            var cancelBtn = new Button
            {
                Text = "Cancel",
                Width = 148,
                Height = 36,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(0, 0, 6, 0),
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

            _submitBtn = new Button
            {
                Text = "SIGN IN",
                Width = 205,
                Height = 36,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Margin = new Padding(6, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = ConfirmBrown,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            _submitBtn.FlatAppearance.BorderSize = 0;
            _submitBtn.Click += (_, _) => SubmitForm();
            footer.Controls.Add(_submitBtn, 1, 0);

            AcceptButton = _submitBtn;
            CancelButton = cancelBtn;

            SetMode(createAccount: false);
        }

        private static Button CreateTabButton(string text)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(1),
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = DividerColor;
            return btn;
        }

        private void SetMode(bool createAccount)
        {
            _isCreateAccountMode = createAccount;
            _errorLabel.Text = string.Empty;

            _storeNameGroup.Visible = createAccount;
            _confirmPasswordGroup.Visible = createAccount;

            if (createAccount)
            {
                _createAccountTabBtn.BackColor = TerracottaAccent;
                _createAccountTabBtn.ForeColor = EspressoInk;
                _signInTabBtn.BackColor = CreamBg;
                _signInTabBtn.ForeColor = MutedInk;
                _subtitleLabel.Text = "Create a new store manager account to isolate your store data.";
                _submitBtn.Text = "CREATE ACCOUNT";
            }
            else
            {
                _signInTabBtn.BackColor = TerracottaAccent;
                _signInTabBtn.ForeColor = EspressoInk;
                _createAccountTabBtn.BackColor = CreamBg;
                _createAccountTabBtn.ForeColor = MutedInk;
                _subtitleLabel.Text = "Sign in with your manager account to open the workspace.";
                _submitBtn.Text = "SIGN IN";
            }

            SyncPasswordMask();
        }

        private void SyncPasswordMask()
        {
            bool hide = !_showPassCheck.Checked;
            _passwordBox.UseSystemPasswordChar = hide;
            _confirmPasswordBox.UseSystemPasswordChar = hide;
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
                Height = 18,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };

            var inputWrapper = new Panel
            {
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(10, 6, 10, 5),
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
            if (_isCreateAccountMode)
                _storeNameBox.Focus();
            else
                _emailBox.Focus();
        }

        private void SubmitForm()
        {
            _errorLabel.Text = string.Empty;

            string email = _emailBox.Text.Trim();
            string password = _passwordBox.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Please enter both email and password.", _passwordBox);
                return;
            }

            try
            {
                if (_isCreateAccountMode)
                {
                    string storeName = _storeNameBox.Text.Trim();
                    string confirmPassword = _confirmPasswordBox.Text;

                    if (string.IsNullOrWhiteSpace(storeName))
                    {
                        ShowError("Please enter a store or kiosk name.", _storeNameBox);
                        return;
                    }

                    if (password != confirmPassword)
                    {
                        ShowError("Passwords do not match.", _confirmPasswordBox);
                        return;
                    }

                    var result = DatabaseHelper.RegisterManagerAccount(storeName, email, password);
                    if (!result.Success || !result.UserId.HasValue || result.UserId.Value <= 0)
                    {
                        ShowError(
                            string.IsNullOrWhiteSpace(result.ErrorMessage) ? "Could not create account." : result.ErrorMessage,
                            _emailBox);
                        return;
                    }

                    CompleteLoginAndOpenForm1(result.UserId.Value);
                }
                else
                {
                    Debug.WriteLine(email);
                    Debug.WriteLine(password);
                    int? userId = DatabaseHelper.AuthenticateManager(email, password);
                    if (!userId.HasValue || userId.Value <= 0)
                    {
                        ShowError("Invalid email or password.", _passwordBox);
                        return;
                    }

                    CompleteLoginAndOpenForm1(userId.Value);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Database error: {ex.Message}", _passwordBox);
            }
        }

        private void CompleteLoginAndOpenForm1(int userId)
        {
            AppState.ActiveUserId = userId;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ShowError(string message, Control focusTarget)
        {
            _errorLabel.Text = message;
            if (focusTarget is TextBox tb)
                tb.Clear();
            focusTarget.Focus();
        }

        private void CancelAndClose()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}