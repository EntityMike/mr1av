// The main window. It looks for the running game once a second, and while it's found shows the
// active monster's stats, hidden stats, and breed, the player's money, and the game's date,
// updating four times a second. A field whose read failed shows "---". While the game isn't
// found, the game state box says so, every other field shows "---", and the Training button
// is turned off.
//
// The embedded training panel, which a checkbox shows or hides, gives the active monster's
// tech chances. The Training button opens the Training Calculator and keeps it updated, the
// "?" button opens the About box, and the update notice shows when a newer release is out.

namespace AdvancedViewer
{
    internal partial class MonsterDataDisplay : Form
    {
        // -------------------------------------------------------------------------------

        // form controls
        System.Windows.Forms.Timer processScanTimer;
        System.Windows.Forms.Timer updateTimer;
        ToolTip tips;
        List<Control> moveTheseControls = new List<Control>();

        // true once BlankAllData has blanked every field, until the next update shows data
        bool dataBlanked = false;

        // our classes
        readonly IGameMemory _gameMemory;
        readonly GameReader _gameReader;

        public TrainingCalculator? _tCalc;

        // -------------------------------------------------------------------------------

        public MonsterDataDisplay(IGameMemory gameMemory)
        {
            _gameMemory = gameMemory;
            _gameReader = new GameReader(gameMemory);

            InitializeComponent();

            Text = ToolDetails.NameAndVersion;

            // this prevents the tbMonLif control from being selected on startup
            this.ActiveControl = labMonStatTotal;

            // has to be called after InitializeComponent()
            InitializeMyControlCollection();

            tips = new ToolTip();
            SetAllToolTips();

            processScanTimer = new System.Windows.Forms.Timer();
            processScanTimer.Interval = 1000; // 1s ; how long "Detected" can take after the game starts
            processScanTimer.Tick += new EventHandler(processScanTimer_Tick);

            updateTimer = new System.Windows.Forms.Timer();
            updateTimer.Interval = 250; // 250ms ; not as often but fast enough to show "instantly"
            updateTimer.Tick += new EventHandler(updateTimer_Tick);

            processScanTimer.Start();
        }

        // keep track of a subset of controls that can move around later if the user wants to
        private void InitializeMyControlCollection()
        {
            // this list helps us move around these controls a lot easier
            moveTheseControls.Add(this.labMonSpoil);
            moveTheseControls.Add(this.tbMonSpoil);
            moveTheseControls.Add(this.labMonFear);
            moveTheseControls.Add(this.tbMonFear);
            moveTheseControls.Add(this.labMonLoyal);
            moveTheseControls.Add(this.tbMonLoyal);
            moveTheseControls.Add(this.labMonStress);
            moveTheseControls.Add(this.tbMonStress);
            moveTheseControls.Add(this.labMonFatig);
            moveTheseControls.Add(this.tbMonFatig);
            moveTheseControls.Add(this.labMonLifeInd);
            moveTheseControls.Add(this.tbMonLifeInd);
            moveTheseControls.Add(this.labMonLifeSpan);
            moveTheseControls.Add(this.tbMonLifeSpan);
        }

        private void BlankAllData()
        {
            // skip the loop if nothing has been shown since the last blanking. A field
            // showing "---" can't tell us that, since a failed read shows "---" too.
            if (!dataBlanked)
            {
                dataBlanked = true;

                // deal with all the text boxes
                foreach (Control c in this.Controls)
                {
                    // leave the game state text box alone
                    if (c is TextBox && c != tbGameState)
                    {
                        c.Text = "---";
                    }
                }

                // this.Controls doesn't include the controls inside the embedded training panel
                foreach (TextBox percentage in gbEmbeddedTraining.Controls.OfType<TextBox>())
                {
                    percentage.Text = "---";
                }

                // deal with other controls
                labMonStatTotal.Text = "---";
                tbMonLifeInd.BackColor = SystemColors.Control;
            }
        }

