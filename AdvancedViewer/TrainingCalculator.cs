namespace AdvancedViewer
{
    internal partial class TrainingCalculator : Form
    {
        // -------------------------------------------------------------------------------

        // monster data: all null, so all "---", until the main window's first update
        private ActiveMonsterData _monster = new();

        // controls
        private System.Windows.Forms.Timer updateTimer;

        // -------------------------------------------------------------------------------

        public TrainingCalculator(Point startHere)
        {
            InitializeComponent();

            // this prevents the tbAltaVista1 control from being selected on startup
            this.ActiveControl = labAltaVista;

            // Start this window at the bottom of the original viewer
            this.StartPosition = FormStartPosition.Manual;
            this.Location = startHere;

            // TODO: maybe integrate tool tips at some point later?

            CalculateTrainingTechPercentages();

            updateTimer = new System.Windows.Forms.Timer();
            updateTimer.Interval = 1000; // 1s ; limit re-calculations to save CPU
            updateTimer.Tick += new EventHandler(updateTimer_Tick);

            updateTimer.Start();
        }

        // Used by MonsterDataDisplay 250ms update tick function
        public void UpdateActiveMonster(ActiveMonsterData monster)
        {
            _monster = monster;
        }

        // Use this function for the 1 second update tick function
        private void CalculateTrainingTechPercentages()
        {
            tbAltaVista1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(_monster.Spoil, _monster.Fear, _monster.Life));
            tbAltaVista2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(_monster.Spoil, _monster.Fear, _monster.Life));
            tbSalem.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateSpecialPercentage(_monster.Spoil, _monster.Fear, _monster.Power));
            tbReno.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateSpecialPercentage(_monster.Spoil, _monster.Fear, _monster.Defense));
            tbTonga1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(_monster.Spoil, _monster.Fear, _monster.Skill));
            tbTonga2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(_monster.Spoil, _monster.Fear, _monster.Skill));
            tbHartville1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(_monster.Spoil, _monster.Fear, _monster.Speed));
            tbHartville2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(_monster.Spoil, _monster.Fear, _monster.Speed));
            tbBarees1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(_monster.Spoil, _monster.Fear, _monster.Intelligence));
            tbBarees2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(_monster.Spoil, _monster.Fear, _monster.Intelligence));

            labHeavy1TechName.Text = MRUtilities.GetHeavy1TechName(_monster.MainBreed);
            labHit1TechName.Text = MRUtilities.GetHit1TechName(_monster.MainBreed);
            labRanged1TechName.Text = MRUtilities.GetRanged1TechName(_monster.MainBreed);
            labWither1TechName.Text = MRUtilities.GetWither1TechName(_monster.MainBreed);

            labHeavy2TechName.Text = MRUtilities.GetHeavy2TechName(_monster.MainBreed);
            labSpecial1TechName.Text = MRUtilities.GetSpecial1TechName(_monster.MainBreed);
            labSpecial2TechName.Text = MRUtilities.GetSpecial2TechName(_monster.MainBreed);
            labHit2TechName.Text = MRUtilities.GetHit2TechName(_monster.MainBreed);
            labRanged2TechName.Text = MRUtilities.GetRanged2TechName(_monster.MainBreed);
            labWither2TechName.Text = MRUtilities.GetWither2TechName(_monster.MainBreed);
        }

        private void updateTimer_Tick(object? sender, EventArgs e)
        {
            CalculateTrainingTechPercentages();
        }
    }
}
