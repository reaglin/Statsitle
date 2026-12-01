using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Learning.Core.Content;

namespace Statistle.App.Learning;

/// <summary>
/// W.10, feedback about one page of the book (Ron, 2026-11-25, for every PlusBook; GeneralChemistry+ the model): the feedback form's
/// address with the module and page, <c>https://softwareplus.ai/feedback/?program=statistle&amp;version=2.2.0&amp;module=8.3</c> (module 8,
/// its item 3), so Ron sees at once which page a comment is about. Without a page it is Help ▸ Send feedback's address.
/// </summary>
public static class PageFeedback
{
    /// <summary>The form's address, about this page when <paramref name="page"/> is its number (8.3, 0.2), else the whole book.</summary>
    public static string Url(string? page) =>
        global::Learning.Wpf.Feedback.Url() + (string.IsNullOrWhiteSpace(page) ? "" : "&module=" + Uri.EscapeDataString(page.Trim()));
}

/// <summary>
/// The part of an item's My notes tab that sends feedback about this page (W.10): a line saying where it goes, a ticked
/// <b>Say which page: 8.3 …</b> and <b>Send feedback…</b>. It works signed in or not: feedback needs no progress file.
/// </summary>
public sealed class PageFeedbackBox : Border
{
    private readonly CheckBox _aboutPage = new() { IsChecked = true, Margin = new Thickness(0, 2, 0, 0) };
    private LearningItem? _item;

    /// <summary>Opens the form: the page's number, or null for the whole book.</summary>
    /// <summary>Opens the form (true when the browser opened).</summary>
    public Func<string?, bool> Send { get; set; } = _ => true;

    public Action<string> Status { get; set; } = _ => { };

    public PageFeedbackBox()
    {
        Padding = new Thickness(12, 8, 12, 10);
        BorderThickness = new Thickness(1);
        SetResourceReference(BackgroundProperty, "PanelBrush");
        SetResourceReference(BorderBrushProperty, "LineBrush");
        var heading = new TextBlock
        {
            Text = "Send feedback about this page", FontSize = 15, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 4), ToolTip = "Your comment on this page goes to the book's author",
        };
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        var lead = new TextBlock
        {
            Text = "Something wrong, unclear or missing on this page? Tell Dr. Ron Eaglin, who wrote the book. The feedback form opens in " +
                   "your browser; your name and email are up to you, and nothing from your progress file is sent.",
            TextWrapping = TextWrapping.Wrap, FontSize = 12.5, Margin = new Thickness(0, 0, 0, 4),
        };
        lead.SetResourceReference(TextBlock.ForegroundProperty, "MutedTextBrush");
        _aboutPage.ToolTip = "Ticked, the form is told which page this is (its module and item number), so your comment reaches the right place quickly. " +
                             "Untick it for feedback on the whole book.";
        var send = new Button
        {
            Content = "Send feedbac_k…", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 6, 0, 0),
            Padding = new Thickness(10, 3, 10, 3), ToolTip = "Opens the feedback form on softwareplus.ai in your browser",
        };
        send.Click += (_, _) => SendNow();
        var panel = new StackPanel();
        panel.Children.Add(heading);
        panel.Children.Add(lead);
        panel.Children.Add(_aboutPage);
        panel.Children.Add(send);
        Child = panel;
        AutomationProperties.SetName(this, "Send feedback about this page");
        Show(null);
    }

    /// <summary>The item on screen (null: no item, so the feedback is about the whole book).</summary>
    public void Show(LearningItem? item)
    {
        _item = item;
        _aboutPage.Content = item is null ? "Say which page" : $"Say which page: {item.Number} {item.Title}";
        _aboutPage.IsEnabled = item is not null;
    }

    /// <summary>The page the form will be told about, or null (for the tests).</summary>
    public string? PageNumber => _aboutPage.IsChecked == true ? _item?.Number : null;

    /// <summary>Say which page (for the tests).</summary>
    public CheckBox AboutPage => _aboutPage;

    public void SendNow()
    {
        if (!Send(PageNumber))
        {
            Status("The browser did not open, so the feedback form is not showing. The address is " + PageFeedback.Url(PageNumber) +
                   " — paste it into your browser, or use Help ▸ Send feedback.");
            return;
        }
        Status(PageNumber is not null && _item is not null
            ? $"The feedback form opened in your browser, about {_item.Number} {_item.Title}. Type your comment there and send it."
            : "The feedback form opened in your browser. Type your comment there and send it.");
    }
}
