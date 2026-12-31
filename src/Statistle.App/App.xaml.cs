using System.IO;
using System.Windows;
using Statistle.Core.Analyses;
using Statistle.Core.Document;
using Statistle.Core.Domain;

namespace Statistle.App;

public partial class App : Application
{
    /// <summary>
    /// Headless switch: writes the sample projects into the folder named after it and exits
    /// without showing a window. It is how <c>samples/</c> is produced, so a sample can never
    /// drift from what the current build reads.
    /// </summary>
    private const string WriteSamplesSwitch = "--write-samples";

    /// <summary>The splash picture (W.15: Neon's painting, Ron 2026-12-16), a Resource of this assembly.</summary>
    public const string SplashImage = "Images/splash.png";

    /// <summary>The project file the app was activated with, if any.</summary>
    public string? ActivationFilePath { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Only Statistle itself opens its window. A test host builds an App for its resources; were the
        // window opened there, its recovery question and Close would work on the person's real recovery
        // copy in %LOCALAPPDATA%\Statistle (that deleted one on 2026-10-31).
        if (System.Reflection.Assembly.GetEntryAssembly() != typeof(App).Assembly)
        {
            return;
        }

        string[] args = e.Args;

        int samplesIndex = Array.IndexOf(args, WriteSamplesSwitch);
        if (samplesIndex >= 0)
        {
            string folder = samplesIndex + 1 < args.Length
                ? args[samplesIndex + 1]
                : Path.Combine(Environment.CurrentDirectory, "samples");

            WriteSamples(folder);
            Shutdown(0);
            return;
        }

        // W.15: the splash shows at once and goes when the window has drawn itself ("Who is learning?" is drawn inside this window,
        // so it is covered too); a question or error box at start-up closes it first (WpfWorkspaceDialogs).
        global::Learning.Wpf.Splash.Log("App.OnStartup");
        global::Learning.Wpf.Splash.Show(typeof(App).Assembly, SplashImage);

        ActivationFilePath = args.FirstOrDefault(
            a => a.EndsWith(".statistle", StringComparison.OrdinalIgnoreCase));

        // Documents\Statistle is the home of every Statistle file. It is created on first run so
        // the Open and Save dialogs have somewhere to land; if it cannot be created, the dialogs
        // simply fall back to wherever Windows puts them.
        // The demonstration project is installed there on first run so a new user has something
        // to open; an existing copy is never overwritten, so a user's edits to it survive.
        try
        {
            StatistlePaths.EnsureDocumentsFolder();
            SampleProjects.Install(StatistlePaths.DocumentsFolder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Nothing to do: the folder and the sample are a convenience, not a requirement.
        }

        SetUpLearning();
        // W.14 (Ron, 2026-11-30: "All the screens should fit the 1280x720"): every window, the book's and the core's dialogs alike, fits
        // the work area of its monitor and is never placed or restored off it (the Learning Core's ScreenFit).
        global::Learning.Wpf.ScreenFit.Register();
        var window = new MainWindow();
        MainWindow = window;
        window.ContentRendered += (_, _) => global::Learning.Wpf.Splash.Close();
        window.Closed += (_, _) => global::Learning.Wpf.Splash.Close();
        window.Show();
        window.ShowLearnerScreen();
    }

    /// <summary>Writes the sample projects into the folder (overwriting), for <c>samples/</c>.</summary>
    private static void WriteSamples(string folder)
    {
        Directory.CreateDirectory(folder);
        SampleProjects.Demonstration().Save(Path.Combine(folder, SampleProjects.DemonstrationFileName));
    }


    /// <summary>
    /// What the Learning Core packages need to know about Statistics+, set once at start-up (and by the tests): its name, its folder
    /// on softwareplus.ai (Help ▸ Send feedback, plan F.1), its Store ID and the version people read.
    /// </summary>
    public static void SetUpLearning()
    {
        global::Learning.Core.LearningApp.Name = "Statistics+";
        global::Learning.Wpf.LearningProgram.SiteFolder = "statistle";
        global::Learning.Wpf.LearningProgram.StoreId = "9MV608S7M9X6";
        global::Learning.Wpf.ToolShelf.Register(global::Learning.Wpf.GlossaryWindow.Tool(Learning.CoursePage.CreateGlossary));
        var v = typeof(App).Assembly.GetName().Version;
        if (v is not null) global::Learning.Wpf.LearningProgram.Version = $"{v.Major}.{v.Minor}.{v.Build}";
    }
}
