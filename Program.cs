using Quan_ly_ban_xe_may_2025.Views;

namespace Quan_ly_ban_xe_may_2025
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
            System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.DpiUnaware);
            System.Windows.Forms.Application.Run(new frmLogin());
        }
    }
}