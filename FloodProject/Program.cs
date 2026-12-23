using System;
using System.Windows.Forms;
using FloodProject.Forms;

namespace FloodProject
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // NT-01: khởi tạo giấy phép ArcGIS + Spatial Analyst trước khi tạo bất kỳ Ax control nào.
            string error;
            using (var splash = new FrmSplash())
            {
                splash.StartPosition = FormStartPosition.CenterScreen;
                splash.Show();
                Application.DoEvents();
                while (!LicenseInitializer.TryInit(out error))
                {
                    splash.Hide();
                    using (var fail = FrmSplash.Create(true))
                    {
                        fail.StartPosition = FormStartPosition.CenterScreen;
                        if (fail.ShowDialog() != DialogResult.Retry)
                        {
                            return;
                        }
                    }
                    splash.Show();
                    Application.DoEvents();
                }
            }
            try
            {
                Application.Run(new FrmMain());
            }
            finally
            {
                LicenseInitializer.Shutdown();
            }
        }
    }
}
