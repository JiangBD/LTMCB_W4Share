using System.Runtime.InteropServices;

namespace W4Share
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            InitializeSingletons();
            Thread.Sleep(150);
            Application.Run(new MainForm());
            
        }
        static async void InitializeSingletons()
        {
            DatabaseAccessor.CreateDatabaseAccessor();
            W4ShareStation.StartStation();
            W4ShareSender.InitializeSender();
            W4ShareReceiver.InitializeReceiver();
            await Task.Delay(200);                        
        }
        
        


    }
}