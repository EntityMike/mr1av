// Reads the running game's memory through the Win32 API. This is the code that was
// MRProcessWrapper, moved here unchanged apart from the address map, which is now
// GameReader's.

using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AdvancedViewer
{
    internal class Win32GameMemory : IGameMemory
    {
        const int PROCESS_ALLACCESS = 0x1F0FFF;
        [DllImport("kernel32.dll")]
        private static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);
        [DllImport("kernel32.dll")]
        private static extern bool ReadProcessMemory(IntPtr hProcess, int lpBaseAddress, byte[] lpBuffer, int dwSize, ref int lpNumberOfBytesRead);
        [DllImport("kernel32.dll")]
        // Not writing anything just yet
        private static extern bool WriteProcessMemory(IntPtr hProcess, int lpBaseAddress, byte[] lpBuffer, int dwSize, ref int lpNumberOfBytesWritten);

        Process? _gameProcess;             // PSXProcess
        IntPtr _gameMemPtr;                // psxPTR
        int _gameMemBase;                  // PSXBase
        string _gameProcessName;           // EmuFileName
        byte[] _scratchData;               // ScratchData
        int _hasRead;                      // so ReadProcessMemory stops complaining

        #region PROCESS DEFINES
        const string MONSTER_RANCHER_PROCESS_NAME = "MF";
        #endregion


        public Win32GameMemory()
        {
            _gameProcess = null;
            //_gameMemPtr;
            _gameMemBase = 0x00000000;
            _gameProcessName = MONSTER_RANCHER_PROCESS_NAME; // only doing MR1DX (Steam)
            _scratchData = new byte[4];
            _hasRead = 0;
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
                        _gameMemPtr = OpenProcess(PROCESS_ALLACCESS, false, _gameProcess.Id);
                        _gameMemBase = (int)mainModule.BaseAddress;
                    }
                }
                else
                {
                    running = false;
                    _gameProcess = null;
                    _gameMemBase = 0;
                }
            }
            catch // catch everything within here in case we stop abruptly
            {
                running = false;
                _gameProcess = null;
                _gameMemBase = 0;
            }

            return running;
        }

        // Reads into the one shared 4-byte buffer, so count can be at most 4, and the
        // result isn't checked: a failed read returns whatever the last read left there.
        public byte[] Read(int offset, int count)
        {
            ReadProcessMemory(_gameMemPtr, _gameMemBase + offset, _scratchData, count, ref _hasRead);
            return _scratchData[..count];
        }
    }
}
