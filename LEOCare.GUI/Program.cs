using System;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var ungDung = new PhienUngDungContext())
            {
                Application.Run(ungDung);
            }
        }
    }
}