// Window layout tests: builds every window state off screen at 100%, 125%, and 150% font
// scaling, checks its layout, and saves a picture of each, so a UI change can be checked without
// opening each window by hand. Runs with every `dotnet test`. The pictures land in
// WindowLayouts/ in the test output, named by state and scaling, such as about-box-150.png.
//
// The layout checks, for each control shown, against its parent and its siblings:
// - No text cut off: the control is at least as big as its text needs.
// - No overlap: no two sibling controls cover the same pixels.
// - Fits: each control lies inside its parent's client area, and so inside its window.
//
// The windows are never shown, so nothing appears on the desktop, and the main window's Load
// handler, which starts the update check, never runs: Windows Forms raises Load only when a
// window is first made visible. DrawToBitmap draws a window that has a handle but isn't visible.
//
// Font scaling only approximates Windows' display scaling: it doesn't scale the title bar or
// the icons, for example. The title bar also draws in the plain style of a window that's never
// been shown.

using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace AdvancedViewer.Tests
{
    // Each test runs on its own STA thread, as the viewer's UI does. Windows Forms ties a window
    // to the thread that makes it and installs its own synchronization context there, which
    // shouldn't land on the test runner's shared threads.
    [STATestClass]
    public sealed class WindowLayoutTests
    {
        private static readonly string PictureDir = Path.Combine(AppContext.BaseDirectory, "WindowLayouts");

        // Looked up once. Saving with ImageFormat.Png looks the encoder up on every save, and
        // with tests saving in parallel, that lookup sometimes came back empty and threw.
        private static readonly ImageCodecInfo PngEncoder = ImageCodecInfo.GetImageEncoders().Single(e => e.FormatID == ImageFormat.Png.Guid);

        // Problems the checks find that are accepted, each with the reason. A key is a problem
        // exactly as the checks word it, and it's accepted in every state and at every scaling.
        //
        // An AutoSize label's bounds include a few pixels of blank padding at each end of its
        // text. Where only that padding overlaps another label, or passes the window's edge,
        // nothing a player can see is covered or cut off.
        private static readonly Dictionary<string, string> NamedExceptions = new()
        {
            ["MonsterDataDisplay: label16 overlaps label15"] =
                "The Potential and Seriousness captions, at 125% and 150%: only their padding overlaps, and their text stays at least 5 px apart.",
            ["MonsterDataDisplay: labMonGutsRate overlaps label15"] =
                "The Seriousness and Guts Rate captions, at 125% and 150%: only their padding overlaps, and their text stays at least 7 px apart.",
            ["MonsterDataDisplay: labMonLifeSpan sticks out of MonsterDataDisplay"] =
                "The Lifespan caption at 125%, with the embedded training panel shown: 1 px of its padding passes the window's right edge, and its text stays inside.",
        };

        // Set before any window exists, to draw and measure as the viewer does. Without visual
        // styles, controls draw in the old classic look, and text boxes draw blank. Without the
        // second, text is measured with GDI+, which makes a label 21 px tall instead of 15.
        // DPI awareness stays off, so the test process draws at 100% whatever the display's
        // scaling is.
        [ClassInitialize]
        public static void SetUpLikeTheViewer(TestContext _)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void About_box(int percent)
        {
            using var aboutBox = new AboutBox();
            ScaleFonts(aboutBox, percent);

            PictureAndCheck(aboutBox, "about-box", percent);
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void Main_window_with_the_embedded_training_panel_shown(int percent)
        {
            using MonsterDataDisplay mainWindow = FilledMainWindow(percent);

            PictureAndCheck(mainWindow, "main-window", percent);
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void Main_window_with_the_embedded_training_panel_hidden(int percent)
        {
            using MonsterDataDisplay mainWindow = FilledMainWindow(percent);
            ((CheckBox)mainWindow.Controls.Find("cbEmbedTraining", true).Single()).Checked = false;

            PictureAndCheck(mainWindow, "main-window-training-hidden", percent);
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void Main_window_with_the_update_notice(int percent)
        {
            using MonsterDataDisplay mainWindow = FilledMainWindow(percent);
            // Two digits in each part, for the longest notice a release is likely to give.
            mainWindow.ShowUpdateNotice(new Version(10, 10, 10));

            PictureAndCheck(mainWindow, "main-window-update-notice", percent);
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void Training_Calculator(int percent)
        {
            // Where it opens doesn't matter off screen. It shows the main window's icon, as in
            // the viewer.
            using var mainWindow = new MonsterDataDisplay(new FakeGameMemory());
            using var calculator = new TrainingCalculator(Rectangle.Empty, Rectangle.Empty, mainWindow.Icon);
            ScaleFonts(calculator, percent);
            calculator.UpdateActiveMonster(new GameReader(new FakeGameMemory()).ReadActiveMonster());

            PictureAndCheck(calculator, "training-calculator", percent);
        }

        // The fixture is one monster, so these two put the widest text each box can get into
        // it, measured in its own font at that scaling. A name the lookups change or add is
        // checked here without a fixture for its breed.
        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void Main_window_with_the_widest_breed_and_breed_name(int percent)
        {
            using MonsterDataDisplay mainWindow = FilledMainWindow(percent);
            Control breed = mainWindow.Controls.Find("tbMonBreed", true).Single();
            Control breedName = mainWindow.Controls.Find("tbBreedName", true).Single();

            breed.Text = Widest(EveryBreedPair().Select(p => MRUtilities.FormatBreed(p.Main, p.Sub)), breed.Font);
            breedName.Text = Widest(EveryBreedPair().Select(p => MRUtilities.FormatBreedName(p.Main, p.Sub)), breedName.Font);

            PictureAndCheck(mainWindow, "main-window-widest-breed", percent);
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(125)]
        [DataRow(150)]
        public void Training_Calculator_with_the_widest_tech_names(int percent)
        {
            using var mainWindow = new MonsterDataDisplay(new FakeGameMemory());
            using var calculator = new TrainingCalculator(Rectangle.Empty, Rectangle.Empty, mainWindow.Icon);
            ScaleFonts(calculator, percent);
            calculator.UpdateActiveMonster(new GameReader(new FakeGameMemory()).ReadActiveMonster());

            // Each tech name label shows one slot's name for whichever main breed is active.
            (string Label, Func<int?, string> Lookup)[] slots =
            [
                ("labHit1TechName", MRUtilities.GetHit1TechName),
                ("labHit2TechName", MRUtilities.GetHit2TechName),
                ("labHeavy1TechName", MRUtilities.GetHeavy1TechName),
                ("labHeavy2TechName", MRUtilities.GetHeavy2TechName),
                ("labWither1TechName", MRUtilities.GetWither1TechName),
                ("labWither2TechName", MRUtilities.GetWither2TechName),
                ("labRanged1TechName", MRUtilities.GetRanged1TechName),
                ("labRanged2TechName", MRUtilities.GetRanged2TechName),
                ("labSpecial1TechName", MRUtilities.GetSpecial1TechName),
                ("labSpecial2TechName", MRUtilities.GetSpecial2TechName),
            ];
            foreach ((string labelName, Func<int?, string> lookup) in slots)
            {
                Control label = calculator.Controls.Find(labelName, true).Single();
                label.Text = Widest(MainBreeds().Select(main => lookup(main)), label.Font);
            }

            PictureAndCheck(calculator, "training-calculator-widest-tech-names", percent);
        }

        // The game's main breeds are 0–19, and its sub breeds 0–22, the last three its special ones.
        private static IEnumerable<int> MainBreeds() => Enumerable.Range(0, 20);

        private static IEnumerable<(int Main, int Sub)> EveryBreedPair() =>
            MainBreeds().SelectMany(main => Enumerable.Range(0, 23).Select(sub => (main, sub)));

        // Widest as drawn, not longest in characters: the font is proportional, so a short name
        // of wide letters can need more room than a longer one of narrow letters.
        private static string Widest(IEnumerable<string> texts, Font font)
        {
            return texts.MaxBy(text => TextRenderer.MeasureText(text, font).Width)!;
        }

        // The main window as it is once it's found the game and read it once, scaled first as
        // the viewer is when it starts. Its timers never tick, since a Windows Forms timer ticks
        // only through a message loop, and nothing here runs one.
        private static MonsterDataDisplay FilledMainWindow(int percent)
        {
            var mainWindow = new MonsterDataDisplay(new FakeGameMemory());
            ScaleFonts(mainWindow, percent);
            mainWindow.LookForGame();
            mainWindow.ReadGame();
            return mainWindow;
        }

        // ---------- scaling ----------

        // Grows every font, as Windows' display scaling does: the window's, which most controls
        // inherit, and any a control sets for itself, such as a bold heading. Each window's
        // AutoScaleMode.Font then scales every control's size and place to match its new font,
        // as it does for display scaling when the viewer starts.
        private static void ScaleFonts(Form window, int percent)
        {
            float factor = percent / 100f;

            // A window rescales on a font change only once it has a handle. Without one, its
            // AutoSize labels grow, but nothing else does.
            _ = window.Handle;

            List<Control> ownFonts = Descendants(window).Where(c => !c.Font.Equals(c.Parent!.Font)).ToList();
            foreach (Control control in ownFonts)
            {
                control.Font = Scaled(control.Font, factor);
            }
            window.Font = Scaled(window.Font, factor);
        }

        private static Font Scaled(Font font, float factor)
        {
            return new Font(font.FontFamily, font.Size * factor, font.Style, font.Unit);
        }

        // ---------- picture and checks ----------

        // Saves the picture first, so it's there to look at when a check fails.
        private static void PictureAndCheck(Form window, string state, int percent)
        {
            // DrawToBitmap creates the window's own handle but not its children's, and a control
            // without a handle isn't drawn. A handle made for a window that isn't visible leaves
            // it off the desktop.
            CreateHandles(window);

            using var picture = new Bitmap(window.Width, window.Height);
            window.DrawToBitmap(picture, new Rectangle(Point.Empty, window.Size));
            Directory.CreateDirectory(PictureDir);
            picture.Save(Path.Combine(PictureDir, $"{state}-{percent}.png"), PngEncoder, null);

            // Named by window, since each window's designer names its own label1, label2, and so on.
            List<string> problems = FindProblems(window)
                .Select(p => $"{window.Name}: {p}")
                .Where(p => !NamedExceptions.ContainsKey(p))
                .ToList();
            Assert.IsEmpty(problems, $"{state} at {percent}%:{Environment.NewLine}{string.Join(Environment.NewLine, problems)}");
        }

        private static void CreateHandles(Form window)
        {
            _ = window.Handle;
            foreach (Control control in Descendants(window))
            {
                _ = control.Handle;
            }
        }

        private static IEnumerable<string> FindProblems(Control parent)
        {
            List<Control> shown = parent.Controls.Cast<Control>().Where(ShownOnItsOwn).ToList();

            foreach (Control control in shown)
            {
                if (!parent.ClientRectangle.Contains(control.Bounds))
                {
                    yield return $"{control.Name} sticks out of {parent.Name}";
                }
                if (TextCutOff(control))
                {
                    yield return $"{control.Name}'s text is cut off";
                }
                foreach (string problem in FindProblems(control))
                {
                    yield return problem;
                }
            }

            for (int i = 0; i < shown.Count; i++)
            {
                for (int j = i + 1; j < shown.Count; j++)
                {
                    if (shown[i].Bounds.IntersectsWith(shown[j].Bounds))
                    {
                        yield return $"{shown[i].Name} overlaps {shown[j].Name}";
                    }
                }
            }
        }

        // Every control in a window that isn't shown says Visible is false, so whether a control
        // would show comes from its own window style instead.
        private static bool ShownOnItsOwn(Control control)
        {
            const int GWL_STYLE = -16;
            const int WS_VISIBLE = 0x10000000;
            return (GetWindowLong(control.Handle, GWL_STYLE) & WS_VISIBLE) != 0;
        }

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        private static bool TextCutOff(Control control)
        {
            if (control.Text.Length == 0)
            {
                return false;
            }

            switch (control)
            {
                // A group box's preferred size is its children's, not its caption's. Windows draws
                // the caption 8 px in from each side.
                case GroupBox:
                    return TextRenderer.MeasureText(control.Text, control.Font).Width > control.Width - 16;

                // A button's preferred size adds padding around its text that a standard button
                // doesn't have room for: "OK" would need 28 px in the usual 23. Windows Forms
                // draws a button's text inside a 4 px frame on each side.
                case Button:
                    Size text = TextRenderer.MeasureText(control.Text, control.Font);
                    return text.Width + 8 > control.Width || text.Height + 8 > control.Height;

                // Windows Forms sets a one-line text box's height from its font, so only its width
                // can cut text off. Its text has no inner margins, so it gets the whole client
                // area.
                case TextBox { Multiline: false }:
                    return TextRenderer.MeasureText(control.Text, control.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width > control.ClientSize.Width;

                // What each of these needs to show all its text, measured as Windows Forms does
                // for AutoSize: its text plus its border and padding.
                case Label or ButtonBase or TextBoxBase:
                    Size needed = control.GetPreferredSize(Size.Empty);
                    return needed.Width > control.Width || needed.Height > control.Height;

                default:
                    return false;
            }
        }

        private static IEnumerable<Control> Descendants(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;
                foreach (Control descendant in Descendants(child))
                {
                    yield return descendant;
                }
            }
        }
    }
}
