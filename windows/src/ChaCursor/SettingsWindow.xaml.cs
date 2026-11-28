using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using ChaCursor.Core;

namespace ChaCursor;

/// <summary>
/// Settings and About in one window, with a tab bar like the Mac edition: settings (appearance,
/// language), colours (icon plate and accent), about, and problem reports. Everything applies at
/// once and saves automatically.
/// </summary>
public partial class SettingsWindow : Window
{
    public const string General = "general", Colors = "colors", About = "about", Report = "report";
    static readonly (string Id, string Glyph)[] TabList = [(General, ""), (Colors, ""), (About, ""), (Report, "")];

    readonly Studio _studio;
    readonly MainWindow _main;
    string _tab;
    bool _filling;
    static string T(string key) => Loc.Instance[key];

    public SettingsWindow(Studio studio, MainWindow main, string tab)
    {
        InitializeComponent();
        _studio = studio;
        _main = main;
        _tab = tab;
        SourceInitialized += (_, _) => ThemeManager.ApplyTitleBar(this);
        void OnLanguage(object? s, System.ComponentModel.PropertyChangedEventArgs e) => Dispatcher.BeginInvoke(Refresh);
        Loc.Instance.PropertyChanged += OnLanguage;
        Closed += (_, _) => Loc.Instance.PropertyChanged -= OnLanguage;
        Refresh();
    }

    void Refresh()
    {
        Title = T("settings");
        DoneText.Text = T("done");

        Tabs.Children.Clear();
        foreach (var (id, glyph) in TabList)
        {
            var content = new StackPanel { Width = 84 };
            var icon = new TextBlock { Text = glyph, FontSize = 17, HorizontalAlignment = HorizontalAlignment.Center };
            icon.SetResourceReference(TextBlock.FontFamilyProperty, "IconFont");
            icon.SetResourceReference(TextBlock.ForegroundProperty, "Accent");
            content.Children.Add(icon);
            content.Children.Add(new TextBlock { Text = T("tab." + id), FontSize = 11, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0) });
            var button = new ToggleButton { Content = content, IsChecked = _tab == id, Margin = new Thickness(3, 0, 3, 0), Padding = new Thickness(4, 8, 4, 6) };
            button.Click += (_, _) => { _tab = id; Refresh(); };
            Tabs.Children.Add(button);
        }
        GeneralPage.Visibility = _tab == General ? Visibility.Visible : Visibility.Collapsed;
        ColorsPage.Visibility = _tab == Colors ? Visibility.Visible : Visibility.Collapsed;
        AboutPage.Visibility = _tab == About ? Visibility.Visible : Visibility.Collapsed;
        ReportPage.Visibility = _tab == Report ? Visibility.Visible : Visibility.Collapsed;

