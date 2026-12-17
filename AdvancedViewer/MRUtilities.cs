namespace AdvancedViewer
{
    internal static class MRUtilities
    {
    #region DATA MASKS / ENUMS / CONSTANTS
        public enum Breed
        {
            Dino     = 0x00, // 0
            Golem    = 0x01, // 1
            Tiger    = 0x02, // 2
            Pixie    = 0x03, // 3
            Worm     = 0x04, // 4
            Jell     = 0x05, // 5
            Suezo    = 0x06, // 6
            Hare     = 0x07, // 7
            Gali     = 0x08, // 8
            Monol    = 0x09, // 9
            Naga     = 0x0A, // 10
            Plant    = 0x0B, // 11
            Dragon   = 0x0C, // 12
            Magic    = 0x0D, // 13
            Henger   = 0x0E, // 14
            Nya      = 0x0F, // 15
            Ape      = 0x10, // 16
            Ghost    = 0x11, // 17
            Doodle   = 0x12, // 18
            Disk     = 0x13, // 19
            Special1 = 0x14, // 20
            Special2 = 0x15, // 21
            Special3 = 0x16, // 22
        }

        // What the viewer shows for a value it doesn't have. The functions below take
        // their inputs as int?, where null is a read that failed, and return this when
        // any input is null, so nothing is ever computed from a wrong value.
        public const string NoValue = "---";
    #endregion // DATA MASKS / ENUMS / CONSTANTS

        // For a field the viewer shows as a plain number, such as a stat or stress.
        public static string FormatValue(int? value)
        {
            return value?.ToString() ?? NoValue;
        }

        // For a tech chance from one of the Calculate...Percentage functions below.
        public static string FormatPercentage(string chance)
        {
            return chance == NoValue ? NoValue : chance + " %";
        }

        public static string CalculateLoyalty(int? spoil, int? fear)
        {
            if (spoil is not int spoilValue || fear is not int fearValue)
            {
                return NoValue;
            }

            // Notes from Fenrick:
            // They’re just added together. But each value can still go up
            // to 100 while loyalty caps at 100.
            if (spoilValue >= 100 || fearValue >= 100 || (spoilValue + fearValue >= 100))
                return (100).ToString();
            else
                return (spoilValue + fearValue).ToString();
        }
        
        // Notes from Fenrick:
        //---
        // You can base this off the Stress and Fatigue values.
        // LI = (Fatigue/20 (r↓) ) + (Stress/10 (r↓) )
        // The value, no matter what the decimal, is always rounded down/floored
        // so, for example:
        //---
        // Fatigue: 84  (84/20 = 4.2 (r↓) = 4
        // Stress: 19  (19/10 = 1.9 (r↓) = 1
        // 4+1 = 5
        // LI = 5 (-2 weeks)
        //---
        // After testing, we decided to scale down the weeks lost by 1 to
        // be more consistent with MR2AV to avoid confusion by users.
        //---
        //
        // So each band's weeks lost below is one fewer than the game's. A life index
        // outside every band shows "???" in blue.
        private static readonly (int Low, int High, int WeeksLost, Color Color)[] LifeIndexBands =
        [
            (0,  3,   0, Color.LightGreen),
            (4,  5,  -1, Color.LightYellow),
            (6,  7,  -2, Color.LightYellow),
            (8,  9,  -3, Color.Orange),
            (10, 11, -4, Color.Orange),
            (12, 13, -5, Color.OrangeRed),
            (14, 15, -6, Color.Red),
        ];

        public static string CalculateLifeIndex(int? stress, int? fatigue, out Color code)
        {
            if (stress is not int stressValue || fatigue is not int fatigueValue)
            {
                // the blank background, as when the game isn't found
                code = SystemColors.Control;
                return NoValue;
            }

            // ints always cut off the decimal; automatically rounds down
            int lifeIndex = (stressValue / 10) + (fatigueValue / 20);

            foreach ((int low, int high, int weeksLost, Color color) in LifeIndexBands)
            {
                if (lifeIndex >= low && lifeIndex <= high)
                {
                    code = color;
                    return $"{lifeIndex} ({weeksLost} {WeeksUnit(weeksLost)})";
                }
            }

            code = Color.Blue;
            return $"{lifeIndex} (???)";
        }

        // The life index field's tooltip: one line per band, such as "LI = 4 - 5:   -1 week".
        // Each range is padded to the width of the longest, "LI = 10 - 11:", and each
        // weeks lost to two characters, so the numbers line up on their sign.
        public static string LifeIndexTooltip()
        {
            IEnumerable<string> lines = LifeIndexBands.Select(band =>
            {
                string range = $"LI = {band.Low} - {band.High}:";
                return $"{range,-13} {band.WeeksLost,2} {WeeksUnit(band.WeeksLost)}";
            });

            return "LI chart: \n" + string.Join("\n", lines);
        }

        private static string WeeksUnit(int weeks)
        {
            return Math.Abs(weeks) == 1 ? "week" : "weeks";
        }

        public static string FormatLifeSpan(int? lifespan)
        {
            if (lifespan is not int lifespanValue)
            {
                return NoValue;
            }

            return lifespanValue.ToString() + "w";
        }

        public static string FormatPlayerMoney(int? money)
        {
            if (money is not int moneyValue)
            {
                return NoValue;
            }

            return moneyValue.ToString() + " G";
        }

        public static string FormatAge(int? age)
        {
            if (age is not int ageValue)
            {
                return NoValue;
            }

            int weeks = ageValue % 4;
            int months = (ageValue % 48) / 4;
            int years = ageValue / 48;

            string formattedAge = years + "y " + months + "m " + weeks + "w";

            return formattedAge;
        }

        public static string FormatBreed(int? main, int? sub)
        {
            if (main is not int mainValue || sub is not int subValue)
            {
                return NoValue;
            }

            // A value with no Breed, such as from a bad read, shows "???" rather than a
            // bare number.
            string mainName = Enum.IsDefined((Breed)mainValue) ? ((Breed)mainValue).ToString() : "???";

            // Sub breeds 20–22 are each main breed's three special ones. The game has no
            // family name for them, so the field says what they are, in parentheses so it
            // doesn't read as a breed name.
            string subName = !Enum.IsDefined((Breed)subValue) ? "???"
                : subValue >= (int)Breed.Special1 ? "(Special)"
                : ((Breed)subValue).ToString();

            return mainName + " / " + subName;
        }

        public static string FormatGameDate(int? week, int? month, int? year12, int? year34)
        {
            if (week is not int weekValue || month is not int monthValue ||
                year12 is not int year12Value || year34 is not int year34Value)
            {
                return NoValue;
            }

            string weekFormatted = weekValue.ToString() + "w ";

            // Notes from Soken:
            // All input parameters come in as Decimal values. However, for some weird reason
            // month and year are supposed to be displayed as their Hex equivalent. So:
            // if year12 = 16 and year34 = 00  ==> 16 = 0x10 and 00 = 0x00 so the year is 1000.
            // if month = 9 ==> 9 = 0x09 so month is Sep.
            // if month = 16 ==> 16 = 0x10 so month is Oct.
            // Notice that for month we are skipping decimal 10 - 15 since we see it as hex.
            string monthFormatted;

            switch (monthValue)
            {
                case 0x01: monthFormatted = "Jan "; break;
                case 0x02: monthFormatted = "Feb "; break;
                case 0x03: monthFormatted = "Mar "; break;
                case 0x04: monthFormatted = "Apr "; break;
                case 0x05: monthFormatted = "May "; break;
                case 0x06: monthFormatted = "Jun "; break;
                case 0x07: monthFormatted = "Jul "; break;
                case 0x08: monthFormatted = "Aug "; break;
                case 0x09: monthFormatted = "Sep "; break;
                case 0x10: monthFormatted = "Oct "; break;
                case 0x11: monthFormatted = "Nov "; break;
                case 0x12: monthFormatted = "Dec "; break;
                default: return "???";
            }

            // if the user is able to go past the year 9999 (is that possible?), this will break;
            // until then, we expect each of these to be 2 hex digits for display purposes
            string yearFormatted = year12Value.ToString("X2") + year34Value.ToString("X2");

            return weekFormatted + monthFormatted + yearFormatted;
        }

        ///////////// Tech Acquisition Requirements /////////////
        // For Level 1:
        // Location Stat + Spoil + Fear + Random(0,99) >= 250
        // For Level 2 / Special:
        // Location Stat + Spoil + Fear + Random(0,99) >= 500
        //
        // The "minimum" values help us mathmatically get a percentage for the techs.
        // The random number has 100 equally likely values, 0 to 99, so a base that's
        // n above the minimum succeeds on n of them: an n% chance, capped at 100.
        //
        // We can see use the below numeric logic to help us determine if our math
        // formula output is correct
        // For Level 1:
        // 151 (1%) to 250 (100%) ; below 151 (0%) ; above 250 (100%)
        // For Level 2 / Special:
        // 401 (1%) to 500 (100%) ; below 401 (0%) ; above 500 (100%)
        // 
        public static string CalculateLevel1Percentage(int? spoil, int? fear, int? stat)
        {
            const int level1Minimum = 150;

            if (spoil is not int spoilValue || fear is not int fearValue || stat is not int statValue)
            {
                return NoValue;
            }

            int statBase = spoilValue + fearValue + statValue;

            return Math.Clamp((statBase - level1Minimum), 0, 100).ToString();
        }

        public static string CalculateLevel2Percentage(int? spoil, int? fear, int? stat)
        {
            const int level2Minimum = 400;

            if (spoil is not int spoilValue || fear is not int fearValue || stat is not int statValue)
            {
                return NoValue;
            }

            int statBase = spoilValue + fearValue + statValue;

            return Math.Clamp((statBase - level2Minimum), 0, 100).ToString();
        }

        public static string CalculateSpecialPercentage(int? spoil, int? fear, int? stat)
        {
            return CalculateLevel2Percentage(spoil, fear, stat);
        }
        ////////////////////////////////////////////////////////////

        // The ten tech slots each main breed has, in the order of a row of TechNames.
        private enum TechSlot
        {
            Hit1, Hit2, Heavy1, Heavy2, Wither1, Wither2, Ranged1, Ranged2, Special1, Special2,
        }

        // Each main breed's tech names, one row per main breed in Breed order, and in each
        // row one name per TechSlot, five to a line:
        //   Hit1     Hit2     Heavy1   Heavy2    Wither1
        //   Wither2  Ranged1  Ranged2  Special1  Special2
        // (P) marks a POW tech and (I) an INT one. The special breeds, Breed.Special1 to
        // Breed.Special3, have placeholder rows: the game uses them only as sub breeds.
        //
        // The names are spelled as the game's own English text spells them, except where
        // a comment on the row says otherwise.
        private static readonly string[][] TechNames =
        [
            [   // Dino
                "Whip (P)",          "Steady Whip (P)",  "Bite (P)",         "Bite-Throw (P)",   "Scuff (I)",
                "Deep Scuff (I)",    "Flame (I)",        "Fire Bomb (I)",    "Flame Tackle (P)", "Knee Kick (P)",
            ],
            [   // Golem
                "Belly Claw (P)",    "Claw-Punch (P)",   "Chop (P)",         "Double Chop (P)",  "Punch (P)",
                "Long Punch (P)",    "Quake (I)",        "Large Quake (I)",  "Cyclone (P)",      "Spin Assault (P)",
            ],
            [   // Tiger
                "Tackle (P)",        "Splash (P)",       "One-Two (P)",      "Combination (P)",  "Shock (I)",
                "Deep Shock (I)",    "Ice Bomb (I)",     "Blizzard (I)",     "Roar (I)",         "Stab (P)",
            ],
            [   // Pixie
                "Lightning (I)",     "Shock (I)",        "Psychic Kick (I)", "Tackle (P)",       "Flame (I)",
                "Fire Wall (I)",     "Sonic Blast (I)",  "Fire Ball (I)",    "Kiss (I)",         "HP Recovery (I)",
            ],
            [   // Worm
                "Whip (P)",          "Double Whip (P)",  "Pierce (P)",       "Pierce-Throw (P)", "Razor Bite (P)",
                "Back Drop (P)",     "Poison Spit (I)",  "Poison Smoke (I)", "Splash (P)",       "Kirimomi (P)",
            ],
            [   // Jell
                "Slap (P)",          "Punch (P)",        "Cannon (I)",       "Beam Cannon (I)",  "Fly Swatter (P)",
                "Insecticide (I)",   "Spit (I)",         "Spray (I)",        "Leg Stomp (P)",    "Suffocate (I)",
            ],
            [   // Suezo
                "Teleport (P)",      "Telekinesis (I)",  "Bite (P)",         "Tongue Punch (P)", "Lick (I)",
                "Kiss (I)",          "Telepathy (I)",    "Eye Beam (I)",     "Chow Down (P)",    "Yodel (I)",
            ],
            [   // Hare
                "Head Jab (P)",      "Big Head Jab (P)", "Guru Guru (P)",    "Machine Gun (P)",  "Tomoe Throw (P)",
                "Collar Flip (P)",   "Shriek (I)",       "Deep Shriek (I)",  "Poison Gas (I)",   "Tackle (P)",
            ],
            [   // Gali
                "Flash Bomb (I)",    "Holy Flash (I)",   "Flame (I)",        "Fire Wall (I)",    "Lightning (I)",
                "God Anger (I)",     "Demon Punch (I)",  "Demon Bash (I)",   "Blizzard (P)",     "Evil Tantrum (P)",
            ],
            [   // Monol
                "Sound Wave (I)",    "Screech (I)",      "Probe Attack (P)", "Sting (P)",        "Scratch (P)",
                "Warawara (P)",      "Beam (I)",         "Triple Beam (I)",  "Tackle EX (P)",    "Formation (I)",
            ],
            // The game writes Drill Assault as "DrillAssault", with no space, to fit its
            // 12-character limit for a tech name. The viewer keeps the readable form.
            [   // Naga
                "Stub (P)",          "Pierce (P)",       "Evil Bomb (I)",    "Wicked Bomb (I)",  "Tail Assault (P)",
                "Drill Assault (P)", "Poison Cut (I)",   "Eye Beam (I)",     "Drain (I)",        "Turn Assault (P)",
            ],
            // The game spells Steady Jab "Steady jab". The viewer capitalizes it like
            // every other tech name.
            [   // Plant
                "Hook (P)",          "Steady Hook (P)",  "Steady Jab (P)",   "Combination (P)",  "Toxic Nectar (I)",
                "Toxic Pollen (I)",  "Seed Gun (I)",     "Machine Gun (I)",  "Face Drill (P)",   "Drain (I)",
            ],
            [   // Dragon
                "Tail Assault (P)",  "Tail Hook (P)",    "Slam (I)",         "Body Slam (I)",    "Chomp (P)",
                "Drop Assault (P)",  "Wing Slash (P)",   "Flutter (P)",      "Trample (P)",      "Combination (P)",
            ],
            [   // Magic
                "Steady Kick (P)",   "Flip Kick (P)",    "Combination (P)",  "Psychic Blow (I)", "Tantrum (I)",
                "Diversion (I)",     "Machine Gun (I)",  "Telekinesis (I)",  "Psychic Slam (I)", "Turn Kick (P)",
            ],
            [   // Henger
                "Saber (I)",         "Double Saber (I)", "Kick (P)",         "Double Kick (P)",  "Rocket (P)",
                "Dual Rocket (P)",   "Drill Attack (P)", "Numchuck (P)",     "Final Sword (I)",  "Missile Jab (P)",
            ],
            [   // Nya
                "Flip Kick (P)",     "Jump Kick (P)",    "Claw (P)",         "Steady Claw (P)",  "Lariat (P)",
                "Head Butt (P)",     "Rear Assault (P)", "Beam (I)",         "Wide Up (P)",      "Grab-Throw (P)",
            ],
            [   // Ape
                "Sneeze (P)",        "Blast (P)",        "Grab-Throw (P)",   "Flip Assault (P)", "Boomerang (I)",
                "Banana Bomb (I)",   "Missile (I)",      "Big Missile (I)",  "Flip Throw (P)",   "Magic Banana (I)",
            ],
            [   // Ghost
                "Ambush (I)",        "Skull Ambush (I)", "Sky Gift (I)",     "Sky Gifts (I)",    "Soul Beam (I)",
                "Skull Beam (I)",    "Magic Card (I)",   "Magic Cards (I)",  "Large Punch (P)",  "Combination (P)",
            ],
            [   // Doodle
                "Rattle (I)",        "Large Rattle (I)", "Stomp (P)",        "Slam Stomp (P)",   "Cannon (I)",
                "Big Cannon (I)",    "Stiletto (I)",     "Big Stiletto (I)", "Chicken (P)",      "Chicken Roll (P)",
            ],
            [   // Disk
                "Sword (P)",         "Steady Sword (P)", "Saw (P)",          "Spring Saw (P)",   "Feeler (P)",
                "Feeler Stun (I)",   "Beam (I)",         "Throw (P)",        "Lizard (P)",       "Discus Throw (P)",
            ],
            [   // Special1
                "??? SPECIAL1 ???",  "??? SPECIAL1 ???", "??? SPECIAL1 ???", "??? SPECIAL1 ???", "??? SPECIAL1 ???",
                "??? SPECIAL1 ???",  "??? SPECIAL1 ???", "??? SPECIAL1 ???", "??? SPECIAL1 ???", "??? SPECIAL1 ???",
            ],
            [   // Special2
                "??? SPECIAL2 ???",  "??? SPECIAL2 ???", "??? SPECIAL2 ???", "??? SPECIAL2 ???", "??? SPECIAL2 ???",
                "??? SPECIAL2 ???",  "??? SPECIAL2 ???", "??? SPECIAL2 ???", "??? SPECIAL2 ???", "??? SPECIAL2 ???",
            ],
            [   // Special3
                "??? SPECIAL3 ???",  "??? SPECIAL3 ???", "??? SPECIAL3 ???", "??? SPECIAL3 ???", "??? SPECIAL3 ???",
                "??? SPECIAL3 ???",  "??? SPECIAL3 ???", "??? SPECIAL3 ???", "??? SPECIAL3 ???", "??? SPECIAL3 ???",
            ],
        ];

        // A main breed with no row, such as -1, has no techs to name.
        private static string TechName(int? main, TechSlot slot)
        {
            if (main is not int mainValue)
            {
                return NoValue;
            }

            if (mainValue < 0 || mainValue >= TechNames.Length)
            {
                return "N / A";
            }

            return TechNames[mainValue][(int)slot];
        }

        public static string GetHit1TechName(int? main) => TechName(main, TechSlot.Hit1);
        public static string GetHit2TechName(int? main) => TechName(main, TechSlot.Hit2);
        public static string GetHeavy1TechName(int? main) => TechName(main, TechSlot.Heavy1);
        public static string GetHeavy2TechName(int? main) => TechName(main, TechSlot.Heavy2);
        public static string GetWither1TechName(int? main) => TechName(main, TechSlot.Wither1);
        public static string GetWither2TechName(int? main) => TechName(main, TechSlot.Wither2);
        public static string GetRanged1TechName(int? main) => TechName(main, TechSlot.Ranged1);
        public static string GetRanged2TechName(int? main) => TechName(main, TechSlot.Ranged2);
        public static string GetSpecial1TechName(int? main) => TechName(main, TechSlot.Special1);
        public static string GetSpecial2TechName(int? main) => TechName(main, TechSlot.Special2);

        // Each breed's name, one row per main breed in Breed order, and in each row one
        // name per sub breed, also in Breed order, six to a line:
        //   Dino    Golem   Tiger   Pixie   Worm    Jell
        //   Suezo   Hare    Gali    Monol   Naga    Plant
        //   Dragon  Magic   Henger  Nya     Ape     Ghost
        //   Doodle  Disk    Special1  Special2  Special3
        // "??" marks a main and sub breed pair the game doesn't have. The special breeds
        // (Special1–Special3) have no rows, since the game uses them only as sub breeds.
        //
        // The names are spelled as the game's own English text spells them, with one
        // addition: where the game gives a main breed's Special3 the same name as one of
        // its other special breeds, such as "Bikini" for both, the viewer adds the Special3
        // one's color, such as "Bikini (Red)", so the two can be told apart. The game
        // shows no color.
        private static readonly string[][] BreedNames =
        [
            [   // Dino
                "Dino",      "Anki",       "Lidee",         "Tyrantino",    "Shel",               "Slash",
                "Mustard",   "Spot",       "Goldy",         "Black Rex",    "Grape",              "Aloha",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Geisha",        "Gallop",       "Smiley",
            ],
            [   // Golem
                "Verde",     "Golem",      "Ice Man",       "Dean",         "Magna",              "Poseidon",
                "Titan",     "Maigon",     "Amenho",        "Shadow",       "Marble",             "Echo",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Bikini",        "Mt. Tecmo",    "Bikini (Red)",
            ],
            [   // Tiger
                "Dento",     "Toto",       "Tiger",         "Deton",        "Yakuto",             "Frost",
                "Mono Eye",  "Rover",      "Ballon",        "Velvet",       "Cabalos",            "Leafy",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Gray Wolf",     "White Hound",  "Gold Wolf",
            ],
            [   // Pixie
                "Dixie",     "Vixen",      "Mint",          "Pixie",        "Radar",              "Nymph",
                "Vanity",    "Mopsy",      "Angel",         "Prism",        "Allure",             "Serene",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Bunny",         "Platinum",     "Eve",
            ],
            [   // Worm
                "Gecko",     "Rock Worm",  "Drill",         "Red Worm",     "Worm",               "Tubby",
                "Eye Guy",   "Karone",     "Mask Worm",     "Pull Worm",    "Wing Worm",          "Rainbow",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Tank",          "Express Worm", "Express Worm (Red)",
            ],
            [   // Jell
                "Scales",    "Fencer",     "Icy",           "Pink Jam",     "Jello",              "Jell",
                "Jupiter",   "Clay",       "Gil",           "Lava",         "Papad",              "Kelp",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Stripe",        "Sam",          "Stripe (Red)",
            ],
            [   // Suezo
                "Melon",     "Rocky",      "Horn",          "Pink Eye",     "Fly Eye",            "Toothy",
                "Suezo",     "Woody",      "Orion",         "Bloodshot",    "Noro",               "Ray",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Looker",        "Planet",       "Beamer",
            ],
            [   // Hare
                "Scaler",    "Stoner",     "Pulsar",        "Buster",       "Groucho",            "Blue Fur",
                "Cross Eye", "Hare",       "Prince",        "Evil Hare",    "Amethyst",           "Good Guy",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Sleeves",       "Santa",        "Sleeves (Black)",
            ],
            [   // Gali
                "Lexus",     "Warrior",    "Sapphire",      "Pixel",        "Style",              "Aqua",
                "Omen",      "Galion",     "Gali",          "Gara",         "Shon Mask",          "Color",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Gamer",         "Kuma",         "Milky Way",
            ],
            // Monol / Special3 isn't in the game's monster table, but the game has an
            // encyclopedia entry and a set of techs for it, so the viewer names it.
            [   // Monol
                "Jura Wall", "Obelisk",    "Sponge",        "Ropa",         "Sobo",               "Ice Candy",
                "Sandy",     "Groomy",     "Messiah",       "Monol",        "Asfar",              "New Leaf",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Two Tone",      "Sky",          "Scribble",
            ],
            [   // Naga
                "Stinger",   "Trident",    "Striker",       "Liper",        "Gaia",               "Cutter",
                "Cyclops",   "Edgy",       "Bazula",        "Boxer",        "Naga",               "Jungler",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Cari",          "Anguish",      "Anguish (Gold)",
            ],
            [   // Plant
                "Shrub",     "Rock Bush",  "Iris",          "Allergan",     "Usaba",              "Obor",
                "Hince",     "Spinner",    "Regal",         "Ash",          "Bad Seed",           "Plant",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "Neon",          "Bonsai",       "Neon (White)",
            ],
            [   // Dragon
                "??",        "Armadragon", "??",            "??",           "??",                 "??",
                "??",        "??",         "Gariel",        "Laguna",       "??",                 "??",
                "Dragon",    "??",         "Robo",          "??",           "??",                 "??",
                "??",        "??",         "Apocolis",      "Moo",          "Apocolis (White)",
            ],
            [   // Magic
                "??",        "??",         "??",            "??",           "??",                 "??",
                "Eye Fan",   "??",         "??",            "??",           "Kaduka",             "Kuro",
                "??",        "Magic",      "Gangster",      "??",           "??",                 "??",
                "??",        "??",         "Ardebaren",     "Zombie",       "Jerod",
            ],
            // Henger / Golem should be "Gaia", but the game's own English text mistranslates
            // it as "Gia". The viewer matches what the game shows.
            [   // Henger
                "Omega",     "Gia",        "??",            "??",           "??",                 "??",
                "??",        "??",         "Proto",         "Reformer",     "??",                 "??",
                "??",        "??",         "Henger",        "??",           "??",                 "??",
                "??",        "??",         "Magnet",        "Skeleton",     "Magnet (Red)",
            ],
            [   // Nya
                "??",        "??",         "Lovey",         "Mama Nya",     "??",                 "Nya Mix",
                "??",        "Mimi",       "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "Nya",          "??",                 "??",
                "??",        "??",         "Player",        "Teddy",        "Karaoke",
            ],
            [   // Ape
                "??",        "Stone Ape",  "??",            "??",           "??",                 "??",
                "??",        "George",     "Great Ape",     "??",           "??",                 "Pepe",
                "??",        "??",         "??",            "??",           "Ape",                "??",
                "??",        "??",         "Shades",        "Cutey",        "Hot Foot",
            ],
            [   // Ghost
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "??",           "??",                 "Ghost",
                "??",        "??",         "Mage",          "Komi",         "Mage (White)",
            ],
            [   // Doodle
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "Doodle",    "??",         "Jaques",        "Sketch",       "Disrupt",
            ],
            [   // Disk
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "??",         "??",            "??",           "??",                 "??",
                "??",        "Disk",       "Gooaall!",      "Radial",       "Diskarma",
            ],
        ];

        // A main breed with no row shows "???", and a sub breed past the end of its row "??".
        public static string FormatBreedName(int? main, int? sub)
        {
            if (main is not int mainValue || sub is not int subValue)
            {
                return NoValue;
            }

            if (mainValue < 0 || mainValue >= BreedNames.Length)
            {
                return "???";
            }

            string[] row = BreedNames[mainValue];

            if (subValue < 0 || subValue >= row.Length)
            {
                return "??";
            }

            return row[subValue];
        }
    }
}