        private void SetAllToolTips()
        {
            string tooltip;

            // info tooltips
            tooltip = "= Will Rate";
            tips.SetToolTip(labMonGutsRate, tooltip);
            tips.SetToolTip(tbMonGutsRate, tooltip);
            tooltip = MRUtilities.LifeIndexTooltip();
            tips.SetToolTip(labMonLifeInd, tooltip);
            tips.SetToolTip(tbMonLifeInd, tooltip);

            // show the tooltips even while the window isn't the active one, such as while playing
            tips.ShowAlways = true;
        }
        
        private async void MonsterDataDisplay_Load(object sender, EventArgs e)
        {
            // the timer's first tick is a second away, so look now in case the game is already running
            LookForGame();

            // Once per start. The window works at once, and the notice shows only when the
            // answer comes, so a slow or missing answer changes nothing. Task.Run keeps the
            // request's setup, such as finding a proxy, off the UI thread too. Whatever the check
            // doesn't expect isn't caught here, so it surfaces in WinForms' error dialog.
            Version? newer = await Task.Run(() => UpdateCheck.FindNewerReleaseAsync(ToolDetails.Version));
            if (newer == null || IsDisposed)
            {
                return;
            }

            ShowUpdateNotice(newer);
        }

        // Kept apart from the check, so the notice can show without the network.
        internal void ShowUpdateNotice(Version newer)
        {
            // The whole text is the link: a bigger target, with nothing in it that reads as plain
            // text. It sits in space that's empty whether the embedded training panel is shown or
            // hidden, so it never moves and the window keeps its size.
            lnkUpdateNotice.Text = "Version " + newer + " is out: download";
            lnkUpdateNotice.LinkArea = new LinkArea(0, lnkUpdateNotice.Text.Length);
            lnkUpdateNotice.Visible = true;
        }

        // The notice stays after a click, in case the player closes the page before downloading.
        private void lnkUpdateNotice_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            WebLink.Open(UpdateCheck.LatestReleasePageUrl);
        }

        private void processScanTimer_Tick(object? sender, EventArgs e)
        {
            LookForGame();
        }

        private void updateTimer_Tick(object? sender, EventArgs e)
        {
            ReadGame();
        }

        // One scan for the game, kept apart from its timer so it can run without a message loop.
        internal void LookForGame()
        {
            if (!_gameMemory.FindGame())
            {
                // nothing running yet, blank out the data
                updateTimer.Stop();
                tbGameState.Text = "Not Detected";
                BlankAllData();
                if (_tCalc != null)
                {
                    _tCalc.Close();
                    _tCalc = null;
                }
                butTraining.Enabled = false;
            }
            else
            {
                // we can see it running, now fill in the data
                tbGameState.Text = "Detected; Running";
                updateTimer.Start();
                butTraining.Enabled = true;
            }
        }

