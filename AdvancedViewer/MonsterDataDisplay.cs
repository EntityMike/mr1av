using Octokit; // for GitHub version checking

namespace AdvancedViewer
{
    internal partial class MonsterDataDisplay : Form
    {
        // -------------------------------------------------------------------------------

        // form controls
        System.Windows.Forms.Timer processScanTimer;
        System.Windows.Forms.Timer updateTimer;
        System.Windows.Forms.Timer versionWarningBlinkTimer;
        ToolTip tips;
        List<Control> moveTheseControls = new List<Control>();

        // a counter used to limit CPU of embedded training calculations.
        // setting this to 3 allows an immediate data update on tick #1.
        int tickCounter = 3;

        // true once BlankAllData has blanked every field, until the next update shows data
        bool dataBlanked = false;

        // our classes
        readonly IGameMemory _gameMemory;
        readonly GameReader _gameReader;

        public TrainingCalculator? _tCalc;

        // versioning
        string ViewerVersionID = "1.3.0";

        // -------------------------------------------------------------------------------

        public MonsterDataDisplay(IGameMemory gameMemory)
        {
            _gameMemory = gameMemory;
            _gameReader = new GameReader(gameMemory);

            InitializeComponent();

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

            versionWarningBlinkTimer = new System.Windows.Forms.Timer();
            versionWarningBlinkTimer.Interval = 1000; // 1s
            versionWarningBlinkTimer.Tick += new EventHandler(versionWarningBlinkTimer_Tick);

            processScanTimer.Start();
        }

        // keep track of a subset of controls that can move around later if the user wants to
        private void InitializeMyControlCollection()
        {
            // this list helps us move around these controls a lot easier
            moveTheseControls.Add(this.label7);
            moveTheseControls.Add(this.tbMonSpoil);
            moveTheseControls.Add(this.label8);
            moveTheseControls.Add(this.tbMonFear);
            moveTheseControls.Add(this.label9);
            moveTheseControls.Add(this.tbMonLoyal);
            moveTheseControls.Add(this.label10);
            moveTheseControls.Add(this.tbMonStress);
            moveTheseControls.Add(this.label11);
            moveTheseControls.Add(this.tbMonFatig);
            moveTheseControls.Add(this.label12);
            moveTheseControls.Add(this.tbMonLifeInd);
            moveTheseControls.Add(this.label20);
            moveTheseControls.Add(this.tbMonLifeSpan);
        }

        // Pillaged from MR2AV (Thanks Lexichu)
        private async Task CheckGitHubNewerVersion()
        {
            // Get all releases from GitHub
            // Source: https://octokitnet.readthedocs.io/en/latest/getting-started/
            GitHubClient client = new GitHubClient(new ProductHeaderValue("mr1av"));
            IReadOnlyList<Release> releases = await client.Repository.Release.GetAll("EntityMike", "mr1av");

            // Setup the versions
            Version latestGitHubVersion = new Version(releases[0].TagName);
            Version localVersion = new Version(ViewerVersionID);

            // Compare the Versions
            // Source: https://stackoverflow.com/questions/7568147/compare-version-numbers-without-using-split-function
            int versionComparison = localVersion.CompareTo(latestGitHubVersion);
            
            if (versionComparison < 0) // verison outdated; new version available
            {
                pbWarningIcon.Visible = true;
                versionWarningBlinkTimer.Start();
            }
            else if (versionComparison > 0) // how are you on a newer version? (maybe a dev?)
            {}
            else // version is current
            {
                pbWarningIcon.Visible = false;
            }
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
            tips.SetToolTip(label25, tooltip);
            tips.SetToolTip(tbMonGutsRate, tooltip);
            tooltip = "LI chart: " + "\n" +     // change this if CalculateLifeIndex() changes
                      "LI = 0 - 3:    0 weeks" + "\n" +
                      "LI = 4 - 5:   -1 week" + "\n" +
                      "LI = 6 - 7:   -2 weeks" + "\n" +
                      "LI = 8 - 9:   -3 weeks" + "\n" +
                      "LI = 10 - 11: -4 weeks" + "\n" +
                      "LI = 12 - 13: -5 weeks" + "\n" +
                      "LI = 14 - 15: -6 weeks";
            tips.SetToolTip(label12, tooltip);
            tips.SetToolTip(tbMonLifeInd, tooltip);

            // todo tooltips
            tooltip = "TODO";
            tips.SetToolTip(label14, tooltip);
            tips.SetToolTip(tbMonLifGain, tooltip);
            tips.SetToolTip(tbMonPowGain, tooltip);
            tips.SetToolTip(tbMonDefGain, tooltip);
            tips.SetToolTip(tbMonSkiGain, tooltip);
            tips.SetToolTip(tbMonSpdGain, tooltip);
            tips.SetToolTip(tbMonIntGain, tooltip);
            tips.SetToolTip(label17, tooltip);
            tips.SetToolTip(tbMonName, tooltip);
            tips.SetToolTip(label22, tooltip);
            tips.SetToolTip(tbPlaName, tooltip);
            tips.SetToolTip(label26, tooltip);
            tips.SetToolTip(tbMonFame, tooltip);

            // version tooltip
            tooltip = "New version available! Click here!";
            tips.SetToolTip(pbWarningIcon, tooltip);
            tips.ShowAlways = true;

            // TODO: add tips for other terms as needed
        }
        
