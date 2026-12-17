// Tests for TrainingCalculator.OpeningLocation: where the Training Calculator opens, given
// the main window's bounds, its own size, and the screen's working area. Made-up rectangles
// stand in for real windows, so no window is created.
//
// Every case uses a working area of 0,0 to 1000x1000 and a 600x200 Training Calculator.

namespace AdvancedViewer.Tests
{
    [TestClass]
    public sealed class TrainingCalculatorPlacementTests
    {
        private static readonly Size CalculatorSize = new(600, 200);
        private static readonly Rectangle WorkingArea = new(0, 0, 1000, 1000);

        [TestMethod]
        public void Opens_just_below_the_main_window_when_it_fits()
        {
            Rectangle mainWindow = new(50, 100, 700, 500);

            Point location = TrainingCalculator.OpeningLocation(mainWindow, CalculatorSize, WorkingArea);

            Assert.AreEqual(new Point(50, 600), location);
        }

        // Below would end at 1050, past the working area's bottom.
        [TestMethod]
        public void Opens_just_above_the_main_window_when_below_doesnt_fit()
        {
            Rectangle mainWindow = new(50, 350, 700, 500);

            Point location = TrainingCalculator.OpeningLocation(mainWindow, CalculatorSize, WorkingArea);

            Assert.AreEqual(new Point(50, 150), location);
        }

        // Below would end at 1050 and above would start at -50, so it sits on the working
        // area's bottom edge, over the main window.
        [TestMethod]
        public void Opens_as_far_down_as_it_fits_when_neither_fits()
        {
            Rectangle mainWindow = new(50, 150, 700, 700);

            Point location = TrainingCalculator.OpeningLocation(mainWindow, CalculatorSize, WorkingArea);

            Assert.AreEqual(new Point(50, 800), location);
        }
    }
}
