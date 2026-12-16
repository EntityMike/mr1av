// Opens a web address in the player's default browser. Every link opens through here, so each
// handles a browser that can't be opened the same way.

using System.ComponentModel;
using System.Diagnostics;

namespace AdvancedViewer
{
    internal static class WebLink
    {
        public static void Open(string url)
        {
            try
            {
                // Without UseShellExecute, .NET tries to run the address as a program and fails.
                // With it, Windows hands the address to the default browser.
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true })?.Dispose();
            }
            // Windows couldn't open the address, such as when no default browser is set. Nothing
            // happens then, as when the update check can't reach GitHub.
            catch (Win32Exception)
            {
            }
        }
    }
}
