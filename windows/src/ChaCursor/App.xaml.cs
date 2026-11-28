using System.IO;
using System.Windows;
using System.Windows.Threading;
using ChaCursor.Core;

namespace ChaCursor;

public partial class App : Application
{
    /// <summary>
    /// <c>CHA-Cursor.exe --screenshots &lt;folder&gt;</c> captures the documentation screenshots in every
    /// language with demo data in a temporary folder, then exits. It never applies cursors.
    /// </summary>
    protected override void OnStartup(StartupEventArgs e)
    {
        int i = Array.FindIndex(e.Args, a => a.Equals("--screenshots", StringComparison.OrdinalIgnoreCase));
        if (i >= 0)
        {
            ChaCursor.MainWindow.ScreenshotFolder = Path.GetFullPath(i + 1 < e.Args.Length ? e.Args[i + 1] : "screenshots");
            CursorSystem.UseDataDir(Path.Combine(Path.GetTempPath(), "CHA-Cursor-screenshots-" + Guid.NewGuid().ToString("N")));
        }
        base.OnStartup(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        ThemeManager.StopListening();
        base.OnExit(e);

        // Closing the window must end the process. Should anything still hold it open
        // (a stuck file read, a slow network call), end it anyway after a short grace period.
        var code = e.ApplicationExitCode;
        new Thread(() => { Thread.Sleep(3000); Environment.Exit(code); }) { IsBackground = true }.Start();
    }

    static string LogFile => Path.Combine(CursorSystem.DataDir, "error.log");

    void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        var root = e.Exception;
        while (root.InnerException is not null) root = root.InnerException;

        // Keep the full details (type, XAML line, stack) for bug reports.
        try
        {
            Directory.CreateDirectory(CursorSystem.DataDir);
            File.AppendAllText(LogFile, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {UpdateChecker.AppName} {UpdateChecker.AppVersion}\n{e.Exception}\n\n");
        }
        catch (Exception logError) when (logError is IOException or UnauthorizedAccessException) { }

        MessageBox.Show($"{Loc.Instance["errorDetail"]}\n\n{root.GetType().Name}: {root.Message}\n\n{LogFile}",
                        Loc.Instance["errorTitle"], MessageBoxButton.OK, MessageBoxImage.Error);

        // If the main window never opened, there is nothing to return to.
        if (MainWindow is not { IsLoaded: true }) Shutdown(1);
    }
}
