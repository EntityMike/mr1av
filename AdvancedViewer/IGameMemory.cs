// The seam between the viewer and the game's memory, at the byte level.
// Win32GameMemory reads the running game; the tests replace it with a fake that
// serves slices of a memory snapshot. GameReader turns the bytes into values.

namespace AdvancedViewer
{
    // Disposing it releases the game, if it's attached.
    internal interface IGameMemory : IDisposable
    {
        // Looks for the game and attaches to it. If it's attached already, only checks that
        // the game is still running, and releases it if not. Returns whether it's attached.
        bool FindGame();

        // Reads count bytes at offset from the game's module base. Returns null if the
        // read failed or got fewer bytes than asked.
        byte[]? Read(int offset, int count);
    }
}
