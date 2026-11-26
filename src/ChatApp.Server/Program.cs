using System;
using System.Windows.Forms;
using ChatApp.Server.Forms;

namespace ChatApp.Server
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new ServerMainForm());
        }
    }
}
