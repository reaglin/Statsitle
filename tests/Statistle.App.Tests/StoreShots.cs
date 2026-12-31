using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Learning.Core;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Core.Reports;
using Statistle.App.Learning;
using Statistle.App.ViewModels;
using Statistle.Core.Document;
using Statistle.Learning;

namespace Statistle.App.Tests;

/// <summary>
/// The Microsoft Store screenshots and the softwareplus.ai pictures (plan 15.3, 15.4; 2.1.0, plan R.3; 2.2.0, Module 15 and the Print tab): the whole window at 1600 × 1000 with a
/// sample learner part-way through the course. Runs only when STATISTLE_STORE_SHOTS names a folder, and on its own
/// (<c>--filter StoreShots</c>), because it points the learners' folder at a folder of its own before anything reads it.
/// </summary>
public sealed class StoreShots
{
    [Fact]
    public void Write_the_store_screenshots_when_asked()
    {
        var folder = Environment.GetEnvironmentVariable("STATISTLE_STORE_SHOTS");
        if (string.IsNullOrEmpty(folder)) return;
        Directory.CreateDirectory(folder);
        // A short folder for the start screen to show (it prints where learners' files are), made and removed here.
        var data = Path.Combine(Path.GetPathRoot(Path.GetTempPath())!, "Lab", "Statistics+");
        if (Directory.Exists(data)) throw new InvalidOperationException($"{data} already exists: remove it, or it would be deleted.");
        Environment.SetEnvironmentVariable(LearnerPlaces.DataVariable, data);
        try
        {
            WpfHost.Run(() => Shoot(folder, data));
        }
        finally
        {
            try
            {
                Directory.Delete(data, recursive: true);
                var lab = Path.GetDirectoryName(data)!;
                if (!Directory.EnumerateFileSystemEntries(lab).Any()) Directory.Delete(lab);
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private static void Shoot(string folder, string data)
    {
        LearningApp.Name = "Statistics+";
        var workspace = new WorkspaceViewModel(new SilentDialogs(), Path.Combine(data, "autosave"));
        var window = new MainWindow(workspace)
        {
            Width = 1600, Height = 1000, WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false,
        };
        window.Show();
        var content = window.Course ?? throw new InvalidOperationException(window.CourseProblem);
        var page = window.CoursePage!;

        void Shot(string name)
        {
            window.UpdateLayout();
            WpfHost.Pump();
            var root = (FrameworkElement)window.Content;
            var bitmap = new RenderTargetBitmap((int)root.ActualWidth, (int)root.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            var white = new DrawingVisual();
            using (var dc = white.RenderOpen()) dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
            bitmap.Render(white);
            bitmap.Render(root);
            var png = new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(bitmap));
            using var file = File.Create(Path.Combine(folder, name + ".png"));
            png.Save(file);
        }

        try
        {
            // Two learners on the computer, one of them part-way through the course.
            var learners = Path.Combine(data, "Learners");
            Directory.CreateDirectory(learners);
            var store = new LearnerStore(learners, LearnerPlaces.Options);
            store.Create("Jordan Lee", null, "1357", DateTimeOffset.Now.AddDays(-20)).File.Dispose();
            var (file, _) = store.Create("Maria Gomez", "U1234567", "2468", DateTimeOffset.Now.AddDays(-30), SampleProgress(content));

            window.ShowLearnerScreen();
            // The start screen's sections start folded (plan W.5); the picture opens Who is learning? to show the learners.
            window.UpdateLayout();
            WpfHost.Pump();
            var whoExpanders = Descendants<Expander>(window).Where(x => x.Name == "WhoExpander").ToList();
            Assert.Single(whoExpanders);
            whoExpanders[0].IsExpanded = true;
            Shot("08-who-is-learning");

            window.SignIn(file);
            page.Path.Dashboard.IsSelected = true;
            Shot("03-my-progress");

            // A Learn tab with a figure, and an exercise with one answer wrong.
            var welch = content.Package.Modules.Single(m => m.Number == 9).Items.First(i => i.Exercise is not null);
            page.Path.Select(welch);
            page.ItemTabs.SelectedIndex = 0;
            // the lesson is in pages (4.0.0): on to the page with the figure of The Example
            WpfHost.Pump();
            for (var k = 0; k < 4; k++) { page.NextButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); WpfHost.Pump(); }
            Shot("02-learn");
            page.ItemTabs.SelectedIndex = 2;   // Exercise (4.0.0: before Laboratory)
            var built = page.ExerciseView.Built!;
            for (var i = 0; i < built.Expected.Count; i++)
            {
                var e = built.Expected[i];
                var value = i == built.Expected.Count - 1 ? e.Value * 2 : e.Value;   // the last one wrong, to show the mistake message
                page.ExerciseView.Type(e.Asked.Result, value.ToString("G6", CultureInfo.InvariantCulture));
            }
            page.ExerciseView.CheckAnswers();
            Shot("01-exercise");

            // Part III (2026-11-23): its page, and an application with its example to try (24.3, winning a best-of-seven series).
            page.Path.Parts.First(n => n.Header.Contains("Part III", StringComparison.Ordinal)).IsSelected = true;
            WpfHost.Pump();
            Shot("09-part-three");
            var series = content.Package.Modules.Single(m => m.Number == 24).Items.First(i => i.Id == "st.m24.winprob");
            page.Path.Select(series);
            WpfHost.Pump();
            page.ItemTabs.SelectedIndex = 1;
            page.ShowExamplePart(0);
            WpfHost.Pump();
            Shot("10-part-three-example");

            // 2.2.0 (2026-12-01): Part II's Module 15, an unreplicated 2^4 read with Lenth's method, and the Print tab (W.12).
            var factorial = content.Package.Modules.Single(m => m.Number == 15).Items.First(i => i.Id == "st.m15.factorial");
            page.Path.Select(factorial);
            WpfHost.Pump();
            page.ItemTabs.SelectedIndex = 1;
            page.ShowExamplePart(1);
            WpfHost.Pump();
            Shot("11-module-15-factorial");
            // 4.0.0 (2026-12-31): Modules 16 to 18, whose analyses are programs in the lessons.
            foreach (var (id, name) in new[] { ("st.m16.markov", "look-16"), ("st.m17.multivariate", "look-17"), ("st.m18.bayesian", "13-module-18") })
            {
                var item = content.Package.Modules.Where(m => m.Number is >= 16 and <= 18).SelectMany(m => m.Items).FirstOrDefault(i => i.Id == id) ?? content.Package.Modules.Single(m => m.Number == int.Parse(id.AsSpan(4, 2), CultureInfo.InvariantCulture)).Items[0];
                page.Path.Select(item);
                WpfHost.Pump();
                page.ItemTabs.SelectedIndex = 0;
                WpfHost.Pump();
                for (var k = 0; k < 5; k++)
                {
                    page.NextButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
                    WpfHost.Pump();
                    Shot($"{name}-page-{k + 2}");
                }
                page.ItemTabs.SelectedIndex = 1;
                page.ShowExamplePart(0);
                WpfHost.Pump();
                Shot(name + "-example");
            }
            LearningPath.Choose(page.Path.NodeOf(factorial.Module)!.Children.Single(c => c.IsModuleOutcomes));
            WpfHost.Pump();
            Shot("look-outcomes");
            page.OutcomesView.ShowAbout();
            WpfHost.Pump();
            Shot("look-about-outcomes");
            page.Path.Select(factorial);
            WpfHost.Pump();
            page.ItemTabs.SelectedItem = page.PrintTab;
            page.ShowPrint();
            WpfHost.Pump();
            Shot("12-print");

            // A module check.
            var check = content.Package.Modules.Single(m => m.Number == 8).Items.Single(i => i.Kind == ItemKind.Assess);
            page.Path.Select(check);
            WpfHost.Pump();
            page.ItemTabs.SelectedIndex = 2;   // Exercise (4.0.0: before Laboratory)
            Shot("04-module-check");

            page.ShowReports();
            Shot("07-progress-report");

            // The Workbench: a two-sample test from the sample project, and its Python.
            SampleProjects.Install(data);
            workspace.OpenPath(Path.Combine(data, SampleProjects.DemonstrationFileName));
            window.ShowWorkbench();
            workspace.SelectTool(workspace.Analyses.First(a => a.Title.Contains("Two-sample", StringComparison.OrdinalIgnoreCase)));
            var tabs = (TabControl)window.FindName("ContentTabs");
            Select(tabs, "Properties");
            Shot("05-workbench");
            Select(tabs, "Code");
            Shot("06-code");
            page.SignIn(null);
            file.Dispose();
        }
        finally
        {
            window.Close();
        }
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T t) yield return t;
            foreach (var d in Descendants<T>(child)) yield return d;
        }
    }

