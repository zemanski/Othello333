using Othello.Control;
using System;
using System.Windows.Forms;

namespace Othello
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppControl app = new AppControl();
            app.Run();
        }
    }
}