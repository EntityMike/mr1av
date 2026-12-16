// Reads the game's data through an IGameMemory and hands the viewer two immutable
// records per tick: the active monster's data and the game's data.
//
// This class owns the address map: each field's offset from the game's module base
// and its size. One-byte fields are unsigned; two-byte fields are signed, as they
// always were in the viewer.
//
// A field is null when its read failed, so the viewer can show "---" for it rather
// than a wrong value.

namespace AdvancedViewer
{
    internal record class ActiveMonsterData
    {
        // the six stats
        public int? Life { get; init; }
        public int? Power { get; init; }
        public int? Defense { get; init; }
        public int? Skill { get; init; }
        public int? Speed { get; init; }
        public int? Intelligence { get; init; }

        // NOTE: Fenrick says the LifeSpan # is remaining LifeSpan
        public int? LifeSpan { get; init; }
        public int? Age { get; init; }
        public int? Fatigue { get; init; }
        public int? Stress { get; init; }
        public int? Spoil { get; init; }
        public int? Fear { get; init; }
        public int? Seriousness { get; init; }
        public int? Potential { get; init; }
        public int? GutsRate { get; init; }
        public int? MainBreed { get; init; }
        public int? SubBreed { get; init; }

        // Worked out from the fields above on each call, not read from memory.
        public TechChances TechChances => TechChances.For(this);
    }

    internal record class GameData
    {
        public int? Money { get; init; }
        public int? Week { get; init; }
        public int? Month { get; init; }
        public int? Year12 { get; init; }    // year: first 2 digits
        public int? Year34 { get; init; }    // year: last 2 digits
    }

    internal class GameReader(IGameMemory memory)
    {
    #region MEMORY ADDRESS OFFSETS
        // monster stat address offsets
        const int MON_LIF_ADDR_OFFSET         = 0x0032A1E6;
        const int MON_POW_ADDR_OFFSET         = 0x0032A1EA;
        const int MON_DEF_ADDR_OFFSET         = 0x0032A1EC;
        const int MON_SKI_ADDR_OFFSET         = 0x0032A1EE;
        const int MON_SPD_ADDR_OFFSET         = 0x0032A1F2;
        const int MON_INT_ADDR_OFFSET         = 0x0032A1F4;

        // monster misc data address offsets
        // TODO: monster stat gains?
        // TODO: monster name?
        const int MON_LIFESPAN_ADDR_OFFSET    = 0x0032C37C;
        const int MON_AGE_ADDR_OFFSET         = 0x0032C370;
        const int MON_FATIGUE_ADDR_OFFSET     = 0x0032A1D3;
        const int MON_STRESS_ADDR_OFFSET      = 0x0032A1D9;
        const int MON_SPOIL_ADDR_OFFSET       = 0x0032A1D7;
        const int MON_FEAR_ADDR_OFFSET        = 0x0032A1D8;
        //const int MON_SERIOUSNESS_ADDR_OFFSET = 0x0032C468; // determined not to be seriousness
        const int MON_SERIOUSNESS_ADDR_OFFSET = 0x0032C357;
        const int MON_POTENTIAL_ADDR_OFFSET   = 0x0032C46A;
        // TODO: fame?
        const int MON_GUTS_ADDR_OFFSET        = 0x0032A1F0;  // guts rate
        const int MON_MAIN_ADDR_OFFSET        = 0x0032A1FC;  // main breed
        const int MON_SUB_ADDR_OFFSET         = 0x0032A1FE;  // sub breed
        // TODO: gold peach (found)?

        // player/game data address offsets
        // TODO: player name?
        const int PLA_MONEY_ADDR_OFFSET       = 0x0032C528;
        const int GAME_WEEK_ADDR_OFFSET       = 0x0032C508;
        const int GAME_MONTH_ADDR_OFFSET      = 0x0032C50C;
        const int GAME_YEAR34_ADDR_OFFSET     = 0x0032C510;  // year: last 2 digits
        const int GAME_YEAR12_ADDR_OFFSET     = 0x0032C514;  // year: first 2 digits
    #endregion // MEMORY ADDRESS OFFSETS

        public ActiveMonsterData ReadActiveMonster()
        {
            return new ActiveMonsterData
            {
                Life = ReadInt16(MON_LIF_ADDR_OFFSET),
                Power = ReadInt16(MON_POW_ADDR_OFFSET),
                Defense = ReadInt16(MON_DEF_ADDR_OFFSET),
                Skill = ReadInt16(MON_SKI_ADDR_OFFSET),
                Speed = ReadInt16(MON_SPD_ADDR_OFFSET),
                Intelligence = ReadInt16(MON_INT_ADDR_OFFSET),

                LifeSpan = ReadInt16(MON_LIFESPAN_ADDR_OFFSET),
                Age = ReadInt16(MON_AGE_ADDR_OFFSET),
                Fatigue = ReadByte(MON_FATIGUE_ADDR_OFFSET),
                Stress = ReadByte(MON_STRESS_ADDR_OFFSET),
                Spoil = ReadByte(MON_SPOIL_ADDR_OFFSET),
                Fear = ReadByte(MON_FEAR_ADDR_OFFSET),
                Seriousness = ReadByte(MON_SERIOUSNESS_ADDR_OFFSET),
                Potential = ReadInt16(MON_POTENTIAL_ADDR_OFFSET),
                GutsRate = ReadByte(MON_GUTS_ADDR_OFFSET),
                MainBreed = ReadByte(MON_MAIN_ADDR_OFFSET),
                SubBreed = ReadByte(MON_SUB_ADDR_OFFSET),
            };
        }

        public GameData ReadGame()
        {
            return new GameData
            {
                Money = ReadInt32(PLA_MONEY_ADDR_OFFSET),
                Week = ReadByte(GAME_WEEK_ADDR_OFFSET),
                Month = ReadByte(GAME_MONTH_ADDR_OFFSET),
                Year12 = ReadByte(GAME_YEAR12_ADDR_OFFSET),
                Year34 = ReadByte(GAME_YEAR34_ADDR_OFFSET),
            };
        }

        // Each returns null if its read failed.

        private int? ReadByte(int offset)
        {
            return memory.Read(offset, 1)?[0];
        }

        private int? ReadInt16(int offset)
        {
            byte[]? bytes = memory.Read(offset, 2);
            return bytes == null ? null : BitConverter.ToInt16(bytes);
        }

        private int? ReadInt32(int offset)
        {
            byte[]? bytes = memory.Read(offset, 4);
            return bytes == null ? null : BitConverter.ToInt32(bytes);
        }
    }
}