        private async void MonsterDataDisplay_Load(object sender, EventArgs e)
        {
            // add version to the form title
            this.Text += ViewerVersionID.ToString();

            // the timer's first tick is a second away, so look now in case the game is already running
            processScanTimer_Tick(this, EventArgs.Empty);

            Task verisonCheck = CheckGitHubNewerVersion();

            // TODO: perform any other boot checks here

            try
            {
                await verisonCheck;
            }
            catch // catch everything
            {
                // since we can't verify the version, ignore the icon
                pbWarningIcon.Visible = false;
            }
        }

        private void processScanTimer_Tick(object? sender, EventArgs e)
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

        private void updateTimer_Tick(object? sender, EventArgs e)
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

            if (_tCalc != null)
            {
                _tCalc.UpdateActiveMonster(monster);
            }

            // attempt to lower CPU load to 1Hz for these calculations, like the _tCalc form does
            tickCounter++;
            if (gbEmbeddedTraining.Visible && tickCounter == 4)
            {
                tbAltaVista1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(monster.Spoil, monster.Fear, monster.Life));
                tbAltaVista2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(monster.Spoil, monster.Fear, monster.Life));
                tbSalem.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateSpecialPercentage(monster.Spoil, monster.Fear, monster.Power));
                tbReno.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateSpecialPercentage(monster.Spoil, monster.Fear, monster.Defense));
                tbTonga1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(monster.Spoil, monster.Fear, monster.Skill));
                tbTonga2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(monster.Spoil, monster.Fear, monster.Skill));
                tbHartville1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(monster.Spoil, monster.Fear, monster.Speed));
                tbHartville2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(monster.Spoil, monster.Fear, monster.Speed));
                tbBarees1.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel1Percentage(monster.Spoil, monster.Fear, monster.Intelligence));
                tbBarees2.Text = MRUtilities.FormatPercentage(MRUtilities.CalculateLevel2Percentage(monster.Spoil, monster.Fear, monster.Intelligence));
                tickCounter = 0;
            }
        }

        private void butTraining_Click(object sender, EventArgs e)
        {
            if (_tCalc == null)
            {
                // TODO: We CAN make this more complicated if we want, and take into account the display size
                // to make sure it does not appear off-screen if this window is too far down ... but meh?
                _tCalc = new TrainingCalculator(new Point(this.Location.X, (this.Location.Y + this.Height)));
                _tCalc.FormClosing += trainingCalcFormClose;
                _tCalc.Show();
            }
        }

        private void versionWarningBlinkTimer_Tick(object? sender, EventArgs e)
        {
            if (pbWarningIcon.BackColor == SystemColors.Control)
            {
                pbWarningIcon.BackColor = Color.OrangeRed;
            }
            else // == Color.OrangeRed
            {
                pbWarningIcon.BackColor = SystemColors.Control;
            }
        }

        private void pbWarningIcon_Click(object sender, EventArgs e)
        {
            MessageBox.Show(@"You are currently on an outdated build of MR1AV.
                              Please visit https://github.com/EntityMike/mr1av/releases/",
                             "MR1AV Version Notice", 
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);

            versionWarningBlinkTimer.Stop();
            pbWarningIcon.BackColor = SystemColors.Control;
        }

        private void butAbout_Click(object sender, EventArgs e)
        {
            string displayText = "Author:  Soken (https://github.com/EntityMike/mr1av)" + "\n\n" +
                                  "Game:    Monster Rancher 1 DX" + "\n\n" +
                                  "Support: https://discord.gg/dfdvXxFHBz (MR discord)" + "\n\n" +
                                  "Thanks:  Koei Tecmo for releasing MR1+2 DX!" + "\n" +
                                  "         Fenrick for help with alpha testing" + "\n" +
                                  "         (https://LegendCup.com)" + "\n" +
                                  "         Lexichu for making MR2AV (which inspired this)" + "\n" +
                                  "         The MR community for being awesome" + "\n" +
                                  "         My wife and kids: I love you!" + "\n\n" +
                                  "Disclaimers: This is a fan project. This project is not funded," + "\n" +
                                  "         supported, or produced by Koei Tecmo Games Co. LTD or" + "\n" +
                                  "         related companies. All images and sounds related to" + "\n" +
                                  "         Monster Rancher are property of Tecmo, inc. I, nor" + "\n" +
                                  "         anyone else related to this project, do not claim to" + "\n" +
                                  "         own any of these properties, images, graphics, or" + "\n" +
                                  "         sounds." + "\n\n" +
                                  "Please buy Monster Rancher 1 + 2 DX on Steam:" + "\n" +
                                  "https://store.steampowered.com/app/1716120/Monster_Rancher_1__2_DX/" + "\n\n" +
                                  "Enjoy!";

            MessageBox.Show(displayText, "About/Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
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