    private static void Select(TabControl tabs, string header) =>
        tabs.SelectedItem = tabs.Items.OfType<TabItem>().First(t => (t.Header?.ToString() ?? "").Contains(header, StringComparison.OrdinalIgnoreCase));

    /// <summary>Modules 0–7 done (every item read, passed or answered), Module 8 started: a learner a few weeks in.</summary>
    private static LearnerData SampleProgress(StatsContent content)
    {
        var data = new LearnerData { Profile = new LearnerProfile("maria", "Maria Gomez", "U1234567", DateTimeOffset.Now.AddDays(-30)) };
        var at = DateTimeOffset.Now.AddDays(-28);
        foreach (var module in content.Package.Modules.Where(m => m.Number <= 8))
        {
            foreach (var item in module.Items)
            {
                if (module.Number == 8 && item.Number.EndsWith('3')) break;   // part-way through Module 8
                at = at.AddHours(5);
                if (item.Exercise is { } id && content.Find(id) is { } task)
                {
                    var b = StatsTaskRunner.Build(task);
                    var work = StatsTaskRunner.Work(b.Expected.ToDictionary(e => e.Asked.Result, e => e.Value.ToString("R", CultureInfo.InvariantCulture), StringComparer.Ordinal));
                    var outcome = new StatsTaskRunner().Run(task.Json, work);
                    data.Progress.Record(item, outcome, at);
                    data.Work[ReportBuilder.PassedWorkKey(outcome.ChallengeId)] = new SavedWork { Content = work, Saved = at };
                }
                else if (item.QuizFile is not null || item.Kind == ItemKind.Assess)
                {
                    data.Progress.Record(item, new ChallengeOutcome(item.QuizFile ?? item.Id, true, [],
                        item.Quiz?.Questions.Select(q => new ScenarioOutcome(q.Id, false, true, 1, 1, null, null)).ToList() ?? [], 10, 10, true, "sample"), at);
                }
                else
                {
                    data.Progress.MarkRead(item, at);
                }
                var session = data.Progress.StartSession(at, "LAB-PC");
                global::Learning.Core.Progress.LearningProgress.AddActiveTime(session, item.Id, 1500, at.AddMinutes(25));
            }
        }
        return data;
    }
}
