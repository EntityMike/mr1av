// The seam between the viewer and the game's memory, at the byte level.
// Win32GameMemory reads the running game; the tests replace it with a fake that
// serves slices of a memory snapshot. GameReader turns the bytes into values.

namespace AdvancedViewer
{
    internal interface IGameMemory
    {
        // Looks for the game and attaches to it if it isn't attached already.
        // Returns whether it's attached.
        bool FindGame();

        // Reads count bytes at offset from the game's module base. Returns null if the
        // read failed or got fewer bytes than asked.
        byte[]? Read(int offset, int count);
    }
}
