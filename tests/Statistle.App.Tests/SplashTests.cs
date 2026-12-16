using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Statistle.App.Tests;

/// <summary>W.15: the splash screen shown while the book loads, Neon's painting (Ron, 2026-12-16).</summary>
public class SplashTests
{
    [Fact]
    public void The_splash_picture_is_built_into_the_program_and_loads_as_an_image()
    {
        WpfHost.Run(() =>
        {
            // the same resource WPF's SplashScreen reads (the assembly's .g.resources); the test never shows it
            var info = Application.GetResourceStream(new Uri($"pack://application:,,,/Statistle.App;component/{App.SplashImage}"));
            Assert.NotNull(info);
            using var stream = info.Stream;
            var frame = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            Assert.Equal(960, frame.PixelWidth);
            Assert.Equal(540, frame.PixelHeight);
            Assert.True(stream.Length < 1_000_000, $"the splash is {stream.Length} bytes; it should stay under about 1 MB (it shows within 3 s)");
        });
    }

    [Fact]
    public void The_program_shows_the_splash_at_start_and_closes_it_when_the_window_has_drawn()
    {
        // read from the source, never run: a test must not put a splash on the desktop
        string app = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Statistle.App", "App.xaml.cs"));
        Assert.Contains("Splash.Show(typeof(App).Assembly, SplashImage)", app);
        Assert.Contains("window.ContentRendered += (_, _) => global::Learning.Wpf.Splash.Close();", app);
        Assert.True(app.IndexOf("Splash.Show(", StringComparison.Ordinal) < app.IndexOf("new MainWindow()", StringComparison.Ordinal),
            "the splash shows before the window is built");
        string dialogs = File.ReadAllText(Path.Combine(RepoRoot(), "src", "Statistle.App", "ViewModels", "IWorkspaceDialogs.cs"));
        Assert.Contains("Splash.Close()", dialogs);
    }

    [Fact]
    public void Closing_the_splash_when_none_is_shown_does_nothing()
    {
        // the test host never shows one; every close path (the window drawn, a box at start-up, the window closed) may run
        global::Learning.Wpf.Splash.Close();
        global::Learning.Wpf.Splash.Close();
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Statistle.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Statistle.sln not found above the test folder");
    }
}
