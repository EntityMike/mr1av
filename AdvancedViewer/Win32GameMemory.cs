// Reads the running game's memory through the Win32 API. This is the code that was
// MRProcessWrapper, moved here. The address map is now GameReader's, and a read that
// fails returns null rather than a shared buffer's old bytes.

using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AdvancedViewer
{
    internal class Win32GameMemory : IGameMemory
    {
        // Nothing writes to the game yet. PROCESS_ALL_ACCESS and WriteProcessMemory are kept
        // on purpose for later features that will, so don't remove them as unused or narrow
        // the access to reading.
        const int PROCESS_ALL_ACCESS = 0x1F0FFF;

        // In a 64-bit exe, handles, addresses, and SIZE_T are 8 bytes, so they're nint and
        // nuint here. DWORD and BOOL stay 4 bytes, which int and bool match.
        [DllImport("kernel32.dll")]
        private static extern nint OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);
        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(nint hObject);
        [DllImport("kernel32.dll")]
        private static extern bool ReadProcessMemory(nint hProcess, nint lpBaseAddress, byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesRead);
        [DllImport("kernel32.dll")]
        private static extern bool WriteProcessMemory(nint hProcess, nint lpBaseAddress, byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesWritten);

        Process? _gameProcess;
        nint _gameMemPtr;
        nint _gameMemBase;
        string _gameProcessName;

    #region PROCESS CONSTANTS
        const string MONSTER_RANCHER_PROCESS_NAME = "MF";
    #endregion


        public Win32GameMemory()
        {
            _gameProcess = null;
            _gameMemPtr = 0;
            _gameMemBase = 0x00000000;
            _gameProcessName = MONSTER_RANCHER_PROCESS_NAME; // only doing MR1DX (Steam)
        }

        public bool FindGame()
        {
            bool running = false;

            try
            {
                Process[] possibleMfProcesses = Process.GetProcessesByName(_gameProcessName);
                if (possibleMfProcesses.Length > 0) // Monster Rancher process is running
                {
                    running = true;
                    // only attach to the process if we haven't already
                    if (_gameMemBase == 0)
                    {
                        // default to the first process in the list, in the event that multiple are running
                        _gameProcess = possibleMfProcesses[0];
                        // MainModule can be null while the game is still starting up. Throwing
                        // lets the catch below report it as not running, so the next scan retries.
                        ProcessModule mainModule = _gameProcess.MainModule
                            ?? throw new InvalidOperationException("The game's main module isn't loaded yet.");
                        _gameMemPtr = OpenProcess(PROCESS_ALL_ACCESS, false, _gameProcess.Id);
                        _gameMemBase = mainModule.BaseAddress;
                    }
                }
                else
                {
                    running = false;
                    ReleaseGame();
                }
            }
            catch // catch everything within here in case we stop abruptly
            {
                running = false;
                ReleaseGame();
            }

            return running;
        }

        // Each read gets its own buffer, so a failed read can't hand back bytes that an
        // earlier read left behind.
        public byte[]? Read(int offset, int count)
        {
            var buffer = new byte[count];

            bool succeeded = ReadProcessMemory(_gameMemPtr, _gameMemBase + offset, buffer, (nuint)count, out nuint bytesRead);

            return succeeded && bytesRead == (nuint)count ? buffer : null;
        }

        public void Dispose()
        {
            ReleaseGame();
        }

        // Closes the handle that attaching opened. FindGame calls this on every scan that
        // doesn't find the game, so the handle is zeroed to be closed only once: by the next
        // scan, Windows may have given its number to another of the viewer's handles.
        private void ReleaseGame()
        {
            if (_gameMemPtr != 0)
            {
                CloseHandle(_gameMemPtr);
                _gameMemPtr = 0;
            }

            _gameProcess = null;
            _gameMemBase = 0;
        }
    }
}
