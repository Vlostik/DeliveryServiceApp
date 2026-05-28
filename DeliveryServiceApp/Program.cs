using DeliveryServiceApp.Data;
using DeliveryServiceApp.Forms;
using System;
using System.Windows.Forms;

namespace DeliveryServiceApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseInitializer.Initialize();
            Application.Run(new LoginForm());
        }
    }
}