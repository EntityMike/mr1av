// Tests for TechChances.For: each of the ten tech chances reads the right stat at the right
// level, and a failed read gives "---" in just the chances that use it.
//
// Every stat gets a different value, so a chance reading the wrong stat or the wrong level
// shows the wrong number. Expected values are worked by hand from the training requirement
// thresholds: a level 1 chance is spoil + fear + stat - 150, and a level 2 or special
// chance is spoil + fear + stat - 400, each between 0 and 100.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class TechChancesTests
    {
        // Spoil and fear add 50 to every stat. These stats give level 1 chances of
        // 11, 22, 33, 44, 55, and 66 %, and level 2 chances of 0 %.
        private static readonly ActiveMonsterData Level1Monster = new()
        {
            Spoil = 20,
            Fear = 30,
            Life = 111,
            Power = 122,
            Defense = 133,
            Skill = 144,
            Speed = 155,
            Intelligence = 166,
        };

        [TestMethod]
        public void Level_1_chances_read_their_locations_stat()
        {
            TechChances chances = TechChances.For(Level1Monster);

            Assert.AreEqual("11 %", chances.AltaVista1);
            Assert.AreEqual("44 %", chances.Tonga1);
            Assert.AreEqual("55 %", chances.Hartville1);
            Assert.AreEqual("66 %", chances.Barees1);
        }

        // These stats give level 2 and special chances of 11, 22, 33, 44, 55, and 66 %,
        // and level 1 chances of 100 %.
        private static readonly ActiveMonsterData Level2Monster = Level1Monster with
        {
            Life = 361,
            Power = 372,
            Defense = 383,
            Skill = 394,
            Speed = 405,
            Intelligence = 416,
        };

        [TestMethod]
        public void Level_2_and_special_chances_read_their_locations_stat()
        {
            TechChances chances = TechChances.For(Level2Monster);

            Assert.AreEqual("11 %", chances.AltaVista2);
            Assert.AreEqual("22 %", chances.Salem);
            Assert.AreEqual("33 %", chances.Reno);
            Assert.AreEqual("44 %", chances.Tonga2);
            Assert.AreEqual("55 %", chances.Hartville2);
            Assert.AreEqual("66 %", chances.Barees2);
        }

        // ---------- failed reads ----------

        [TestMethod]
        public void A_failed_spoil_read_gives_no_value_in_every_chance()
        {
            TechChances chances = TechChances.For(Level1Monster with { Spoil = null });

            CollectionAssert.AreEqual(Enumerable.Repeat("---", 10).ToList(), AllChances(chances).Values.ToList());
        }

        [TestMethod]
        public void A_failed_fear_read_gives_no_value_in_every_chance()
        {
            TechChances chances = TechChances.For(Level1Monster with { Fear = null });

            CollectionAssert.AreEqual(Enumerable.Repeat("---", 10).ToList(), AllChances(chances).Values.ToList());
        }

        [TestMethod]
        [DataRow("Life", new[] { "AltaVista1", "AltaVista2" })]
        [DataRow("Power", new[] { "Salem" })]
        [DataRow("Defense", new[] { "Reno" })]
        [DataRow("Skill", new[] { "Tonga1", "Tonga2" })]
        [DataRow("Speed", new[] { "Hartville1", "Hartville2" })]
        [DataRow("Intelligence", new[] { "Barees1", "Barees2" })]
        public void A_failed_stat_read_gives_no_value_only_in_its_locations_chances(string failedStat, string[] expectedBlank)
        {
            ActiveMonsterData monster = failedStat switch
            {
                "Life" => Level1Monster with { Life = null },
                "Power" => Level1Monster with { Power = null },
                "Defense" => Level1Monster with { Defense = null },
                "Skill" => Level1Monster with { Skill = null },
                "Speed" => Level1Monster with { Speed = null },
                "Intelligence" => Level1Monster with { Intelligence = null },
                _ => throw new ArgumentException("No such stat: " + failedStat),
            };

            Dictionary<string, string> chances = AllChances(TechChances.For(monster));

            foreach ((string location, string chance) in chances)
            {
                if (expectedBlank.Contains(location))
                {
                    Assert.AreEqual("---", chance, location);
                }
                else
                {
                    Assert.AreNotEqual("---", chance, location);
                }
            }
        }

        // The ten chances by name, so a test can check them all.
        private static Dictionary<string, string> AllChances(TechChances chances) => new()
        {
            [nameof(TechChances.AltaVista1)] = chances.AltaVista1,
            [nameof(TechChances.AltaVista2)] = chances.AltaVista2,
            [nameof(TechChances.Salem)] = chances.Salem,
            [nameof(TechChances.Reno)] = chances.Reno,
            [nameof(TechChances.Tonga1)] = chances.Tonga1,
            [nameof(TechChances.Tonga2)] = chances.Tonga2,
            [nameof(TechChances.Hartville1)] = chances.Hartville1,
            [nameof(TechChances.Hartville2)] = chances.Hartville2,
            [nameof(TechChances.Barees1)] = chances.Barees1,
            [nameof(TechChances.Barees2)] = chances.Barees2,
        };
    }
}
