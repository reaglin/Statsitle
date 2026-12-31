using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Learning.Core.Content;
using Statistle.App.Learning;
using Statistle.Learning;

namespace Statistle.App.Tests;

/// <summary>
/// Astra review 2026-12-19: Statsitle-VIS-001, the picture of paired windows drawn on 10.2's Learn page and named for a screen reader;
/// Statsitle-UX-001, the Course button keeps naming the lesson a copied task came from.
/// </summary>
public sealed class IllustrationAndReturnTests
{
    private static string Egn3443()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !File.Exists(Path.Combine(dir, "Statistle.sln"))) dir = Path.GetDirectoryName(dir);
        return Path.Combine(dir ?? throw new InvalidOperationException("Statistle.sln not found"), "content", "egn3443");
    }

    [Fact]
    public void The_paired_windows_picture_draws_with_its_words_and_falls_back_to_them()
    {
        var content = StatsContent.Load(Egn3443());
        var item = content.Package.FindItem("st.m10.designs")!;
        var tag = Widgets.In(item.Learn).Single(w => w.Name == "illustration");
        var says = ModulePrint.Says(tag.Argument)!;
        WpfHost.Run(() =>
        {
            var page = new CoursePage(content);
            // the core draws it (4.0.0) from the package's images folder, with its words and the AI note; without the picture, the words
            static IEnumerable<DependencyObject> In(DependencyObject root) =>
                LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>().SelectMany(c => In(c).Prepend(c));
            Assert.NotNull(page);
            var lesson = new MarkdownView { Markdown = $"[[illustration: {tag.Argument}]]" };
            var image = Assert.Single(In(lesson.Document).OfType<Image>());
            Assert.Contains(In(lesson.Document), d => AutomationProperties.GetName(d).Contains(says, StringComparison.Ordinal));
            Assert.NotNull(image.Source);
            Assert.Contains(In(lesson.Document).OfType<TextBlock>(), t => t.Text.Contains("AI-generated", StringComparison.Ordinal));

            var gone = new MarkdownView { ContentFolder = Path.GetTempPath(), Markdown = $"[[illustration: {tag.Argument}]]" };
            Assert.Empty(In(gone.Document).OfType<Image>());
            Assert.Contains(In(gone.Document).OfType<TextBlock>(), t => t.Text.Contains(says, StringComparison.Ordinal));
        });
    }

    [Fact]
    public void After_a_task_is_copied_the_Course_button_names_the_lesson_until_the_Course_is_back()
    {
        string folder = Path.Combine(Path.GetTempPath(), "statistle-return-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            WpfHost.Run(() =>
            {
                Environment.SetEnvironmentVariable("STATISTLE_CONTENT", Egn3443());
                var dialogs = new WorkspaceSafetyTests.FakeDialogs();
                dialogs.Answers.Enqueue(ViewModels.UnsavedChoice.Discard);
                var workspace = new ViewModels.WorkspaceViewModel(dialogs, Path.Combine(folder, "autosave"));
                var window = new MainWindow(workspace) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false };
                try
                {
                    window.Show();
                    WpfHost.Pump();
                    var course = window.CoursePage!;
                    var content = window.Course!;
                    var item = content.Package.FindItem("st.m10.designs")!;
                    course.OpenItem(item);
                    WpfHost.Pump();
                    var courseButton = (RadioButton)window.FindName("CourseMode");

                    var built = StatsTaskRunner.Build(content.Find(item.Example)!);
                    typeof(MainWindow).GetMethod("OpenTaskInWorkbench", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(window, [built]);
                    WpfHost.Pump();
                    Assert.Equal("◂ Course: back to 10.2", courseButton.Content);
                    Assert.Equal($"Course, back to 10.2 {item.Title}", AutomationProperties.GetName(courseButton));

                    workspace.Status = "Something else happened in the Workbench.";   // the status line moves on; the button keeps the way back
                    Assert.Equal("◂ Course: back to 10.2", courseButton.Content);

                    window.ShowCourse();
                    WpfHost.Pump();
                    Assert.Equal("Course", courseButton.Content);
                    Assert.Equal("Course", AutomationProperties.GetName(courseButton));
                }
                finally
                {
                    window.Close();
                    Assert.False(window.IsVisible);   // the copied task is unsaved work: a "Cancel" would leave the window open for the next test
                    Environment.SetEnvironmentVariable("STATISTLE_CONTENT", null);
                }
            });
        }
        finally
        {
            try { Directory.Delete(folder, recursive: true); } catch (IOException) { }
        }
    }
}
