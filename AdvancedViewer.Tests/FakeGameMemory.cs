// A stand-in for the game's memory in tests: it serves slices of one memory snapshot,
// taken with a Henger/Gali as the active monster.
//
// Each slice is a file in Fixtures/ named by the hex offset it starts at, such as
// 32A1D0.bin. A read that doesn't fall wholly inside one slice fails the test, so a
// reader can't pass by reading bytes no one checked.

namespace AdvancedViewer.Tests
{
    internal sealed class FakeGameMemory : IGameMemory
    {
        private readonly List<(int Start, byte[] Bytes)> _slices = [];

        public FakeGameMemory()
        {
            string fixtureDir = Path.Combine(AppContext.BaseDirectory, "Fixtures");
            foreach (string path in Directory.GetFiles(fixtureDir, "*.bin"))
            {
                int start = Convert.ToInt32(Path.GetFileNameWithoutExtension(path), 16);
                _slices.Add((start, File.ReadAllBytes(path)));
            }
        }

        public bool FindGame() => true;

        public byte[] Read(int offset, int count)
        {
            foreach ((int start, byte[] bytes) in _slices)
            {
                if (offset >= start && offset + count <= start + bytes.Length)
                {
                    return bytes.AsSpan(offset - start, count).ToArray();
                }
            }

            throw new InvalidOperationException($"No fixture slice holds {count} bytes at 0x{offset:X}.");
        }
    }
}
