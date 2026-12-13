// A stand-in for the game's memory in tests: it serves slices of one memory snapshot,
// taken with a Henger/Gali as the active monster.
//
// Each slice is a file in Fixtures/ named by the hex offset it starts at, such as
// 32A1D0.bin. A read that doesn't fall wholly inside one slice fails, as a failed read
// of the game's memory does: it returns null. So a reader that reads bytes no one
// checked gets null, not a value, and its test fails.
//
// leaveOut names slices to leave out by their start offset, so a test can make the
// reads in them fail.

namespace AdvancedViewer.Tests
{
    internal sealed class FakeGameMemory : IGameMemory
    {
        private readonly List<(int Start, byte[] Bytes)> _slices = [];

        public FakeGameMemory(params int[] leaveOut)
        {
            string fixtureDir = Path.Combine(AppContext.BaseDirectory, "Fixtures");
            foreach (string path in Directory.GetFiles(fixtureDir, "*.bin"))
            {
                int start = Convert.ToInt32(Path.GetFileNameWithoutExtension(path), 16);
                if (!leaveOut.Contains(start))
                {
                    _slices.Add((start, File.ReadAllBytes(path)));
                }
            }
        }

        public bool FindGame() => true;

        public byte[]? Read(int offset, int count)
        {
            foreach ((int start, byte[] bytes) in _slices)
            {
                if (offset >= start && offset + count <= start + bytes.Length)
                {
                    return bytes.AsSpan(offset - start, count).ToArray();
                }
            }

            return null;
        }

        // nothing to release
        public void Dispose() { }
    }
}
