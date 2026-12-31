using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Statistle.App.Learning;

namespace Statistle.App.Tests;

/// <summary>
/// The Glossary looks as in every PlusBook (Ron, 2026-12-31): its button is first in Course Tools and purple, and its window paints its own
/// light page (without the course's colors it was black). STATISTLE_GLOSSARY_SHOTS = a folder also saves pictures of both.
/// </summary>
public sealed class GlossaryLookTests
{
    private static readonly Color Purple = Color.FromRgb(0x6B, 0x2F, 0xA0);

    [Fact]
    public void The_Glossary_is_first_and_purple_and_its_window_is_light()
    {
        var shots = Environment.GetEnvironmentVariable("STATISTLE_GLOSSARY_SHOTS");
        var dir = AppContext.BaseDirectory;
        while (!File.Exists(Path.Combine(dir!, "Statistle.sln"))) dir = Path.GetDirectoryName(dir);
        Environment.SetEnvironmentVariable("STATISTLE_CONTENT", Path.Combine(dir!, "content", "egn3443"));
        var temp = Directory.CreateTempSubdirectory("statistle-glossary").FullName;
        WpfHost.Run(() =>
        {
            App.SetUpLearning();
            var workspace = new ViewModels.WorkspaceViewModel(new WorkspaceSafetyTests.FakeDialogs(), temp);
            var window = new MainWindow(workspace) { Width = 1300, Height = 900, WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false };
            CoursePage.PlaceTool = w => { w.WindowStartupLocation = WindowStartupLocation.Manual; w.Left = w.Top = -32000; w.ShowInTaskbar = false; w.ShowActivated = false; };
            try
            {
                window.Show();
                window.ShowLearnerScreen();
                WpfHost.Pump();
                foreach (var e in Find<Expander>(window).ToList()) e.IsExpanded = true;
                WpfHost.Pump();
                var button = Find<Button>(window).Single(b => b.Name == "GlossaryButton");
                Assert.Same(button, ((Panel)button.Parent).Children[0]);
                Assert.Equal(Purple, ((SolidColorBrush)button.Background).Color);
                Assert.Equal(Colors.White, ((SolidColorBrush)button.Foreground).Color);
                Draw(window, shots, "start.png");

                window.CoursePage!.ShowGlossary();
                WpfHost.Pump();
                var glossary = global::Learning.Wpf.ToolShelf.OpenWindow(global::Learning.Wpf.GlossaryWindow.ToolId)!;
                var picture = Draw(glossary, shots, "glossary.png");
                var pixel = new byte[4];
                foreach (var (x, y) in new[] { (600, 400), (5, 5), (picture.PixelWidth / 2, 45) })
                {
                    picture.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
                    Assert.True(pixel.All(v => v > 230), $"({x}, {y}) is {string.Join(",", pixel)}: nothing or something dark is painted there.");
                }
                glossary.Close();
            }
            finally
            {
                CoursePage.PlaceTool = null;
                window.Close();
            }
        });
    }

    private static IEnumerable<T> Find<T>(DependencyObject o) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(o); i++)
        {
            var c = VisualTreeHelper.GetChild(o, i);
            if (c is T t) yield return t;
            foreach (var x in Find<T>(c)) yield return x;
        }
    }

    private static RenderTargetBitmap Draw(Window w, string? folder, string name)
    {
        w.UpdateLayout();
        var content = (FrameworkElement)w.Content;
        var b = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight, 96, 96, PixelFormats.Pbgra32);
        var d = new DrawingVisual();
        using (var g = d.RenderOpen()) g.DrawRectangle(new VisualBrush(content) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top }, null, new Rect(0, 0, content.ActualWidth, content.ActualHeight));
        b.Render(d);
        if (string.IsNullOrEmpty(folder)) return b;
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(b));
        using var f = File.Create(Path.Combine(folder, name));
        png.Save(f);
        return b;
    }
}
