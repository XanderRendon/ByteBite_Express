namespace ByteBite_Express
{
    internal static class Program
    {
        private static ApplicationContext? _appContext;
        private static Form1? _clientForm;
        private static Form2? _managerForm;
        private static bool _isSwitchingWindows;
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            using var loginModal = new ManagerLoginModal();
            if (loginModal.ShowDialog() != DialogResult.OK) { return; }
            _clientForm = BuildClientForm();
            _appContext = new ApplicationContext(_clientForm);
            Application.Run(_appContext);
            //clientForm = CreateClientForm();
            //appContext = new ApplicationContext(clientForm);
            //Application.Run(appContext);
            //Application.Run(new Form1());
        }
        public static void ShowClientWindow()
        {
            if (_appContext == null || _isSwitchingWindows)
                return;

            _isSwitchingWindows = true;
            try
            {
                if (_clientForm == null || _clientForm.IsDisposed)
                {
                    _clientForm = BuildClientForm();
                }

                _appContext.MainForm = _clientForm;
                _clientForm.WindowState = FormWindowState.Maximized;
                _clientForm.Show();
                _clientForm.BringToFront();

                CloseAndDisposeForm(ref _managerForm);
            }
            finally
            {
                _isSwitchingWindows = false;
            }
        }

        // Call this from any UI/script whenever you want to open Form2 (Manager)
        public static void ShowManagerWindow()
        {
            if (_appContext == null || _isSwitchingWindows)
                return;

            _isSwitchingWindows = true;
            try
            {
                if (_managerForm == null || _managerForm.IsDisposed)
                {
                    _managerForm = BuildManagerForm();
                }

                _appContext.MainForm = _managerForm;
                _managerForm.WindowState = FormWindowState.Maximized;
                _managerForm.Show();
                _managerForm.BringToFront();

                CloseAndDisposeForm(ref _clientForm);
            }
            finally
            {
                _isSwitchingWindows = false;
            }
        }

        private static Form1 BuildClientForm()
        {
            var form = new Form1
            {
                WindowState = FormWindowState.Maximized
            };

            form.FormClosed += (_, _) =>
            {
                if (ReferenceEquals(_clientForm, form))
                {
                    _clientForm = null;
                }

                // Exit only if we aren't mid-switch and Form2 isn't open
                if (!_isSwitchingWindows && (_managerForm == null || _managerForm.IsDisposed))
                {
                    _appContext?.ExitThread();
                }
            };

            return form;
        }

        private static Form2 BuildManagerForm()
        {
            var form = new Form2
            {
                WindowState = FormWindowState.Maximized
            };

            form.FormClosed += (_, _) =>
            {
                if (ReferenceEquals(_managerForm, form))
                {
                    _managerForm = null;
                }

                // When manager closes on its own, return to Form1
                if (!_isSwitchingWindows)
                {
                    ShowClientWindow();
                }
            };

            return form;
        }

        private static void CloseAndDisposeForm<TForm>(ref TForm? targetForm) where TForm : Form
        {
            Form? existing = targetForm;
            targetForm = null;

            if (existing != null && !existing.IsDisposed)
            {
                existing.Hide();
                existing.Close();
                existing.Dispose();
            }
        }
    }
}