        // One read of the game, shown in every field. Kept apart from its timer, as LookForGame is.
        internal void ReadGame()
        {
            // ------ Update all data variables ------

            ActiveMonsterData monster = _gameReader.ReadActiveMonster();
            GameData game = _gameReader.ReadGame();
            dataBlanked = false;

            // ------ Update all text displays ------

            tbMonLif.Text = MRUtilities.FormatValue(monster.Life);
            tbMonPow.Text = MRUtilities.FormatValue(monster.Power);
            tbMonDef.Text = MRUtilities.FormatValue(monster.Defense);
            tbMonSki.Text = MRUtilities.FormatValue(monster.Skill);
            tbMonSpd.Text = MRUtilities.FormatValue(monster.Speed);
            tbMonInt.Text = MRUtilities.FormatValue(monster.Intelligence);
            // the sum of int?s is null if any stat's read failed
            labMonStatTotal.Text = MRUtilities.FormatValue(monster.Life + monster.Power + monster.Defense +
                                                           monster.Skill + monster.Speed + monster.Intelligence);

            tbMonLifeSpan.Text = MRUtilities.FormatLifeSpan(monster.LifeSpan);
            tbMonAge.Text = MRUtilities.FormatAge(monster.Age);
            tbMonStress.Text = MRUtilities.FormatValue(monster.Stress);
            tbMonFatig.Text = MRUtilities.FormatValue(monster.Fatigue);
            tbMonLifeInd.Text = MRUtilities.CalculateLifeIndex(monster.Stress, monster.Fatigue, out Color lifeIndexColorCode);
            tbMonLifeInd.BackColor = lifeIndexColorCode;
            tbMonSpoil.Text = MRUtilities.FormatValue(monster.Spoil);
            tbMonFear.Text = MRUtilities.FormatValue(monster.Fear);
            tbMonLoyal.Text = MRUtilities.CalculateLoyalty(monster.Spoil, monster.Fear);
            tbMonSrs.Text = MRUtilities.FormatValue(monster.Seriousness);
            tbMonPot.Text = MRUtilities.FormatValue(monster.Potential);
            tbMonGutsRate.Text = MRUtilities.FormatValue(monster.GutsRate);
            tbMonBreed.Text = MRUtilities.FormatBreed(monster.MainBreed, monster.SubBreed);
            tbBreedName.Text = MRUtilities.FormatBreedName(monster.MainBreed, monster.SubBreed);

            tbPlaMoney.Text = MRUtilities.FormatPlayerMoney(game.Money);
            tbGameDate.Text = MRUtilities.FormatGameDate(game.Week, game.Month, game.Year12, game.Year34);

            // The embedded training panel updates even while hidden, so it's current the
            // moment it's shown again.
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

            if (_tCalc != null)
            {
                _tCalc.UpdateActiveMonster(monster);
            }
        }

        private void butTraining_Click(object sender, EventArgs e)
        {
            if (_tCalc == null)
            {
                _tCalc = new TrainingCalculator(Bounds, Screen.FromControl(this).WorkingArea, Icon);
                _tCalc.FormClosing += trainingCalcFormClose;
                _tCalc.Show();
            }
            else
            {
                // It may be minimized or behind another window, such as the game's.
                if (_tCalc.WindowState == FormWindowState.Minimized)
                {
                    _tCalc.WindowState = FormWindowState.Normal;
                }
                _tCalc.Activate();
            }
        }

        // Modal, so the main window can't be used until it's closed. Its timers keep ticking
        // behind it, so its values keep updating.
        private void butAbout_Click(object sender, EventArgs e)
        {
            using var aboutBox = new AboutBox();
            aboutBox.ShowDialog(this);
        }

        // The timers stop first, so no later tick can attach to the game again.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            processScanTimer.Stop();
            updateTimer.Stop();
            _gameMemory.Dispose();
            base.OnFormClosed(e);
        }

        // form close callbacks
        public void trainingCalcFormClose(object? sender, FormClosingEventArgs e)
        {
            _tCalc = null;
        }

        private void cbEmbedTraining_CheckedChanged(object sender, EventArgs e)
        {
            // 170 px was determined by experimentation at 100% display scaling, where
            // the form's font is 7 px wide (AutoScaleDimensions in the Designer file).
            // With AutoScaleMode.Font, WinForms scales every control by how much wider
            // the font is now, including after a move to a monitor with different
            // scaling. Scale the shift by that same factor so the controls beside the
            // embedded training panel line up. The plain DPI ratio doesn't match it:
            // at 150% the font is 10 px wide, a factor of 1.43, not 1.5.
            const float designFontWidth = 7f;
            int offset = (int)Math.Round(170 * CurrentAutoScaleDimensions.Width / designFontWidth);

            // logic based on the state of the check box
            if (!cbEmbedTraining.Checked)
            {
                // move stuff to the left
                offset *= -1;
                // and make embedded training invisible
                gbEmbeddedTraining.Visible = false;
            }
            else
            {
                // move stuff to the right, which is the default
                // and make embedded training visible
                gbEmbeddedTraining.Visible = true;
            }

            // move the subset of controls as needed
            foreach (Control c in moveTheseControls)
            {
                c.Location = new System.Drawing.Point((c.Location.X + offset), c.Location.Y);
            }
        }
    }
}