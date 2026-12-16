// The active monster's ten tech chances, one per training location and level, each
// formatted ready to show, such as "42 %", or "---" when a read it needs failed.
//
// The chances are worked out only here, so every view that shows them shows the same
// numbers. The record holds no game data of its own: For works the chances out from what
// ActiveMonsterData read.

namespace AdvancedViewer
{
    internal record class TechChances
    {
        public required string AltaVista1 { get; init; }
        public required string AltaVista2 { get; init; }
        public required string Salem { get; init; }
        public required string Reno { get; init; }
        public required string Tonga1 { get; init; }
        public required string Tonga2 { get; init; }
        public required string Hartville1 { get; init; }
        public required string Hartville2 { get; init; }
        public required string Barees1 { get; init; }
        public required string Barees2 { get; init; }

        // Each location trains one stat. Salem and Reno teach only special techs.
        public static TechChances For(ActiveMonsterData monster)
        {
            return new TechChances
            {
                AltaVista1 = Level1(monster, monster.Life),
                AltaVista2 = Level2(monster, monster.Life),
                Salem = Special(monster, monster.Power),
                Reno = Special(monster, monster.Defense),
                Tonga1 = Level1(monster, monster.Skill),
                Tonga2 = Level2(monster, monster.Skill),
                Hartville1 = Level1(monster, monster.Speed),
                Hartville2 = Level2(monster, monster.Speed),
                Barees1 = Level1(monster, monster.Intelligence),
                Barees2 = Level2(monster, monster.Intelligence),
            };
        }

        private static string Level1(ActiveMonsterData monster, int? stat) =>
            MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(monster.Spoil, monster.Fear, stat));

        private static string Level2(ActiveMonsterData monster, int? stat) =>
            MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(monster.Spoil, monster.Fear, stat));

        private static string Special(ActiveMonsterData monster, int? stat) =>
            MRUtilities.FormatPercentage(MRUtilities.CalculateSpecialPercentage(monster.Spoil, monster.Fear, stat));
    }
}
