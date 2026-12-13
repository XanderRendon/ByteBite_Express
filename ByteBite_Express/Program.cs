namespace ByteBite_Express
{
    internal static class Program
    {
        private static ApplicationContext? appContext;
        private static Form1? clientForm;
        private static Form2? managerForm;
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            clientForm = CreateClientForm();
            appContext = new ApplicationContext(clientForm);
            Application.Run(appContext);
            //Application.Run(new Form1());
        }

        private static Form1 CreateClientForm() {
            var form = new Form1 {
                WindowState = FormWindowState.Maximized
            };
            form.FormClosed += (_, _) => {
                clientForm = null;
                if (managerForm == null || managerForm.IsDisposed) {
                    appContext?.ExitThread();
                }
            };
            return form;
        }

        private static Form2 CreateManagerForm() {
            var form = new Form2 {
                WindowState = FormWindowState.Maximized
            };
            form.FormClosed += (_, _) => {
                managerForm = null;
                // Reopen client maximized when manager closes
                ShowClientWindow();
            };
            return form;
        }

        public static void ShowManagerWindow() {
            if (managerForm == null || managerForm.IsDisposed) {
                managerForm = CreateManagerForm();
                appContext!.MainForm = managerForm;
            }
            managerForm.WindowState = FormWindowState.Maximized;
            managerForm.Show();
            managerForm.BringToFront();
            if (clientForm != null && !clientForm.IsDisposed) {
                clientForm.Close();
            }
        }

        public static void ShowClientWindow() {
            if (clientForm == null || clientForm.IsDisposed) {
                clientForm = CreateClientForm();
                appContext!.MainForm = clientForm;
            }
            clientForm.WindowState = FormWindowState.Maximized;
            clientForm.Show();
            clientForm.BringToFront();
            if (managerForm != null && !managerForm.IsDisposed) {
                managerForm.Close();
            }
        }
    }
}