// Tests for MRUtilities. Most pin what a player sees for each value, so a change that
// shouldn't change it (such as rewriting the lookups as tables) can show it didn't, and one
// that should, such as a name fix, changes its expected value in the same commit. The last
// two sections cover the plain value and percentage helpers, and "---" for a read that failed.
//
// Expected values are worked by hand from the notes in MRUtilities and the game's rules,
// not computed the way the code does. LookupsGoldenFileTests pins the breed-name and tech-name
// lookups for the game's breed values, and this file pins them for values outside those.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class MRUtilitiesTests
    {
        // ---------- loyalty ----------

        [TestMethod]
        [DataRow(0, 0, "0")]
        [DataRow(30, 40, "70")]
        [DataRow(50, 49, "99")]
        [DataRow(50, 50, "100")]
        [DataRow(100, 0, "100")]   // spoil alone at 100
        [DataRow(0, 100, "100")]   // fear alone at 100
        [DataRow(60, 70, "100")]   // a sum over 100 caps at 100
        [DataRow(100, 100, "100")]
        public void Loyalty_is_spoil_plus_fear_capped_at_100(int spoil, int fear, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.CalculateLoyalty(spoil, fear));
        }

        // ---------- life index ----------

        // Life index = stress / 10 + fatigue / 20, each rounded down. Rows sit on each
        // band's edges, with both stress and fatigue doing the work.
        [TestMethod]
        [DataRow(0, 0, "0 (0 weeks)", "LightGreen")]
        [DataRow(39, 0, "3 (0 weeks)", "LightGreen")]
        [DataRow(0, 79, "3 (0 weeks)", "LightGreen")]
        [DataRow(40, 0, "4 (-1 week)", "LightYellow")]
        [DataRow(19, 84, "5 (-1 week)", "LightYellow")]   // the notes' worked example
        [DataRow(60, 0, "6 (-2 weeks)", "LightYellow")]
        [DataRow(50, 59, "7 (-2 weeks)", "LightYellow")]
        [DataRow(80, 0, "8 (-3 weeks)", "Orange")]
        [DataRow(90, 19, "9 (-3 weeks)", "Orange")]
        [DataRow(100, 0, "10 (-4 weeks)", "Orange")]
        [DataRow(100, 39, "11 (-4 weeks)", "Orange")]
        [DataRow(100, 40, "12 (-5 weeks)", "OrangeRed")]
        [DataRow(100, 79, "13 (-5 weeks)", "OrangeRed")]
        [DataRow(100, 80, "14 (-6 weeks)", "Red")]
        [DataRow(100, 100, "15 (-6 weeks)", "Red")]
        [DataRow(100, 120, "16 (???)", "Blue")]   // above 15
        [DataRow(255, 255, "37 (???)", "Blue")]
        public void LifeIndex_shows_weeks_lost_and_a_color_per_band(
            int stress, int fatigue, string expectedText, string expectedColor)
        {
            string text = MRUtilities.CalculateLifeIndex(stress, fatigue, out Color color);

            Assert.AreEqual(expectedText, text);
            Assert.AreEqual(expectedColor, color.Name);
        }

        // The life index field's tooltip, character for character.
        [TestMethod]
        public void LifeIndex_tooltip_charts_each_band_and_its_weeks_lost()
        {
            string expected =
                "LI chart: \n" +
                "LI = 0 - 3:    0 weeks\n" +
                "LI = 4 - 5:   -1 week\n" +
                "LI = 6 - 7:   -2 weeks\n" +
                "LI = 8 - 9:   -3 weeks\n" +
                "LI = 10 - 11: -4 weeks\n" +
                "LI = 12 - 13: -5 weeks\n" +
                "LI = 14 - 15: -6 weeks";

            Assert.AreEqual(expected, MRUtilities.LifeIndexTooltip());
        }

        // ---------- tech chances ----------

        // The rule: a level 1 tech needs stat + spoil + fear + a random 0–99 to reach 250.
        // That roll has 100 equally likely values, so the chance is 0% up to a total of 150,
        // then 1% more per point: 1% at 151, 50% at 200, and 100% from 250.
        [TestMethod]
        [DataRow(0, 0, 100, "0")]      // below 0% clamps to 0
        [DataRow(0, 0, 150, "0")]
        [DataRow(0, 0, 151, "1")]
        [DataRow(100, 50, 0, "0")]     // spoil and fear count like the stat
        [DataRow(100, 51, 0, "1")]
        [DataRow(10, 20, 170, "50")]
        [DataRow(0, 0, 249, "99")]
        [DataRow(0, 0, 250, "100")]
        [DataRow(100, 100, 999, "100")] // above 100% clamps to 100
        public void Level1Percentage_counts_up_from_150(int spoil, int fear, int stat, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.CalculateLevel1Percentage(spoil, fear, stat));
        }

        // Level 2 and special techs need 500, so the same shape sits 250 higher.
        [TestMethod]
        [DataRow(0, 0, 300, "0")]
        [DataRow(0, 0, 400, "0")]
        [DataRow(0, 0, 401, "1")]
        [DataRow(100, 300, 0, "0")]
        [DataRow(100, 301, 0, "1")]
        [DataRow(50, 50, 350, "50")]
        [DataRow(0, 0, 499, "99")]
        [DataRow(0, 0, 500, "100")]
        [DataRow(100, 100, 999, "100")]
        public void Level2Percentage_counts_up_from_400(int spoil, int fear, int stat, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.CalculateLevel2Percentage(spoil, fear, stat));
        }

        [TestMethod]
        [DataRow(0, 0, 300, "0")]
        [DataRow(0, 0, 400, "0")]
        [DataRow(0, 0, 401, "1")]
        [DataRow(50, 50, 350, "50")]
        [DataRow(0, 0, 499, "99")]
        [DataRow(0, 0, 500, "100")]
        [DataRow(100, 100, 999, "100")]
        public void SpecialPercentage_matches_level_2(int spoil, int fear, int stat, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.CalculateSpecialPercentage(spoil, fear, stat));
        }

        // ---------- game date ----------

        // The game stores the month and both year bytes so that their hex digits read as
        // decimal: month 0x10 is October, and year bytes 0x10 0x00 are the year 1000.
        [TestMethod]
        [DataRow(0x01, "Jan")]
        [DataRow(0x02, "Feb")]
        [DataRow(0x03, "Mar")]
        [DataRow(0x04, "Apr")]
        [DataRow(0x05, "May")]
        [DataRow(0x06, "Jun")]
        [DataRow(0x07, "Jul")]
        [DataRow(0x08, "Aug")]
        [DataRow(0x09, "Sep")]
        [DataRow(0x10, "Oct")]
        [DataRow(0x11, "Nov")]
        [DataRow(0x12, "Dec")]
        public void GameDate_reads_the_month_as_hex(int month, string expectedMonth)
        {
            Assert.AreEqual($"2w {expectedMonth} 1000", MRUtilities.FormatGameDate(2, month, 0x10, 0x00));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(0x0A)]   // 0x0A to 0x0F read as no month: their hex has a letter
        [DataRow(0x0F)]
        [DataRow(0x13)]
        public void GameDate_month_is_question_marks_when_it_is_not_a_month(int month)
        {
            // Only the month becomes "???": the week and year still show.
            Assert.AreEqual("2w ??? 1000", MRUtilities.FormatGameDate(2, month, 0x10, 0x00));
        }

        [TestMethod]
        [DataRow(0x10, 0x17, "1w Jan 1017")]   // the fixture's date
        [DataRow(0x12, 0x34, "1w Jan 1234")]
        [DataRow(0x10, 0x05, "1w Jan 1005")]
        [DataRow(0x00, 0x00, "1w Jan 0000")]
        public void GameDate_year_is_its_two_bytes_as_hex_digits(int year12, int year34, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatGameDate(1, 0x01, year12, year34));
        }

        [TestMethod]
        public void GameDate_week_is_plain_decimal()
        {
            Assert.AreEqual("4w Oct 1000", MRUtilities.FormatGameDate(4, 0x10, 0x10, 0x00));
        }

        // ---------- age, lifespan, money ----------

        // The game counts age in weeks: 4 weeks a month, 48 a year.
        [TestMethod]
        [DataRow(0, "0y 0m 0w")]
        [DataRow(1, "0y 0m 1w")]
        [DataRow(4, "0y 1m 0w")]
        [DataRow(47, "0y 11m 3w")]
        [DataRow(48, "1y 0m 0w")]
        [DataRow(260, "5y 5m 0w")]   // the fixture's age
        public void Age_is_years_months_and_weeks(int age, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatAge(age));
        }

        [TestMethod]
        [DataRow(0, "0w")]
        [DataRow(280, "280w")]
        public void LifeSpan_is_weeks(int lifespan, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatLifeSpan(lifespan));
        }

        [TestMethod]
        [DataRow(0, "0 G")]
        [DataRow(197630, "197630 G")]   // no thousands separator
        public void PlayerMoney_is_gold_without_separators(int money, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatPlayerMoney(money));
        }

        // ---------- breed ----------

        [TestMethod]
        [DataRow(14, 8, "Henger / Gali")]
        [DataRow(0, 0, "Dino / Dino")]
        [DataRow(3, 12, "Pixie / Dragon")]
        [DataRow(19, 19, "Disk / Disk")]
        [DataRow(0, 20, "Dino / (Special)")]   // sub breeds 20–22 are the game's special ones
        [DataRow(0, 21, "Dino / (Special)")]
        [DataRow(0, 22, "Dino / (Special)")]
        public void Breed_is_main_slash_sub(int main, int sub, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatBreed(main, sub));
        }

        // ---------- breed values the game never has ----------

        // A main breed outside 0–19 (the special breeds 20–22 are only ever sub breeds), or
        // a sub breed outside 0–22, gives "???", never an exception.

        [TestMethod]
        [DataRow(20, 0, "??? / Dino")]   // a special breed as the main breed
        [DataRow(22, 22, "??? / (Special)")]
        [DataRow(-1, 0, "??? / Dino")]
        [DataRow(23, 0, "??? / Dino")]
        [DataRow(255, 0, "??? / Dino")]
        [DataRow(0, -1, "Dino / ???")]
        [DataRow(0, 23, "Dino / ???")]
        [DataRow(0, 255, "Dino / ???")]
        [DataRow(255, 255, "??? / ???")]
        public void Breed_is_three_question_marks_for_a_side_the_game_never_has(int main, int sub, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatBreed(main, sub));
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(23)]
        [DataRow(255)]
        public void Breed_name_is_three_question_marks_for_a_main_breed_outside_0_to_22(int main)
        {
            Assert.AreEqual("???", MRUtilities.FormatBreedName(main, 0));
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(23)]
        [DataRow(255)]
        public void Breed_name_is_three_question_marks_for_a_sub_breed_outside_0_to_22(int sub)
        {
            Assert.AreEqual("???", MRUtilities.FormatBreedName(0, sub));
        }

        [TestMethod]
        [DataRow(-1)]
        [DataRow(23)]
        [DataRow(255)]
        public void Tech_names_are_three_question_marks_for_a_main_breed_outside_0_to_22(int main)
        {
            Func<int?, string>[] techLookups =
            [
                MRUtilities.GetHit1TechName, MRUtilities.GetHit2TechName,
                MRUtilities.GetHeavy1TechName, MRUtilities.GetHeavy2TechName,
                MRUtilities.GetWither1TechName, MRUtilities.GetWither2TechName,
                MRUtilities.GetRanged1TechName, MRUtilities.GetRanged2TechName,
                MRUtilities.GetSpecial1TechName, MRUtilities.GetSpecial2TechName,
            ];

            foreach (Func<int?, string> lookup in techLookups)
            {
                Assert.AreEqual("???", lookup(main));
            }
        }

        // ---------- plain values and percentages ----------

        [TestMethod]
        [DataRow(0, "0")]
        [DataRow(999, "999")]
        [DataRow(-1, "-1")]
        [DataRow(null, "---")]   // a read that failed
        public void Value_is_its_number_or_dashes(int? value, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatValue(value));
        }

        [TestMethod]
        [DataRow("0", "0 %")]
        [DataRow("100", "100 %")]
        [DataRow("---", "---")]   // no "%" after a chance computed from a failed read
        public void Percentage_adds_a_percent_sign_unless_it_is_dashes(string chance, string expected)
        {
            Assert.AreEqual(expected, MRUtilities.FormatPercentage(chance));
        }

        // ---------- failed reads ----------

        // A null input is a read that failed. Each function shows "---" for it, and a
        // function with several inputs shows "---" if any of them failed.

        [TestMethod]
        [DataRow(null, 40)]
        [DataRow(30, null)]
        public void Loyalty_is_dashes_when_a_read_failed(int? spoil, int? fear)
        {
            Assert.AreEqual("---", MRUtilities.CalculateLoyalty(spoil, fear));
        }

        [TestMethod]
        [DataRow(null, 84)]
        [DataRow(19, null)]
        public void LifeIndex_is_dashes_on_the_blank_background_when_a_read_failed(int? stress, int? fatigue)
        {
            string text = MRUtilities.CalculateLifeIndex(stress, fatigue, out Color color);

            // The same background as when the game isn't found.
            Assert.AreEqual("---", text);
            Assert.AreEqual(SystemColors.Control, color);
        }

        [TestMethod]
        [DataRow(null, 50, 350)]
        [DataRow(50, null, 350)]
        [DataRow(50, 50, null)]
        public void Tech_chances_are_dashes_when_a_read_failed(int? spoil, int? fear, int? stat)
        {
            Assert.AreEqual("---", MRUtilities.CalculateLevel1Percentage(spoil, fear, stat));
            Assert.AreEqual("---", MRUtilities.CalculateLevel2Percentage(spoil, fear, stat));
            Assert.AreEqual("---", MRUtilities.CalculateSpecialPercentage(spoil, fear, stat));
        }

        [TestMethod]
        [DataRow(null, 0x01, 0x10, 0x17)]
        [DataRow(1, null, 0x10, 0x17)]
        [DataRow(1, 0x01, null, 0x17)]
        [DataRow(1, 0x01, 0x10, null)]
        public void GameDate_is_dashes_when_a_read_failed(int? week, int? month, int? year12, int? year34)
        {
            Assert.AreEqual("---", MRUtilities.FormatGameDate(week, month, year12, year34));
        }

        [TestMethod]
        public void Age_is_dashes_when_its_read_failed()
        {
            Assert.AreEqual("---", MRUtilities.FormatAge(null));
        }

        [TestMethod]
        public void LifeSpan_is_dashes_when_its_read_failed()
        {
            Assert.AreEqual("---", MRUtilities.FormatLifeSpan(null));
        }

        [TestMethod]
        public void PlayerMoney_is_dashes_when_its_read_failed()
        {
            Assert.AreEqual("---", MRUtilities.FormatPlayerMoney(null));
        }

        [TestMethod]
        [DataRow(null, 8)]
        [DataRow(14, null)]
        public void Breed_and_breed_name_are_dashes_when_a_read_failed(int? main, int? sub)
        {
            Assert.AreEqual("---", MRUtilities.FormatBreed(main, sub));
            Assert.AreEqual("---", MRUtilities.FormatBreedName(main, sub));
        }

        [TestMethod]
        public void Tech_names_are_dashes_when_the_main_breed_read_failed()
        {
            Assert.AreEqual("---", MRUtilities.GetHit1TechName(null));
            Assert.AreEqual("---", MRUtilities.GetHit2TechName(null));
            Assert.AreEqual("---", MRUtilities.GetHeavy1TechName(null));
            Assert.AreEqual("---", MRUtilities.GetHeavy2TechName(null));
            Assert.AreEqual("---", MRUtilities.GetWither1TechName(null));
            Assert.AreEqual("---", MRUtilities.GetWither2TechName(null));
            Assert.AreEqual("---", MRUtilities.GetRanged1TechName(null));
            Assert.AreEqual("---", MRUtilities.GetRanged2TechName(null));
            Assert.AreEqual("---", MRUtilities.GetSpecial1TechName(null));
            Assert.AreEqual("---", MRUtilities.GetSpecial2TechName(null));
        }
    }
}
