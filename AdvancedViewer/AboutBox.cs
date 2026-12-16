// The About box: a small fixed-size window, opened by the main window's "?" button, saying what
// the viewer is, who made it, and where to get help. Top to bottom: the name and version, what
// the viewer does, the copyright and license, links to help, support, the game, and MR2AV, the
// not-affiliated line, "Enjoy!", and OK.
// The name, version, description, copyright, and repo page come from ToolDetails. Nothing is
// fetched: a link only opens the default browser when clicked. OK, Enter, and Esc close it.

namespace AdvancedViewer
{
    internal partial class AboutBox : Form
    {
        // The repo's page shows the README, which links to the changelog.
        private const string HelpUrl = ToolDetails.RepoPageUrl;
        private const string SupportUrl = "https://discord.gg/8bgNyFBvHp";
        private const string SteamUrl = "https://store.steampowered.com/app/1716120/Monster_Rancher_1__2_DX/";
        private const string Mr2avUrl = "https://github.com/Lexichu/mr2av_repo";

        public AboutBox()
        {
            InitializeComponent();

            // The window's own font in bold, so the two can't drift apart.
            nameAndVersionLabel.Font = new Font(Font, FontStyle.Bold);

            Text = "About " + ToolDetails.Name;
            nameAndVersionLabel.Text = ToolDetails.NameAndVersion;
            descriptionLabel.Text = ToolDetails.Description + ".";
            copyrightLabel.Text = ToolDetails.Copyright + " · Code: GPL-3.0 license";

            helpLink.Links[0].LinkData = HelpUrl;
            supportLink.Links[0].LinkData = SupportUrl;
            steamLink.Links[0].LinkData = SteamUrl;
            mr2avLink.Links[0].LinkData = Mr2avUrl;

            // Focus starts on OK, not the first link, so Enter closes the box rather than
            // opening the browser.
            ActiveControl = okButton;
        }

        private void Link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (e.Link?.LinkData is string url)
            {
                WebLink.Open(url);
            }
        }
    }
}
