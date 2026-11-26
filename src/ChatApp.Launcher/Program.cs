using System;
using System.Windows.Forms;
using ChatApp.Launcher.Forms;

namespace ChatApp.Launcher
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LauncherMainForm());
        }
    }
}
