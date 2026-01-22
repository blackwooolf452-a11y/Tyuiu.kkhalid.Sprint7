using System;
using System.Windows.Forms;

namespace Tyuiu.kkhalid.Sprint7.Task0.V9
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain_KH());
        }
    }
}