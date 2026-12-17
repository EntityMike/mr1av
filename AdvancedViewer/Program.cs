// The viewer's entry point: opens the main window, which reads the running game's memory
// through Win32GameMemory. The viewer closes when the main window does.

namespace AdvancedViewer
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MonsterDataDisplay(new Win32GameMemory()));
        }
    }
}