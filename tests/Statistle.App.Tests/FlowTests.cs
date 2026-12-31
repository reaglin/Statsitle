using System.IO;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Wpf.Shell;
using Statistle.App.Learning;
using Statistle.Learning;

namespace Statistle.App.Tests;

/// <summary>
/// 3.5.0 on Learning Core 3.6.1 (Ron 2026-12-16, LearningCore docs/OWN-WINDOW-3.5.md): the Course with the 3.5 parts — the tabs in
/// flow order and in three groups (W.21), Next and Previous through an item into the next, instructors' contributions on their tabs
/// and in the strips under the Example and the Exercise, and Contribute… (W.22). Every window opens off-screen.
/// </summary>
public sealed class FlowTests
{
    static FlowTests() => Environment.SetEnvironmentVariable("PLUSBOOK_OFFLINE", "1");   // no live read of contributions.json here

    private static string Egn3443()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !File.Exists(Path.Combine(dir, "Statistle.sln"))) dir = Path.GetDirectoryName(dir);
        return Path.Combine(dir ?? throw new InvalidOperationException("Statistle.sln not found"), "content", "egn3443");
    }

    private static readonly Lazy<StatsContent> Content = new(() => StatsContent.Load(Egn3443()));

    /// <summary>The Course in a window off-screen, with a learner signed in.</summary>
    private static (CoursePage Page, Window Window, string Folder) Open()
    {
        App.SetUpLearning();
        var folder = Path.Combine(Path.GetTempPath(), "statistle-flow-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var store = new LearnerStore(folder, new LearnerFileOptions("Statistle", ".statprogress", "test", Environment.MachineName));
        var (ada, _) = store.Create("Ada Lovelace", null, "2468", DateTimeOffset.Now);
        var page = new CoursePage(Content.Value);
        var window = new Window
        {
            Content = page, Width = 1440, Height = 900, WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000,
            ShowInTaskbar = false, ShowActivated = false,
        };
        window.Show();
        page.SignIn(ada);
        WpfHost.Pump();
        return (page, window, folder);
    }

    private static void Close((CoursePage Page, Window Window, string Folder) open)
    {
        open.Window.Close();
        try { Directory.Delete(open.Folder, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
    }

    /// <summary>An item with a worked example and an exercise, followed by another item of its module.</summary>
    private static LearningItem ItemWithExampleAndExercise() =>
        Content.Value.Package.Modules.First(m => m.Number == 2).Items
            .First(i => i.Example is not null && i.Exercise is not null && i.Module.Items.IndexOf(i) + 1 < i.Module.Items.Count);

    private static void Press(Button b)
    {
        Assert.True(b.IsEnabled, $"{b.Content} is off");
        ((IInvokeProvider)new ButtonAutomationPeer(b).GetPattern(PatternInterface.Invoke)!).Invoke();
        WpfHost.Pump();
    }

    private static void Key(CoursePage page, Key key, ModifierKeys modifiers)
    {
        var binding = page.InputBindings.OfType<KeyBinding>().Single(b => b.Key == key && b.Modifiers == modifiers);
        binding.Command.Execute(null);
        WpfHost.Pump();
    }

    private static string Words(TabItem t) => (string)t.Header;

    [Fact]
    public void The_tabs_are_in_flow_order_in_three_groups_and_Ctrl_3_is_Exercise()
    {
        WpfHost.Run(() =>
        {
            var open = Open();
            var page = open.Page;
            try
            {
                var tabs = page.ItemTabs.Items.OfType<TabItem>().ToList();
                Assert.Equal(["Learn", "Example", "Exercise", "Laboratory", "Review", "Reference", "Resources", "My notes", "Feedback", "Print"],
                    tabs.Select(Words));
                foreach (var t in tabs.Take(5)) Assert.Equal(TabGroup.Learning, page.Flow.GroupOf(t));
                foreach (var t in tabs.Skip(5).Take(2)) Assert.Equal(TabGroup.Instructor, page.Flow.GroupOf(t));
                foreach (var t in tabs.Skip(7)) Assert.Equal(TabGroup.Utility, page.Flow.GroupOf(t));
                // color is never the only sign: each tooltip starts with its group's name
                Assert.StartsWith("For learning: ", (string)tabs[2].ToolTip);
                Assert.StartsWith("Course and references: ", (string)tabs[5].ToolTip);
                Assert.StartsWith("Your notes and tools: ", (string)page.FeedbackTab.ToolTip);

                var item = ItemWithExampleAndExercise();
                page.Path.Select(item);
                WpfHost.Pump();
                Assert.Same(item, page.CurrentItem);
                // the item's writing lab makes the Laboratory a step (4.0.0: every written item has one); Review sums the item up
                Assert.Equal(Visibility.Visible, page.ReviewTab.Visibility);
                Assert.Equal("Laboratory", Words(page.LabTab));
                Assert.Equal(Visibility.Visible, page.WordLab.Visibility); // and the "No laboratory exercise" page is put away
                Assert.True(page.Flow.HasStep(LearningStep.Laboratory));
                // Ctrl+3 is Exercise and Ctrl+4 Laboratory, in the flow's order; Ctrl+Shift+F the Feedback tab
                Key(page, System.Windows.Input.Key.D3, ModifierKeys.Control);
                Assert.Equal("Exercise", Words((TabItem)page.ItemTabs.SelectedItem));
                Key(page, System.Windows.Input.Key.D4, ModifierKeys.Control);
                Assert.Same(page.LabTab, page.ItemTabs.SelectedItem);
                Key(page, System.Windows.Input.Key.D9, ModifierKeys.Control);
                Assert.Same(page.PrintTab, page.ItemTabs.SelectedItem);
                Key(page, System.Windows.Input.Key.F, ModifierKeys.Control | ModifierKeys.Shift);
                Assert.Same(page.FeedbackTab, page.ItemTabs.SelectedItem);
                Key(page, System.Windows.Input.Key.D5, ModifierKeys.Control);
                Assert.Same(page.ReviewTab, page.ItemTabs.SelectedItem);
                // an item's own tooltips keep their group's name and say the new shortcut
                Assert.StartsWith("For learning: ", (string)tabs[2].ToolTip);
                Assert.Contains("(Ctrl+3)", (string)tabs[2].ToolTip, StringComparison.Ordinal);
            }
            finally { Close(open); }
        });
    }

    [Fact]
    public void Next_goes_through_an_items_learning_tabs_into_the_next_and_Previous_comes_back()
    {
        WpfHost.Run(() =>
        {
            var open = Open();
            var page = open.Page;
            try
            {
                var item = Content.Value.Package.FindItem("st.m2.central-tendency")!;
                var after = item.Module.Items[item.Module.Items.IndexOf(item) + 1];
                page.Path.Select(item);
                WpfHost.Pump();
                var learn = (TabItem)page.ItemTabs.Items[0];
                var example = (TabItem)page.ItemTabs.Items[1];
                var exercise = (TabItem)page.ItemTabs.Items[2];
                Assert.Same(learn, page.ItemTabs.SelectedItem);
                // every page of the lesson, then every example (Ron, 2026-12-30)
                Assert.True(page.LearnView.PageCount > 1);
                Assert.Equal("Next: page 2 ▸", page.NextButton.Content);
                for (var k = 1; k < page.LearnView.PageCount; k++) { Press(page.NextButton); Assert.Equal(k, page.LearnView.PageIndex); }
                Assert.Equal("Next: Example ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Same(example, page.ItemTabs.SelectedItem);
                Assert.Equal(0, page.ExampleParts.SelectedIndex);
                for (var k = 1; k < page.ExampleTitles.Count; k++) { Press(page.NextButton); Assert.Equal(k, page.ExampleParts.SelectedIndex); }

                Assert.Equal("Next: Exercise ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Same(exercise, page.ItemTabs.SelectedItem);
                Assert.Equal("Next: Laboratory ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Same(page.LabTab, page.ItemTabs.SelectedItem);
                Assert.Equal("Next: Review ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Same(page.ReviewTab, page.ItemTabs.SelectedItem);
                // after the Review: the next item, on its Learn tab
                Assert.Equal($"Next item: {after.Number} ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Same(after, page.CurrentItem);
                Assert.Same(learn, page.ItemTabs.SelectedItem);
                // Previous from Learn: back to the item before, on its last step
                Assert.Equal($"◂ Previous item: {item.Number}", page.PreviousButton.Content);
                Press(page.PreviousButton);
                Assert.Same(item, page.CurrentItem);
                Assert.Same(page.ReviewTab, page.ItemTabs.SelectedItem);
                Assert.Equal("◂ Previous: Laboratory", page.PreviousButton.Content);
                // from a tab outside the flow, Previous goes back to the learning tab shown last
                page.ItemTabs.SelectedItem = page.NotesTab;
                WpfHost.Pump();
                Assert.Equal("◂ Back to: Review", page.PreviousButton.Content);
                Press(page.PreviousButton);
                Assert.Same(page.ReviewTab, page.ItemTabs.SelectedItem);
                // Ctrl+Shift+Page Down goes a whole item from any tab
                page.ItemTabs.SelectedItem = page.PrintTab;
                WpfHost.Pump();
                page.Flow.GoToTopic(next: true, atEnd: false);
                WpfHost.Pump();
                Assert.Same(after, page.CurrentItem);
                Assert.Same(learn, page.ItemTabs.SelectedItem);
            }
            finally { Close(open); }
        });
    }

    [Fact]
    public void A_contributed_example_shows_in_the_strip_and_Contribute_names_the_item_and_the_tab()
    {
        WpfHost.Run(() =>
        {
            var open = Open();
            var page = open.Page;
            try
            {
                var item = ItemWithExampleAndExercise();
                page.Path.Select(item);
                WpfHost.Pump();
                Assert.Equal(0, page.ExampleStrip.Count);
                Assert.Equal(0, page.ExerciseStrip.Count);

                var catalog = ContributionCatalog.Parse($$"""
                    { "program": "statistle", "contributions": [
                      { "id": "c1", "kind": "example", "item": "{{item.Id}}", "title": "Our plant's gauge data", "body": "Worked on our line.",
                        "contributor": { "name": "Ana Ruiz", "institution": "Valencia College" } },
                      { "id": "c2", "kind": "laboratory", "item": "{{item.Id}}", "title": "A lab with dice", "body": "Roll them forty times." },
                      { "id": "c3", "kind": "explanation", "item": "{{item.Id}}", "title": "Another way to see it", "body": "Think of it so." },
                      { "id": "c4", "kind": "review", "item": "{{item.Id}}", "title": "Three questions", "body": "What is s?" }
                    ] }
                    """);
                page.UseContributions(catalog);
                WpfHost.Pump();
                Assert.Equal(1, page.ExampleStrip.Count);
                Assert.Equal(0, page.ExerciseStrip.Count);
                Assert.Contains("Another way to see it", page.LearnView.Markdown, StringComparison.Ordinal);
                Assert.Contains("Contributed by instructors", page.LabMarkdownShown, StringComparison.Ordinal);
                Assert.Equal("Laboratory", Words(page.LabTab));
                Assert.True(page.Flow.HasStep(LearningStep.Laboratory));
                Assert.Contains("Three questions", page.ReviewMarkdownShown, StringComparison.Ordinal);
                // the strip sits under the example, on the Example tab
                var example = (TabItem)page.ItemTabs.Items[1];
                Assert.True(IsInside(page.ExampleStrip, (DependencyObject)example.Content));
                page.ItemTabs.SelectedItem = example;
                WpfHost.Pump();
                Assert.True(page.ExampleStrip.IsVisible);
                page.ShowExamplePart(page.ExampleTitles.Count - 1);
                Assert.Equal("Next: Exercise ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Equal("Next: Laboratory ▸", page.NextButton.Content);
                page.ItemTabs.SelectedItem = example;

                // Contribute… from the Feedback tab names the item and the tab the learner came from
                page.ItemTabs.SelectedItem = page.FeedbackTab;
                WpfHost.Pump();
                var url = page.FeedbackView.ContributeUrl();
                Assert.StartsWith("https://softwareplus.ai/contribute/?program=statistle&version=4.0.0", url, StringComparison.Ordinal);
                Assert.Contains("&item=" + Uri.EscapeDataString(item.Id), url, StringComparison.Ordinal);
                Assert.Contains("&tab=example", url, StringComparison.Ordinal);
                Assert.Contains("&module=" + item.Number, page.FeedbackView.CurrentUrl(), StringComparison.Ordinal);

                // another item: nothing contributed there, the standing lines again and no Review
                page.Path.Select(item.Module.Items[item.Module.Items.IndexOf(item) + 1]);
                WpfHost.Pump();
                Assert.Equal(0, page.ExampleStrip.Count);
                Assert.DoesNotContain("Three questions", page.ReviewMarkdownShown, StringComparison.Ordinal);
                Assert.Contains("## Check yourself", page.ReviewMarkdownShown, StringComparison.Ordinal);
                Assert.DoesNotContain("Contributed by instructors", page.LabMarkdownShown, StringComparison.Ordinal);
                // a module check has no laboratory: "–", and the page invites one
                page.Path.Select(item.Module.Items.First(i => i.Kind == ItemKind.Assess));
                WpfHost.Pump();
                Assert.Equal("Laboratory –", Words(page.LabTab));
                Assert.Contains("No laboratory exercise for this item.", page.LabMarkdownShown, StringComparison.Ordinal);
                Assert.Contains("you can contribute laboratory or other exercises from the Feedback tab (Contribute…)", page.LabMarkdownShown, StringComparison.Ordinal);
                Assert.False(page.Flow.HasStep(LearningStep.Laboratory));
                // a dash on a tab is said in words (in the path it means "in development")
                Assert.Equal("Laboratory, nothing for this item", System.Windows.Automation.AutomationProperties.GetName(page.LabTab));
            }
            finally { Close(open); }
        });
    }

    private static bool IsInside(DependencyObject child, DependencyObject ancestor)
    {
        for (var d = child; d is not null; d = VisualTreeHelper.GetParent(d) ?? LogicalTreeHelper.GetParent(d))
            if (ReferenceEquals(d, ancestor)) return true;
        return false;
    }

    /// <summary>
    /// W.14 at 1280 × 720 in the whole window: every tab's words on one row inside the control, for an item with the longest headers
    /// (several examples, questions); a picture of it when STATISTLE_FLOW_SHOTS names a folder.
    /// </summary>
    [Fact]
    public void The_tabs_fit_on_one_row_at_1280_by_720()
    {
        string folder = Path.Combine(Path.GetTempPath(), "statistle-flowfit-" + Guid.NewGuid().ToString("N"));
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
                    window.Show();
                    global::Learning.Wpf.ScreenFit.Fit(window);
                    WpfHost.Pump();
                    var course = window.CoursePage!;
                    window.ShowCourse();
                    WpfHost.Pump();
                    // the window's own content (the path finds its items by reference)
                    var package = new { AllItems = course.Path.ModuleNodes.SelectMany(n => n.Module!.Items).ToList() };
                    // the widest headers: several examples ("Examples (3)") and questions ("Exercise (questions)"), and an item with notes
                    var items = new[]
                    {
                        package.AllItems.Where(i => i.Module.Number > 0 && i.Quiz is not null && i.Kind != ItemKind.Assess).First(),
                        package.AllItems.Where(i => i.Module.Number > 0).OrderByDescending(i => ExamplePages.Split(i.Learn).Examples.Count).First(),
                        package.AllItems.First(i => i.Module.Number > 0 && i.Kind == ItemKind.Assess),
                    };
                    foreach (var item in items)
                    {
                        course.Path.Select(item);
                        WpfHost.Pump();
                        if (course.CurrentItem != item) course.OpenItem(item);   // a row in a folded part is not made yet
                        WpfHost.Pump();
                        Assert.Same(item, course.CurrentItem);
                        var tabs = course.ItemTabs.Items.OfType<TabItem>().Where(t => t.Visibility == Visibility.Visible).ToList();
                        var top = tabs[0].TranslatePoint(new Point(0, 0), course.ItemTabs).Y;
                        foreach (var tab in tabs)
                        {
                            var at = tab.TranslatePoint(new Point(tab.ActualWidth, 0), course.ItemTabs);
                            Assert.True(at.X <= course.ItemTabs.ActualWidth + 1, $"{item.Number}: {tab.Header} ends at {at.X}");
                            Assert.True(Math.Abs(at.Y - top) < 3, $"{item.Number}: {tab.Header} is on a second row");
                        }
                        // Previous and Next stay on the page, beside the title
                        Assert.True(course.NextButton.IsVisible);
                        if (Environment.GetEnvironmentVariable("STATISTLE_FLOW_SHOTS") is { Length: > 0 } shots)
                        {
                            Directory.CreateDirectory(shots);
                            var bitmap = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                            bitmap.Render((Visual)window.Content);
                            var png = new PngBitmapEncoder();
                            png.Frames.Add(BitmapFrame.Create(bitmap));
                            using var file = File.Create(Path.Combine(shots, $"flow-1280-{item.Number}.png"));
                            png.Save(file);
                        }
                    }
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

    [Fact]
    public void Next_goes_through_each_question_with_hints_on_practice_and_none_on_a_check()
    {
        WpfHost.Run(() =>
        {
            var open = Open();
            var page = open.Page;
            try
            {
                var all = Content.Value.Package.AllItems.ToList();
                var practice = all.First(i => i.Kind != ItemKind.Assess && i.Quiz?.Questions.Count > 1 && i.Quiz.Questions.Any(q => QuizHints.For(q).Count > 0));
                page.OpenItem(practice);
                WpfHost.Pump();
                page.ItemTabs.SelectedIndex = 2;
                WpfHost.Pump();
                Assert.Equal("Next: question 2 ▸", page.NextButton.Content);
                Press(page.NextButton);
                Assert.Equal(1, page.QuizView.QuestionIndex);
                Assert.Contains(practice.Quiz!.Questions, q => page.QuizView.HintButton(q.Id) is not null);

                var check = all.First(i => i.Kind == ItemKind.Assess && i.Quiz is not null);
                page.OpenItem(check);
                WpfHost.Pump();
                Assert.False(page.QuizView.OfferHints);
                Assert.DoesNotContain(check.Quiz!.Questions, q => page.QuizView.HintButton(q.Id) is not null);
            }
            finally { Close(open); }
        });
    }

    [Fact]
    public void A_modules_Glossary_opens_over_the_page_and_its_Outcomes_list_the_items_that_teach_them()
    {
        WpfHost.Run(() =>
        {
            var open = Open();
            var page = open.Page;
            CoursePage.PlaceTool = t => { t.WindowStartupLocation = WindowStartupLocation.Manual; t.Left = t.Top = -32000; t.ShowInTaskbar = t.ShowActivated = false; };
            try
            {
                var module = Content.Value.Package.Modules.First(m => m.Number == 2);
                page.OpenItem(module.Items[0]);
                WpfHost.Pump();
                var row = page.Path.NodeOf(module)!;
                LearningPath.Choose(row.Children.Single(c => c.IsModuleGlossary));
                WpfHost.Pump();
                Assert.NotNull(global::Learning.Wpf.ToolShelf.OpenWindow("glossary"));
                Assert.Same(module.Items[0], page.CurrentItem);   // the lesson stays, and its row is chosen again
                Assert.True(page.Path.NodeOf(module.Items[0])!.IsSelected);

                LearningPath.Choose(row.Children.Single(c => c.IsModuleOutcomes));
                WpfHost.Pump();
                Assert.Null(page.CurrentItem);
                Assert.NotNull(page.OutcomesView.Selected);
                Assert.NotEmpty(page.OutcomesView.Topics);
                page.OutcomesView.ShowAbout();   // Learning Core 4.0.5 (Ron, 2026-12-31): what the levels mean, first in the list
                WpfHost.Pump();
                Assert.True(page.OutcomesView.ShowsAbout);
            }
            finally
            {
                global::Learning.Wpf.ToolShelf.CloseAll();
                CoursePage.PlaceTool = null;
                Close(open);
            }
        });
    }

    [Fact]
    public void A_writing_lab_keeps_what_is_written_and_its_finished_answer_is_the_last_example()
    {
        WpfHost.Run(() =>
        {
            var open = Open();
            var page = open.Page;
            try
            {
                var item = Content.Value.Package.FindItem("st.m1.descriptive")!;
                page.OpenItem(item);
                WpfHost.Pump();
                Assert.Equal("Laboratory", Words(page.LabTab));
                Assert.True(page.Flow.HasStep(LearningStep.Laboratory));
                Assert.Equal("A finished writing answer", page.ExampleTitles[^1]);
                page.ItemTabs.SelectedIndex = 1;
                page.ShowExamplePart(page.ExampleTitles.Count - 1);
                WpfHost.Pump();
                Assert.True(page.WritingPart!.IsVisible);
                Assert.Contains("interquartile range", page.WritingPart.Markdown, StringComparison.Ordinal);
                Assert.Equal("Next: Exercise ▸", page.NextButton.Content);
                Press(page.NextButton);
                Press(page.NextButton);
                Assert.Same(page.LabTab, page.ItemTabs.SelectedItem);
                Assert.Equal(2, page.WordLab.Boxes.Count);
                page.WordLab.Boxes[0].Text = "The median is 3 hours.";

                // another item, then back; and signed out, nothing of it stays
                page.OpenItem(Content.Value.Package.FindItem("st.m2.central-tendency")!);
                WpfHost.Pump();
                page.OpenItem(item);
                WpfHost.Pump();
                Assert.Equal("The median is 3 hours.", page.WordLab.Boxes[0].Text);
                page.SignIn(null);
                page.OpenItem(item);
                WpfHost.Pump();
                Assert.All(page.WordLab.Boxes, b => Assert.Equal("", b.Text));
            }
            finally { Close(open); }
        });
    }
}
