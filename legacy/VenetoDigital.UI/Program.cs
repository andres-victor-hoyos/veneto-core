using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace VenetoDigital.UI
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Seteamos la cultura a Español Argentina
            CultureInfo esARcultureInfo = new CultureInfo("es-AR");
            esARcultureInfo.NumberFormat.CurrencyDecimalSeparator = ".";
            esARcultureInfo.NumberFormat.NumberDecimalSeparator = ".";
            esARcultureInfo.NumberFormat.CurrencyGroupSeparator = ".";
            esARcultureInfo.NumberFormat.CurrencyDecimalDigits = 2; 
            esARcultureInfo.NumberFormat.CurrencySymbol = "$";
            esARcultureInfo.NumberFormat.NumberDecimalDigits = 2;
            Thread.CurrentThread.CurrentCulture = esARcultureInfo;
            Thread.CurrentThread.CurrentUICulture = esARcultureInfo;

            string processName = Process.GetCurrentProcess().ProcessName;
            Process[] instances = Process.GetProcessesByName(processName);

            if (instances.Length > 1)
            {
                MessageBox.Show("La aplicación ya se está ejecutando.");
                return;
            }


            //Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);//TIRO LAS EXCEPCIONES
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            frmLogin fLogin = new frmLogin();
            if (fLogin.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Main());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
