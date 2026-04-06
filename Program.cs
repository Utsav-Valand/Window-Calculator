// Program.cs – Application entry point
// Configures DPI awareness and launches the MainForm window.

using System;
using System.Windows.Forms;

namespace Calculator
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Enable high-DPI support so the UI looks sharp on modern displays
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Launch the main calculator window
            Application.Run(new MainForm());
        }
    }
}
