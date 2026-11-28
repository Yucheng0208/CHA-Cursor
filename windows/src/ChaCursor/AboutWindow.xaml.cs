using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using ChaCursor.Core;

namespace ChaCursor;

/// <summary>About CHA Cursor: where it comes from, who maintains it, and where to report problems.</summary>
public partial class AboutWindow : Window
{
    static string T(string key) => Loc.Instance[key];

    public AboutWindow()
    {
        InitializeComponent();
        SourceInitialized += (_, _) => ThemeManager.ApplyTitleBar(this);
        Title = T("about");
        NameText.Text = UpdateChecker.AppName;
        VersionText.Text = "v" + UpdateChecker.AppVersion;
        DescriptionText.Text = T("aboutDescription");
        OriginText.Text = T("aboutOrigin");
        AuthorText.Text = T("authorLine");
        SetLink(OriginLink, UpdateChecker.OriginalUrl);
        MaintainerText.Text = T("maintainerLine");
        SetLink(MaintainerLink, UpdateChecker.MaintainerUrl);
        SetLink(ProjectLink, UpdateChecker.ProjectUrl);
        ReportTitle.Text = T("reportIssue");
        ReportHint.Text = T("reportIssueHint");
        SetLink(ReportLink, UpdateChecker.IssuesUrl);
        OkText.Text = T("ok");
    }

    static void SetLink(TextBlock block, string url)
    {
        var link = new Hyperlink(new Run(url)) { NavigateUri = new Uri(url) };
        link.SetResourceReference(TextElement.ForegroundProperty, "Accent");
        link.RequestNavigate += (_, e) => { UpdateChecker.Open(e.Uri.AbsoluteUri); e.Handled = true; };
        block.Inlines.Clear();
        block.Inlines.Add(link);
    }

    void OnOk(object sender, RoutedEventArgs e) => Close();
}
