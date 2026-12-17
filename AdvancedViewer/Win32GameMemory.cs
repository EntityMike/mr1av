// Reads the running game's memory through the Win32 API: finds the game's process, attaches
// to it, and reads bytes at an offset from its main module's base address. A read that fails,
// or gets fewer bytes than it asked for, returns null. It knows nothing of what the bytes
// mean.

using System.ComponentModel;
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

        // Scans for the game only while it isn't attached, since a scan walks every process on
        // the PC. Once attached, it only checks whether the game has exited.
        public bool FindGame()
        {
            if (_gameProcess != null)
            {
                if (!_gameProcess.HasExited)
                {
                    return true;
                }

                ReleaseGame();
                return false;
            }

            Process[] possibleMfProcesses = Process.GetProcessesByName(_gameProcessName);
            try
            {
                if (possibleMfProcesses.Length > 0)
                {
                    // default to the first process in the list, in the event that multiple are running
                    AttachTo(possibleMfProcesses[0]);
                }
            }
            // MainModule throws both of these. Either way the game isn't found, and the next
            // scan tries again.
            // - InvalidOperationException: the game exited after the scan listed it.
            // - Win32Exception: Windows couldn't read the game's module list, because its main
            //   module isn't loaded yet or it's partway through exiting. A game run as
            //   administrator lands here too, as access denied, unless the viewer is as well.
            catch (Exception e) when (e is InvalidOperationException or Win32Exception)
            {
            }
            finally
            {
                foreach (Process process in possibleMfProcesses)
                {
                    if (process != _gameProcess)
                    {
                        process.Dispose();
                    }
                }
            }

            return _gameProcess != null;
        }

        // Sets _gameProcess last, so the game only counts as attached once every step has worked.
        private void AttachTo(Process process)
        {
            ProcessModule? mainModule = process.MainModule;
            if (mainModule == null)
            {
                // the game's module list is still empty, so leave it for the next scan
                return;
            }

            // Without the handle nothing can be read. Holding it also keeps Windows from giving
            // the game's process ID to another process, which HasExited would take for the game.
            _gameMemPtr = OpenProcess(PROCESS_ALL_ACCESS, false, process.Id);
            if (_gameMemPtr == 0)
            {
                return;
            }

            _gameMemBase = mainModule.BaseAddress;
            _gameProcess = process;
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

        // Closes the handle that attaching opened and disposes the kept Process. The handle is
        // zeroed to be closed only once: the viewer calls this again when it closes, and by
        // then Windows may have given its number to another of the viewer's handles.
        private void ReleaseGame()
        {
            if (_gameMemPtr != 0)
            {
                CloseHandle(_gameMemPtr);
                _gameMemPtr = 0;
            }

            _gameProcess?.Dispose();
            _gameProcess = null;
            _gameMemBase = 0;
        }
    }
}
