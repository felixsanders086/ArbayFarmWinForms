
using ArbayFarmWinForms.Forms;
using System;
using System.Windows.Forms;

namespace ArbayFarmWinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            if (!DatabaseHelper.TestConnection())
            {
                return;
            }
            Application.Run(new FormLogin());
        }
    }
}
