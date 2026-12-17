// The Training Calculator: a window of its own that shows the active monster's tech chance at
// each training location and level, beside the name of the tech each one teaches. It has no
// timer of its own: it redraws at once whenever it's handed the active monster's data.

namespace AdvancedViewer
{
    internal partial class TrainingCalculator : Form
    {
        // The icon comes in from outside, so the viewer embeds only one copy of it.
        public TrainingCalculator(Rectangle mainWindow, Rectangle workingArea, Icon? icon)
        {
            InitializeComponent();

            Icon = icon;

            // this prevents the tbAltaVista1 control from being selected on startup
            this.ActiveControl = labAltaVista;

            // Size already includes the font scaling InitializeComponent applies. On a screen
            // whose DPI differs from the primary screen's, Windows rescales the window once
            // it's shown, so there the placement can be a little off.
            this.StartPosition = FormStartPosition.Manual;
            this.Location = OpeningLocation(mainWindow, Size, workingArea);

            // An empty monster's fields are all null, so it shows "---" everywhere until
            // the main window's first update.
            UpdateActiveMonster(new ActiveMonsterData());
        }

        // Where the window opens, so that a main window low on the screen doesn't push it off
        // the bottom: just below the main window if it fits within the working area (the
        // screen minus the taskbar), otherwise just above it, otherwise as far down as it fits.
        // Its left edge lines up with the main window's.
        internal static Point OpeningLocation(Rectangle mainWindow, Size calculatorSize, Rectangle workingArea)
        {
            int below = mainWindow.Bottom;
            int above = mainWindow.Top - calculatorSize.Height;

            int top;
            if (below + calculatorSize.Height <= workingArea.Bottom)
            {
                top = below;
            }
            else if (above >= workingArea.Top)
            {
                top = above;
            }
            else
            {
                top = workingArea.Bottom - calculatorSize.Height;
            }
            return new Point(mainWindow.Left, top);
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
