namespace ByteBite_Express
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new Form1());
            Application.Run(new Form1());

            try {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                MessageBox.Show("Connected to MySQL!");
            }
            catch (Exception ex) {
                MessageBox.Show("Connection failed: " + ex.Message);
            }
        }
    }
}