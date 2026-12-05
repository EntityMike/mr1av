// Tests that GameReader reads each field at the right offset and size.
//
// The expected values come from a hex dump of the fixtures, not from the viewer. Each
// test notes the bytes it expects, little-endian. The fixtures come from a public copy
// of a snapshot: its monster names are fake, and a few values were changed to other
// valid ones so a field read with the wrong size gets a different value. The memory-
// reader ticket 01's Comments list those changes.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class GameReaderTests
    {
        private readonly GameReader _reader = new(new FakeGameMemory());

        // ---------- active monster: stats ----------

        [TestMethod]
        public void Life_is_two_bytes_at_32A1E6()
        {
            // 2C 01
            Assert.AreEqual(300, _reader.ReadActiveMonster().Life);
        }

        [TestMethod]
        public void Power_is_two_bytes_at_32A1EA()
        {
            // C2 01
            Assert.AreEqual(450, _reader.ReadActiveMonster().Power);
        }

        [TestMethod]
        public void Defense_is_two_bytes_at_32A1EC()
        {
            // 58 02
            Assert.AreEqual(600, _reader.ReadActiveMonster().Defense);
        }

        [TestMethod]
        public void Skill_is_two_bytes_at_32A1EE()
        {
            // 04 02
            Assert.AreEqual(516, _reader.ReadActiveMonster().Skill);
        }

        [TestMethod]
        public void Speed_is_two_bytes_at_32A1F2()
        {
            // 34 03
            Assert.AreEqual(820, _reader.ReadActiveMonster().Speed);
        }

        [TestMethod]
        public void Intelligence_is_two_bytes_at_32A1F4()
        {
            // E7 03
            Assert.AreEqual(999, _reader.ReadActiveMonster().Intelligence);
        }

        // ---------- active monster: everything else ----------

        [TestMethod]
        public void LifeSpan_is_two_bytes_at_32C37C()
        {
            // 18 01
            Assert.AreEqual(280, _reader.ReadActiveMonster().LifeSpan);
        }

        [TestMethod]
        public void Age_is_two_bytes_at_32C370()
        {
            // 04 01
            Assert.AreEqual(260, _reader.ReadActiveMonster().Age);
        }

        [TestMethod]
        public void Fatigue_is_one_byte_at_32A1D3()
        {
            // 00
            Assert.AreEqual(0, _reader.ReadActiveMonster().Fatigue);
        }

        [TestMethod]
        public void Stress_is_one_byte_at_32A1D9()
        {
            // 1E
            Assert.AreEqual(30, _reader.ReadActiveMonster().Stress);
        }

        [TestMethod]
        public void Spoil_is_one_byte_at_32A1D7()
        {
            // 64
            Assert.AreEqual(100, _reader.ReadActiveMonster().Spoil);
        }

        [TestMethod]
        public void Fear_is_one_byte_at_32A1D8()
        {
            // 4C
            Assert.AreEqual(76, _reader.ReadActiveMonster().Fear);
        }

        [TestMethod]
        public void Seriousness_is_one_byte_at_32C357()
        {
            // 37
            Assert.AreEqual(55, _reader.ReadActiveMonster().Seriousness);
        }

        [TestMethod]
        public void Potential_is_two_bytes_at_32C46A()
        {
            // 6E 00
            Assert.AreEqual(110, _reader.ReadActiveMonster().Potential);
        }

        [TestMethod]
        public void GutsRate_is_one_byte_at_32A1F0()
        {
            // 10
            Assert.AreEqual(16, _reader.ReadActiveMonster().GutsRate);
        }

        [TestMethod]
        public void MainBreed_is_one_byte_at_32A1FC()
        {
            // 0E: Henger
            Assert.AreEqual(14, _reader.ReadActiveMonster().MainBreed);
        }

        [TestMethod]
        public void SubBreed_is_one_byte_at_32A1FE()
        {
            // 08: Gali
            Assert.AreEqual(8, _reader.ReadActiveMonster().SubBreed);
        }

        // ---------- game ----------

        [TestMethod]
        public void Money_is_four_bytes_at_32C528()
        {
            // FE 03 03 00
            Assert.AreEqual(197630, _reader.ReadGame().Money);
        }

        [TestMethod]
        public void Week_is_one_byte_at_32C508()
        {
            // 01
            Assert.AreEqual(1, _reader.ReadGame().Week);
        }

        [TestMethod]
        public void Month_is_one_byte_at_32C50C()
        {
            // 01
            Assert.AreEqual(1, _reader.ReadGame().Month);
        }

        [TestMethod]
        public void Year34_is_one_byte_at_32C510()
        {
            // 17
            Assert.AreEqual(23, _reader.ReadGame().Year34);
        }

        [TestMethod]
        public void Year12_is_one_byte_at_32C514()
        {
            // 10
            Assert.AreEqual(16, _reader.ReadGame().Year12);
        }

        // ---------- failed reads ----------

        [TestMethod]
        public void A_failed_read_gives_null_and_the_other_fields_keep_their_values()
        {
            // Potential is the only field in its slice, so leaving that slice out fails
            // just its read. The fields read before and after it keep their values.
            GameReader reader = new(new FakeGameMemory(leaveOut: 0x32C46A));

            ActiveMonsterData monster = reader.ReadActiveMonster();

            Assert.IsNull(monster.Potential);
            Assert.AreEqual(55, monster.Seriousness);
            Assert.AreEqual(16, monster.GutsRate);
        }

        [TestMethod]
        public void Game_fields_are_null_when_their_reads_fail()
        {
            // The date and money share one slice.
            GameReader reader = new(new FakeGameMemory(leaveOut: 0x32C508));

            GameData game = reader.ReadGame();

            Assert.IsNull(game.Money);
            Assert.IsNull(game.Week);
            Assert.IsNull(game.Month);
            Assert.IsNull(game.Year12);
            Assert.IsNull(game.Year34);
        }
    }
}
