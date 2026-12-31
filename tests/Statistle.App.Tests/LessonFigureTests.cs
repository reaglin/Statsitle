using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Statistle.App.Learning;
using Statistle.App.Plotting;
using Statistle.Learning;

namespace Statistle.App.Tests;

/// <summary>
/// 4.0.0: a lesson is in pages, and a page's figure is taken off the page and put back as the pages turn. It must be drawn each time
/// its page is shown (found 2026-12-31 in a Store picture: the frame was there and the plot was blank).
/// </summary>
public sealed class LessonFigureTests
{
    private static string Egn3443()
    {
        var dir = AppContext.BaseDirectory;
        while (dir is not null && !File.Exists(Path.Combine(dir, "Statistle.sln"))) dir = Path.GetDirectoryName(dir);
        return Path.Combine(dir ?? throw new InvalidOperationException("Statistle.sln not found"), "content", "egn3443");
    }

    [Fact]
    public void A_figure_is_drawn_whenever_its_page_is_turned_to()
    {
        var content = StatsContent.Load(Egn3443());
        WpfHost.Run(() =>
        {
            var page = new CoursePage(content);
            var window = new Window { Content = page, Width = 1600, Height = 1000, WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, ShowInTaskbar = false, ShowActivated = false };
            window.Show();
            try
            {
                var blank = new List<string>();
                var seen = 0;
                foreach (var id in new[] { "st.m9.two-sample", "st.m11.simple", "st.m15.factorial" })
                {
                    page.Path.Select(content.Package.FindItem(id)!);
                    Wait();
                    void Look(string way)
                    {
                        Wait();
                        foreach (var figure in page.LearnView.Document.Blocks.OfType<BlockUIContainer>().Select(b => b.Child).OfType<FigurePanel>())
                        {
                            seen++;
                            var ink = Ink(figure);
                            if (ink < 200) blank.Add($"{id} page {page.LearnView.PageIndex + 1}, {way}: {ink} colored pixels");
                        }
                    }
                    for (var k = 1; k < page.LearnView.PageCount; k++) { page.LearnView.ShowPage(k); Look("going on"); }
                    for (var k = page.LearnView.PageCount - 2; k >= 0; k--) { page.LearnView.ShowPage(k); Look("coming back"); }
                }
                Assert.True(seen >= 4, $"{seen} figures looked at");
                Assert.True(blank.Count == 0, string.Join(Environment.NewLine, blank));
            }
            finally { window.Close(); }
        });
    }

    /// <summary>A moment as a person gives it, not only the work already waiting.</summary>
    private static void Wait()
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(250), DispatcherPriority.Background, (_, _) => frame.Continue = false, Dispatcher.CurrentDispatcher);
        Dispatcher.PushFrame(frame);
        timer.Stop();
        WpfHost.Pump();
    }

    /// <summary>The pixels of the plot (without the buttons under it) that are not white or gray.</summary>
    private static int Ink(FigurePanel figure)
    {
        var plot = (FrameworkElement)figure.FindName("PlotView");
        var (w, h) = ((int)plot.ActualWidth, (int)plot.ActualHeight);
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, w, h));
            dc.DrawRectangle(new VisualBrush(plot), null, new Rect(0, 0, w, h));
        }
        var bitmap = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var pixels = new byte[w * h * 4];
        bitmap.CopyPixels(pixels, w * 4, 0);
        var ink = 0;
        for (var i = 0; i < pixels.Length; i += 4)
            if (Math.Max(pixels[i], Math.Max(pixels[i + 1], pixels[i + 2])) - Math.Min(pixels[i], Math.Min(pixels[i + 1], pixels[i + 2])) > 30) ink++;
        return ink;
    }
}
