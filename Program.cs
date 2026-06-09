using System;
using System.Windows.Forms;

namespace GigaPrime3D
{
    // WPF App.xaml / App.xaml.cs (StartupUri="MainWindow.xaml") folds into this
    // classic WinForms entry point. STAThread is required for the native
    // ProEssentials window and standard Windows dialogs.
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
