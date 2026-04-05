using FastDcReplace.Forms;
using System;
using System.Windows.Forms;

namespace FastDcReplace
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}