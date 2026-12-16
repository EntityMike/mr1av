namespace AdvancedViewer
{
    internal partial class TrainingCalculator : Form
    {
        // The icon comes in from outside, so the viewer embeds only one copy of it.
        public TrainingCalculator(Point startHere, Icon? icon)
        {
            InitializeComponent();

            Icon = icon;

            // this prevents the tbAltaVista1 control from being selected on startup
            this.ActiveControl = labAltaVista;

            // Start this window at the bottom of the original viewer
            this.StartPosition = FormStartPosition.Manual;
            this.Location = startHere;

            // An empty monster's fields are all null, so it shows "---" everywhere until
            // the main window's first update.
            UpdateActiveMonster(new ActiveMonsterData());
        }

        // Redraws the window at once.
        public void UpdateActiveMonster(ActiveMonsterData monster)
        {
            TechChances chances = monster.TechChances;
            tbAltaVista1.Text = chances.AltaVista1;
            tbAltaVista2.Text = chances.AltaVista2;
            tbSalem.Text = chances.Salem;
            tbReno.Text = chances.Reno;
            tbTonga1.Text = chances.Tonga1;
            tbTonga2.Text = chances.Tonga2;
            tbHartville1.Text = chances.Hartville1;
            tbHartville2.Text = chances.Hartville2;
            tbBarees1.Text = chances.Barees1;
            tbBarees2.Text = chances.Barees2;

            labHeavy1TechName.Text = MRUtilities.GetHeavy1TechName(monster.MainBreed);
            labHit1TechName.Text = MRUtilities.GetHit1TechName(monster.MainBreed);
            labRanged1TechName.Text = MRUtilities.GetRanged1TechName(monster.MainBreed);
            labWither1TechName.Text = MRUtilities.GetWither1TechName(monster.MainBreed);

            labHeavy2TechName.Text = MRUtilities.GetHeavy2TechName(monster.MainBreed);
            labSpecial1TechName.Text = MRUtilities.GetSpecial1TechName(monster.MainBreed);
            labSpecial2TechName.Text = MRUtilities.GetSpecial2TechName(monster.MainBreed);
            labHit2TechName.Text = MRUtilities.GetHit2TechName(monster.MainBreed);
            labRanged2TechName.Text = MRUtilities.GetRanged2TechName(monster.MainBreed);
            labWither2TechName.Text = MRUtilities.GetWither2TechName(monster.MainBreed);
        }
    }
}