        switch (_tab)
        {
            case Colors: FillColors(); break;
            case About: FillAbout(); break;
            case Report: FillReport(); break;
            default: FillGeneral(); break;
        }
    }

    // ── Settings ─────────────────────────────────────────────────────────────

    void FillGeneral()
    {
        AppearanceLabel.Text = T("appearance");
        LanguageLabel.Text = T("language");
        AutoSaveText.Text = T("autoSave");
        AppearanceChoices.Children.Clear();
        foreach (var mode in Library.AppearanceModes)
        {
            var b = new ToggleButton { Content = new TextBlock { Text = T("appearance_" + mode), FontSize = 12 }, IsChecked = _studio.Library.Appearance == mode, Margin = new Thickness(0, 0, 6, 0), MinWidth = 90 };
            b.Click += (_, _) => { _studio.SetAppearance(mode); Refresh(); };
            AppearanceChoices.Children.Add(b);
        }
        _filling = true;
        var items = new List<(string Code, string Name)> { ("system", T("languageSystem")) };
        items.AddRange(Loc.Languages.Select(l => (l.Code, l.NativeName)));
        LanguageBox.ItemsSource = items.Select(i => i.Name).ToList();
        LanguageBox.Tag = items;
        LanguageBox.SelectedIndex = Math.Max(0, items.FindIndex(i => i.Code == _studio.Library.Language));
        _filling = false;
    }

    void OnLanguagePicked(object sender, SelectionChangedEventArgs e)
    {
        if (_filling || LanguageBox.SelectedIndex < 0 || LanguageBox.Tag is not List<(string Code, string Name)> items) return;
        _studio.SetLanguage(items[LanguageBox.SelectedIndex].Code);
    }

    // ── Colours ──────────────────────────────────────────────────────────────

    void FillColors()
    {
        IconHeading.Text = T("iconColor");
        IconHint.Text = T("iconColorHint");
        AccentHeading.Text = T("accentColor");
        AccentHint.Text = T("accentColorHint");

        var icon = Rgb.Parse(_studio.Library.IconColor) ?? Palette.DefaultIcon;
        var accent = Rgb.Parse(_studio.Library.AccentColor);
        IconPreview.Source = AppIcon.Render(icon, 144);

        IconSwatches.Children.Clear();
        foreach (var p in Palette.Presets)
            IconSwatches.Children.Add(Swatch(p.Color, T("color." + p.Id), icon == p.Color, () => { _studio.SetIconColor(p.Color); Refresh(); }));
        bool customIcon = Palette.Presets.All(p => p.Color != icon);
        IconSwatches.Children.Add(CustomSwatch(customIcon ? icon : null, customIcon, icon, c => { _studio.SetIconColor(c); Refresh(); }));

        AccentSwatches.Children.Clear();
        AccentSwatches.Children.Add(Swatch(null, T("color.default"), accent is null, () => { _studio.SetAccentColor(null); Refresh(); }));
        foreach (var p in Palette.Presets)
            AccentSwatches.Children.Add(Swatch(p.Color, T("color." + p.Id), accent == p.Color, () => { _studio.SetAccentColor(p.Color); Refresh(); }));
        bool customAccent = accent is { } a && Palette.Presets.All(p => p.Color != a);
        AccentSwatches.Children.Add(CustomSwatch(customAccent ? accent : null, customAccent, accent ?? Palette.Presets[0].Color, c => { _studio.SetAccentColor(c); Refresh(); }));
    }

    static Brush Fill(Rgb c) => new SolidColorBrush(Color.FromRgb(c.R, c.G, c.B));

    /// <summary>A round colour button with its name; null shows the built-in palette (caramel and custard).</summary>
    UIElement Swatch(Rgb? color, string name, bool selected, Action pick)
    {
        var dot = new Grid { Width = 30, Height = 30 };
        dot.Children.Add(new Ellipse { Fill = color is { } c ? Fill(c) : new LinearGradientBrush(Color.FromRgb(0xBD, 0x63, 0x21), Color.FromRgb(0xFA, 0xD6, 0x6B), 45) });
        dot.Children.Add(Ring(selected));
        return SwatchButton(dot, name, selected, pick);
    }

    UIElement CustomSwatch(Rgb? shown, bool selected, Rgb start, Action<Rgb> pick)
    {
        var dot = new Grid { Width = 30, Height = 30 };
        dot.Children.Add(new Ellipse
        {
            Fill = shown is { } c ? Fill(c) : new LinearGradientBrush(new GradientStopCollection
            {
                new(Color.FromRgb(0xF9, 0xC6, 0xC9), 0), new(Color.FromRgb(0xFA, 0xD6, 0x6B), 0.5), new(Color.FromRgb(0x9F, 0xD8, 0xE8), 1),
            }, 45),
        });
        if (shown is null)
        {
            var plus = new TextBlock { Text = "+", FontSize = 17, FontWeight = FontWeights.Bold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            plus.SetResourceReference(TextBlock.ForegroundProperty, "Ink");
            dot.Children.Add(plus);
        }
        dot.Children.Add(Ring(selected));
        var name = shown is { } s ? s.Hex : T("color.custom");
        return SwatchButton(dot, name, selected, () => { if (ChooseColor(start) is { } c) pick(c); });
    }

    static Ellipse Ring(bool selected)
    {
        var ring = new Ellipse { StrokeThickness = selected ? 3 : 1, Margin = new Thickness(-4) };
        ring.SetResourceReference(Shape.StrokeProperty, selected ? "Accent" : "Line");
        return ring;
    }

    static UIElement SwatchButton(UIElement dot, string name, bool selected, Action pick)
    {
        var label = new TextBlock { Text = name, FontSize = 11, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 8, 0, 0), TextTrimming = TextTrimming.CharacterEllipsis };
        if (selected) label.FontWeight = FontWeights.SemiBold;
        var content = new StackPanel { Width = 56 };
        content.Children.Add(dot);
        content.Children.Add(label);
        var button = new Button { Content = content, Margin = new Thickness(0, 0, 6, 8), Padding = new Thickness(0, 8, 0, 6), ToolTip = name };
        button.Click += (_, _) => pick();
        return button;
    }

    // ── About ────────────────────────────────────────────────────────────────

    void FillAbout()
    {
        NameText.Text = UpdateChecker.AppName;
        VersionText.Text = "Chest Hair Apartment Cursor · v" + UpdateChecker.AppVersion;
        DescriptionText.Text = T("aboutDescription");
        OriginText.Text = T("aboutOrigin");
        CreditLinks.Inlines.Clear();
        CreditLinks.Inlines.Add(Link(T("authorLine"), UpdateChecker.OriginalUrl));
        CreditLinks.Inlines.Add(new Run("  ·  "));
        CreditLinks.Inlines.Add(Link(T("maintainerLine"), UpdateChecker.MaintainerUrl));
        ProjectText.Text = T("projectPage");
        UpdateText.Text = T("checkUpdates");
        UpdateButton.IsEnabled = !_studio.CheckingUpdates;
    }

    static Hyperlink Link(string text, string url)
    {
        var link = new Hyperlink(new Run(text)) { NavigateUri = new Uri(url), ToolTip = url };
        link.SetResourceReference(TextElement.ForegroundProperty, "Accent");
        link.RequestNavigate += (_, e) => { UpdateChecker.Open(e.Uri.AbsoluteUri); e.Handled = true; };
        return link;
    }

    void OnProjectPage(object sender, RoutedEventArgs e) => UpdateChecker.Open(UpdateChecker.ProjectUrl);

    async void OnCheckUpdates(object sender, RoutedEventArgs e)
    {
        UpdateButton.IsEnabled = false;
        await _main.CheckForUpdatesAsync(this);
        UpdateButton.IsEnabled = true;
    }

    // ── Problem reports ──────────────────────────────────────────────────────

    void FillReport()
    {
        ReportTitle.Text = T("reportIssue");
        ReportHint.Text = T("reportIssueHint");
        ReportTips.Children.Clear();
        foreach (var tip in T("reportTips").Split('\n'))
        {
            var row = new DockPanel { Margin = new Thickness(0, 2, 0, 2) };
            var check = new TextBlock { Text = "", FontSize = 12, Margin = new Thickness(0, 2, 8, 0) };
            check.SetResourceReference(TextBlock.FontFamilyProperty, "IconFont");
            check.SetResourceReference(TextBlock.ForegroundProperty, "Accent");
            row.Children.Add(check);
            row.Children.Add(new TextBlock { Text = tip });
            ReportTips.Children.Add(row);
        }
        ReportVersion.Text = $"{T("updateCurrent")} {UpdateChecker.AppVersion} · Windows {Environment.OSVersion.Version}";
        OpenIssuesText.Text = T("openIssues");
    }

    void OnOpenIssues(object sender, RoutedEventArgs e) => UpdateChecker.Open(UpdateChecker.IssuesUrl);

    void OnDone(object sender, RoutedEventArgs e) => Close();

    // ── The Windows colour picker ────────────────────────────────────────────

    static readonly int[] CustomColors = new int[16];

    Rgb? ChooseColor(Rgb start)
    {
        var buffer = Marshal.AllocCoTaskMem(16 * sizeof(int));
        try
        {
            Marshal.Copy(CustomColors, 0, buffer, 16);
            var cc = new CHOOSECOLOR
            {
                lStructSize = Marshal.SizeOf<CHOOSECOLOR>(),
                hwndOwner = new WindowInteropHelper(this).Handle,
                rgbResult = start.R | start.G << 8 | start.B << 16,
                lpCustColors = buffer,
                Flags = CC_RGBINIT | CC_FULLOPEN,
            };
            if (!ChooseColorW(ref cc)) return null;
            Marshal.Copy(buffer, CustomColors, 0, 16);
            return new Rgb((byte)(cc.rgbResult & 0xFF), (byte)(cc.rgbResult >> 8 & 0xFF), (byte)(cc.rgbResult >> 16 & 0xFF));
        }
        finally { Marshal.FreeCoTaskMem(buffer); }
    }

    const int CC_RGBINIT = 0x1, CC_FULLOPEN = 0x2;

    [StructLayout(LayoutKind.Sequential)]
    struct CHOOSECOLOR
    {
        public int lStructSize;
        public IntPtr hwndOwner;
        public IntPtr hInstance;
        public int rgbResult;
        public IntPtr lpCustColors;
        public int Flags;
        public IntPtr lCustData;
        public IntPtr lpfnHook;
        public IntPtr lpTemplateName;
    }

    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool ChooseColorW(ref CHOOSECOLOR cc);
}
