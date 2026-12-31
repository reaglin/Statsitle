using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Learning.Core.Content;
using Learning.Core.Learners;
using Statistle.App.Learning;
using Statistle.Learning;

namespace Statistle.App.Tests;

/// <summary>
/// The PlusBook readiness round (2026-12-01): Learning Core 1.40.0 and the window rules the book lacked — W.8 (the path hides to the
/// left), W.10 (feedback about a page), W.11 (Fold the parts), W.12 (the Print tab), W.13 (the outcomes and the courses they meet on
/// each module's page) and W.14 (every screen fits 1280 × 720).
/// </summary>
public sealed class ReadinessTests
{
    private static string Egn3443()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !File.Exists(Path.Combine(dir, "Statistle.sln"))) dir = Path.GetDirectoryName(dir);
        return Path.Combine(dir ?? throw new InvalidOperationException("Statistle.sln not found"), "content", "egn3443");
    }

    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

    [Fact]
    public void W13_each_written_module_shows_the_courses_its_outcomes_meet_and_the_map_checks_clean()
    {
        var content = StatsContent.Load(Egn3443());
        Assert.Empty(content.Validate());   // the core's ContentValidator reads outcome-map.json too
        Assert.Equal(["EGN3443", "STA2023", "STA3032"], content.Package.OutcomeMap.Courses.Select(c => c.Code));   // STA3032 published 2026-12-01
        foreach (var m in content.Package.Modules)
        {
            var section = content.Package.OutcomeMarkdown(m);
            if (m.Status == ModuleStatus.ComingLater) Assert.Null(section);   // Part II, in development: no table yet
            else Assert.NotNull(section);
        }
        WpfHost.Run(() =>
        {
            var page = new CoursePage(content);
            var m8 = content.Package.Modules.Single(m => m.Number == 8);
            var md = page.ModuleMarkdown(m8);
            Assert.Contains("## The courses these outcomes meet", md, StringComparison.Ordinal);
            Assert.Contains("EGN3443", md, StringComparison.Ordinal);
            Assert.Contains("STA2023", md, StringComparison.Ordinal);
            Assert.Contains("8: Hypothesis testing", md, StringComparison.Ordinal);
            // after the outcomes, before the items
            Assert.True(md.IndexOf("## What you will be able to do", StringComparison.Ordinal) < md.IndexOf("## The courses these outcomes meet", StringComparison.Ordinal));
            Assert.True(md.IndexOf("## The courses these outcomes meet", StringComparison.Ordinal) < md.IndexOf("## The items in this module", StringComparison.Ordinal));
            // Part III meets the same guides; so do Part II's Modules 15 and 16 (written 2026-12-31). A module in development says nothing yet.
            Assert.Contains("## The courses these outcomes meet", page.ModuleMarkdown(content.Package.Modules.Single(m => m.Number == 24)), StringComparison.Ordinal);
            Assert.Contains("## The courses these outcomes meet", page.ModuleMarkdown(content.Package.Modules.Single(m => m.Number == 15)), StringComparison.Ordinal);
            Assert.Contains("## The courses these outcomes meet", page.ModuleMarkdown(content.Package.Modules.Single(m => m.Number == 16)), StringComparison.Ordinal);
            Assert.All(content.Package.Modules.Where(m => m.Status == ModuleStatus.ComingLater),
                m => Assert.DoesNotContain("The courses these outcomes meet", page.ModuleMarkdown(m), StringComparison.Ordinal));
        });
    }

    [Fact]
    public void W12_the_Print_tab_shows_the_whole_module_without_the_check_or_any_answer()
    {
        var content = StatsContent.Load(Egn3443());
        WpfHost.Run(() =>
        {
            var page = new CoursePage(content);
            var window = new Window { Content = page, Width = 1440, Height = 900, WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false };
            window.Show();
            try
            {
                var m9 = content.Package.Modules.Single(m => m.Number == 9);
                var first = m9.Items.First();
                page.Path.Select(first);
                WpfHost.Pump();
                Assert.Contains(page.PrintTab, page.ItemTabs.Items.Cast<TabItem>());
                page.ItemTabs.SelectedItem = page.PrintTab;
                WpfHost.Pump();
                var md = page.PrintView.Markdown;
                Assert.True(page.PrintView.Printable);
                Assert.StartsWith("# Module 9 · ", md, StringComparison.Ordinal);   // the core keeps "Module 9" together
                foreach (var item in m9.Items.Where(i => i.Kind != ItemKind.Assess))
                    Assert.Contains($"## {item.Number} {item.Title}", md, StringComparison.Ordinal);
                var check = m9.Items.Single(i => i.Kind == ItemKind.Assess);
                Assert.DoesNotContain($"## {check.Number} {check.Title}", md, StringComparison.Ordinal);
                Assert.Contains("## The courses these outcomes meet", md, StringComparison.Ordinal);
                Assert.Contains("### Worked example: ", md, StringComparison.Ordinal);
                Assert.Contains("**The results**", md, StringComparison.Ordinal);
                Assert.Contains("### Exercise: ", md, StringComparison.Ordinal);
                Assert.Contains("**Work out**", md, StringComparison.Ordinal);
                // No exercise's answer: each asked result prints as a blank, never its value.
                foreach (var item in m9.Items)
                    if (content.Find(item.Exercise) is { } task)
                        foreach (var expected in StatsTaskRunner.Build(task).Expected)
                            Assert.Contains($"- {expected.Label} ({CoursePrint.Precision(expected)}): ________", md, StringComparison.Ordinal);
                // A Python comment at the start of a line in a code block stays a comment (the core would move it down a heading level).
                Assert.Contains("\n# From summary statistics:", md, StringComparison.Ordinal);
                Assert.DoesNotContain("## From summary statistics:", md, StringComparison.Ordinal);
                // The book's widgets print as text: no [[…]] left.
                Assert.DoesNotContain("[[", md, StringComparison.Ordinal);

                // A module in development prints only a notice. Module 16 is written now, so this test's own copy of it is set back.
                var m16 = content.Package.Modules.Single(m => m.Number == 16);
                Assert.Null(ModulePrint.Notice(m16, CoursePrint.Options(content, _ => null)));
                m16.Status = ModuleStatus.ComingLater;
                Assert.Equal("*Module 16 is still being written, so there is nothing of it to print yet.*", ModulePrint.Notice(m16, CoursePrint.Options(content, _ => null)));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void W12_code_blocks_keep_their_comments()
    {
        // From Learning Core 1.40.1 the core prints a fenced block as written (plan E.1: CoursePrint.KeepCode is gone).
        var content = StatsContent.Load(Egn3443());
        var m15 = content.Package.Modules.Single(m => m.Number == 15);
        // The program's own Python and R ([[code: …]]) start with "# The observations" and similar comment lines.
        var md = CoursePrint.Markdown(content.Package, m15, CoursePrint.Options(content, id => content.Find(id) is { } t ? StatsTaskRunner.Build(t) : null));
        var inside = false;
        var comments = 0;
        foreach (var line in md.Split('\n'))
        {
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal)) { inside = !inside; continue; }
            if (!inside) continue;
            Assert.False(line.StartsWith("## ", StringComparison.Ordinal), "a code comment moved down a heading level: " + line);
            if (line.StartsWith("# ", StringComparison.Ordinal)) comments++;
        }
        Assert.True(comments > 0, "Module 15's code blocks have comments at the start of a line");
    }

    [Fact]
    public void W8_the_path_hides_to_the_left_and_W10_feedback_names_the_page()
    {
        var content = StatsContent.Load(Egn3443());
        string folder = Path.Combine(Path.GetTempPath(), "statistle-ready-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            WpfHost.Run(() =>
            {
                App.SetUpLearning();
                var store = new LearnerStore(folder, new LearnerFileOptions("Statistle", ".statprogress", "test", Environment.MachineName));
                var (ada, _) = store.Create("Ada Lovelace", null, "2468", DateTimeOffset.Now);
                var page = new CoursePage(content);
                var window = new Window { Content = page, Width = 1440, Height = 900, WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false };
                window.Show();
                try
                {
                    page.SignIn(ada);
                    WpfHost.Pump();
                    // W.8: Hide menu across the top of the path; the lavender strip at the left edge brings it back; kept for the learner.
                    Assert.True(page.IsMenuOpen);
                    Assert.False(page.MenuStrip.IsVisible);
                    Assert.Equal("◂ Hide menu", page.HideMenuButton.Content);
                    var treeWidth = page.PathTree.ActualWidth;
                    Assert.True(treeWidth > 100);
                    Click(page.HideMenuButton);
                    WpfHost.Pump();
                    Assert.False(page.IsMenuOpen);
                    Assert.True(page.MenuStrip.IsVisible);
                    Assert.False(page.PathTree.IsVisible);
                    Assert.Equal("folded", ada.Data.Preferences["pathPanel"]);
                    page.SignIn(null);           // nobody: the path open again
                    WpfHost.Pump();
                    Assert.True(page.IsMenuOpen);
                    page.SignIn(ada);            // Ada: as she left it
                    WpfHost.Pump();
                    Assert.False(page.IsMenuOpen);
                    Click(page.OpenMenuButton);
                    WpfHost.Pump();
                    Assert.True(page.IsMenuOpen);
                    Assert.True(page.PathTree.IsVisible);
                    Assert.Equal("open", ada.Data.Preferences["pathPanel"]);
                    page.ToggleMenu();          // F2 and Go ▸ Show or hide the menu
                    Assert.False(page.IsMenuOpen);
                    page.ToggleMenu();
                    Assert.True(page.IsMenuOpen);

                    // W.10, W.16 (3.5.0): feedback about the page on the item's Feedback tab, with the page's number.
                    var item = content.Package.Modules.Single(m => m.Number == 8).Items[2];
                    page.Path.Select(item);
                    WpfHost.Pump();
                    var url = page.FeedbackView.CurrentUrl();
                    Assert.StartsWith("https://softwareplus.ai/feedback/?program=statistle&version=", url, StringComparison.Ordinal);
                    Assert.Contains("&module=" + item.Number, url, StringComparison.Ordinal);
                    page.SignIn(null);           // not signed in: the Feedback tab is still there
                    page.Path.Select(item);
                    WpfHost.Pump();
                    page.ItemTabs.SelectedItem = page.FeedbackTab;
                    WpfHost.Pump();
                    Assert.True(page.FeedbackView.IsVisible);
                }
                finally { window.Close(); }
            });
        }
        finally
        {
            try { Directory.Delete(folder, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    [Fact]
    public void W14_the_window_fits_1280_by_680_and_help_steps_aside_for_the_page()
    {
        string folder = Path.Combine(Path.GetTempPath(), "statistle-fit-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            WpfHost.Run(() =>
            {
                Environment.SetEnvironmentVariable("STATISTLE_CONTENT", Egn3443());
                global::Learning.Wpf.ScreenFit.TestWorkArea = global::Learning.Wpf.ScreenFit.TargetWorkArea;
                var workspace = new ViewModels.WorkspaceViewModel(new WorkspaceSafetyTests.FakeDialogs(), Path.Combine(folder, "autosave"));
                var window = new MainWindow(workspace) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false };
                try
                {
                    // The first size fits the 1280 × 680 work area of a 1280 × 720 screen, and nothing asks for more.
                    Assert.True(window.Width <= 1280 && window.Height <= 680, $"{window.Width} × {window.Height}");
                    Assert.True(window.MinWidth <= 1280 && window.MinHeight <= 680);
                    window.Show();
                    global::Learning.Wpf.ScreenFit.Fit(window);
                    WpfHost.Pump();
                    Assert.True(window.ActualWidth <= 1280 && window.ActualHeight <= 680, $"{window.ActualWidth} × {window.ActualHeight}");
                    var course = window.CoursePage!;
                    window.ShowCourse();
                    WpfHost.Pump();
                    // Help steps aside by itself at this width, its strip stays; the path stays open.
                    Assert.True(course.HelpSteppedAside);
                    Assert.False(course.IsHelpOpen);
                    Assert.True(course.HelpStrip.IsVisible);
                    Assert.True(course.IsMenuOpen);
                    // An item's page keeps the room for its figures, and its tabs fit: Learn … Print all on screen.
                    var item = course.Path.ModuleNodes.First(n => n.Module!.Number == 2).Module!.Items[1];
                    course.Path.Select(item);
                    WpfHost.Pump();
                    Assert.True(course.ItemTabs.ActualWidth >= 700, $"{course.ItemTabs.ActualWidth}");
                    foreach (TabItem tab in course.ItemTabs.Items)
                    {
                        var right = tab.TranslatePoint(new Point(tab.ActualWidth, 0), course.ItemTabs).X;
                        Assert.True(right <= course.ItemTabs.ActualWidth + 1, $"{tab.Header} ends at {right}");
                    }
                    // Chosen again by the learner (F1), help comes back and stays, whatever the width.
                    course.ToggleHelp();
                    Assert.True(course.IsHelpOpen);
                    Assert.False(course.HelpSteppedAside);

                }
                finally
                {
                    window.Close();
                    global::Learning.Wpf.ScreenFit.TestWorkArea = null;
                    Environment.SetEnvironmentVariable("STATISTLE_CONTENT", null);
                }
            });
        }
        finally
        {
            try { Directory.Delete(folder, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }
}
