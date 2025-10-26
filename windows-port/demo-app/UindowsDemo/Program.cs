using System;
using System.Windows.Forms;
using UindowsDemo; // Ensure this matches your namespace

namespace UindowsDemo
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Set up application-wide exception handling BEFORE Application.Run
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            ApplicationConfiguration.Initialize();
            
            // This is where the application crashes:
            Application.Run(new Form1());
        }

        // Handler for exceptions thrown on the main UI thread
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show("CRASH: Unhandled UI Thread Exception.\n\nError: " + e.Exception.Message + "\n\nStack: " + e.Exception.StackTrace, "FATAL ERROR (Thread)", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Handler for exceptions thrown on background threads or VERY early
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            MessageBox.Show("CRASH: Unhandled Domain Exception.\n\nError: " + ex.Message + "\n\nStack: " + ex.StackTrace, "FATAL ERROR (Domain)", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}