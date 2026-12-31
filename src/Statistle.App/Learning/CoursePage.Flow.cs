using System.Windows;
using System.Windows.Controls;
using Learning.Core.Content;
using Learning.Wpf.Shell;

namespace Statistle.App.Learning;

/// <summary>
/// Learning Core 3.5's parts in the Course (3.5.0 on Learning Core 3.6.1, Ron 2026-12-16; LearningCore docs/OWN-WINDOW-3.5.md): the
/// item's tabs in three groups, each its own color (W.21); Next and Previous through the learning tabs to the next item (Learn →
/// Example → Exercise → Laboratory → Review → the next item's Learn, a tab with nothing on it skipped); and instructors' contributions,
/// bundled and read live from softwareplus.ai, on the tabs they were written for (W.22).
/// </summary>
public sealed partial class CoursePage
{
    private LearningTabs _flow = null!;
    private readonly ContributedStrip _exampleStrip = new(LearningStep.Example) { Margin = new Thickness(0, 4, 0, 0) };
    private readonly ContributedStrip _exerciseStrip = new(LearningStep.Exercise) { Margin = new Thickness(0, 4, 0, 0) };
    private ContributionCatalog _contributions = ContributionCatalog.Empty, _bundledContributions = ContributionCatalog.Empty;
    private string _learnBase = "";
    private bool _hasExercise;
    private string _exerciseNoneHeader = "Exercise –";
    private TabItem? _lastTab;
    private WrapPanel _nav = null!;
    private bool _liveRead;

    /// <summary>The tab groups and the flow (W.21); for the tests.</summary>
    public LearningTabs Flow => _flow;

    /// <summary>The contributions shown now (the live copy when it was read, otherwise the bundled one).</summary>
    public ContributionCatalog Contributions => _contributions;

    /// <summary>The strips under the Example and the Exercise (W.22); for the tests.</summary>
    public ContributedStrip ExampleStrip => _exampleStrip;

    public ContributedStrip ExerciseStrip => _exerciseStrip;

    /// <summary>The Laboratory and Review tabs (for the tests).</summary>
    public TabItem LabTab => _labTab;

    public TabItem ReviewTab => _reviewTab;

    /// <summary>The Laboratory page as shown (for the tests).</summary>
    public string LabMarkdownShown => _lab.Markdown;

    /// <summary>The Review page as shown (for the tests).</summary>
    public string ReviewMarkdownShown => _review.Markdown;

    /// <summary>Previous and Next above the tabs (for the tests).</summary>
    public Button PreviousButton => _previous;

    public Button NextButton => _next;

    /// <summary>Opens an item as choosing it in the path does, even when its row is not made yet (for the tests).</summary>
    public void OpenItem(LearningItem item)
    {
        _path.Select(item);
        if (_item != item) ShowItem(item);
    }

    /// <summary>Called once from the constructor, after the tabs exist.</summary>
    private void InitializeFlow()
    {
        _flow = new LearningTabs(_tabs,
            new Dictionary<LearningStep, TabItem>
            {
                [LearningStep.Learn] = _learnTab, [LearningStep.Example] = _exampleTab, [LearningStep.Laboratory] = _labTab,
                [LearningStep.Exercise] = _exerciseTab, [LearningStep.Review] = _reviewTab,
            },
            [_referenceTab, _resourcesTab], _next, _previous, new TopicFlow(this))
        {
            TopicWord = "item",   // the book calls its topics items
        };
        _flow.ApplyGroups(Resources);
        // What the item has, whatever its tab's words say: the book's own, or an instructor's contribution.
        _flow.HasStep = step => step switch
        {
            LearningStep.Example => _exampleTitles.Count > 0 || Contributed("example") > 0,
            LearningStep.Laboratory => HasWritingLab || Contributed("laboratory") > 0,
            LearningStep.Exercise => _hasExercise || Contributed("exercise") > 0,
            _ => true,
        };
        // Alt+Page Down / Page Up a step, Ctrl+Shift+Page Down / Page Up a whole item (the Go menu names no tab keys).
        _flow.AddKeys(this);
        _itemPage.SizeChanged += (_, _) => _nav.MaxWidth = Math.Max(340, _itemPage.ActualWidth * 0.5);
        _bundledContributions = _contributions = _content.Package.Contributions;
        Loaded += async (_, _) =>
        {
            if (_liveRead) return;
            _liveRead = true;
            await ReadLiveContributionsAsync();
        };
    }

    private int Contributed(string tab) => _item is { } item ? _contributions.For(item.Id, tab).Count : 0;

    /// <summary>Ctrl+1 to Ctrl+9 and Ctrl+Shift+F: a tab by its name, when an item is open and the tab shows.</summary>
    private void ShowTab(TabItem tab)
    {
        if (_item is null || _right.Content != _itemPage || tab.Visibility != Visibility.Visible) return;
        _tabs.SelectedItem = tab;
        if (tab == _feedbackTab) Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, _feedback.FocusFirst);
    }

    /// <summary>The Feedback tab's page: the item, and the tab the learner came from (Send feedback… and Contribute… name it).</summary>
    private void RefreshFeedback()
    {
        var from = _lastTab is { } t && _item is not null ? TabName(t) : null;
        _feedback.ShowItem(_item?.Number, _item?.Title, _item?.Id, from);
    }

    /// <summary>A tab's name for the feedback and contribution forms: the learning step's ("example"), or the tab's words.</summary>
    private string TabName(TabItem tab)
    {
        if (_flow?.StepOf(tab) is { } step) return step.ToString();
        var text = tab.Header as string ?? "";
        var cut = text.IndexOfAny(['(', '–']);
        return (cut > 0 ? text[..cut] : text).Trim();
    }

    /// <summary>The Course's path as LearningTabs sees it: the items in the path's order.</summary>
    private sealed class TopicFlow(CoursePage page) : ITopicFlow
    {
        public bool ShowingTopic => page._item is not null && page._right.Content == page._itemPage;

        public (string Number, string Title)? NextTopic =>
            page._item is { } i && page._path.NextInOrder(i) is { } n ? (n.Number, n.Title) : null;

        public (string Number, string Title)? PreviousTopic =>
            page._item is { } i && page._path.PreviousInOrder(i) is { } p ? (p.Number, p.Title) : null;

        public bool OpenTopic(bool next)
        {
            if (page._item is not { } i || (next ? page._path.NextInOrder(i) : page._path.PreviousInOrder(i)) is not { } target) return false;
            // as choosing it in the path does (the path and the page agree); a row not made yet chose nothing, so the item opens directly
            page._path.Select(target);
            if (page._item != target || !ShowingTopic) page.ShowItem(target);
            // a new module begins: say so, as its own page is passed by (UX review 3.5.0)
            if (page._item == target && target.Module != i.Module)
                page.Status?.Invoke($"Module {target.Module.Number} · {target.Module.Title} begins with {target}. Its page, with what it teaches, is in the path on the left.");
            return page._item == target && ShowingTopic;
        }
    }

    /// <summary>
    /// The Review tab (3.5.0): Learning Core's flow always ends an item at Review, and the book has no review pages of its own, so the
    /// tab sums up the item from what the book has: the outcomes it serves, how to check yourself, and where the module check is; an
    /// instructor's review questions follow it.
    /// </summary>
    private string ReviewMarkdown(LearningItem item)
    {
        var md = new System.Text.StringBuilder($"# Review: {item.Number} {item.Title}\n\n");
        var outcomes = item.Module.Outcomes.Where(o => item.Objectives.Contains(o.Id, StringComparer.OrdinalIgnoreCase)).ToList();
        if (item.Kind == ItemKind.Assess || outcomes.Count == 0) outcomes = [.. item.Module.Outcomes];
        if (outcomes.Count > 0)
        {
            md.Append(item.Kind == ItemKind.Assess ? $"## What Module {item.Module.Number} teaches you to do\n\n" : "## What this item helps you do\n\n");
            foreach (var o in outcomes) md.Append("- ").Append(o.Text).Append('\n');
            md.Append('\n');
        }
        md.Append("## Check yourself\n\n");
        // a reading is complete only when the learner says so: Next passes it by (UX review 3.5.0)
        if (item.CompletesByReading && Progress.StateOf(item) != global::Learning.Core.Progress.ItemState.Complete)
            md.Append("- **Not complete yet:** this item is complete when you press **I have read this** on the Learn tab (Ctrl+1).\n");
        if (item.Kind == ItemKind.Assess)
            md.Append("- Answer the questions on the Exercise tab (Ctrl+3); a wrong answer says which item to look at again.\n")
              .Append("- When the check is complete, **Hand in a progress report** (top right) makes the signed PDF your instructor may ask for.\n");
        else
        {
            md.Append("- Say in your own words what the Learn tab (Ctrl+1) showed, then look back to see what you missed.\n");
            if (_content.Find(item.Exercise) is not null)
                md.Append("- Work the Exercise (Ctrl+3) without looking at the Example; check it by hand, or in Python or R.\n");
            else if (item.Quiz is not null)
                md.Append("- Answer the questions on the Exercise tab (Ctrl+3) without looking back.\n");
            if (item.Module.Items.FirstOrDefault(i => i.Kind == ItemKind.Assess && i.Covers.Contains(item.Id, StringComparer.OrdinalIgnoreCase)) is { } check)
                md.Append($"- The module check, **{check.Number} {check.Title}**, asks about this item.\n");
            md.Append(_session is null
                ? "- Sign in (Learner ▸ Sign in) to keep notes: then right-click a paragraph of the lesson to keep one for the next time you review.\n"
                : "- Right-click a paragraph of the lesson to keep a note for the next time you review (My notes, Ctrl+8).\n");
        }
        md.Append("\n*Instructors who teach with the book can contribute review questions for this item: Feedback tab ▸ Contribute….*");
        return md.ToString();
    }

    // ---- Instructors' contributions (W.22) ---------------------------------------------------------------
    // Accepted contributions are read from the book's contributions.json on softwareplus.ai when the computer is online (the last copy
    // read is kept for when it is not), else the copy bundled in the book; each is shown on its tab under "Contributed by instructors",
    // credited and licensed: Learn, Laboratory and Review at the end of the page, Example and Exercise in a folding strip under them.

    /// <summary>Puts a catalog in place, as the live read does (null keeps the bundled one), and shows it on the item open now.</summary>
    public void UseContributions(ContributionCatalog? live)
    {
        _contributions = ContributionCatalog.Prefer(live, _bundledContributions);
        if (_item is { } item && _right.Content == _itemPage) ApplyContributions(item);
    }

    private async Task ReadLiveContributionsAsync()
    {
        try
        {
            var live = await global::Learning.Wpf.ContributionsFeed.LoadAsync(global::Learning.Wpf.LearningProgram.SiteFolder);
            if (live is null || !IsLoaded) return;
            UseContributions(live);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { /* the bundled copy stays */ }
    }

    /// <summary>The item's pages with its contributions added; a tab says "–" (nothing here) only when nobody has added anything.</summary>
    private void ApplyContributions(LearningItem item)
    {
        _learn.Markdown = _learnBase + ContributionCatalog.Markdown(_contributions.For(item.Id, "learn"));
        var labs = _contributions.For(item.Id, "laboratory");
        // the student first, then the instructor (UX review 3.5.0)
        _lab.Markdown = (labs.Count > 0 ? "# Laboratory\n"
            : "# Laboratory\n\nNo laboratory exercise for this item. Your instructor may give you lab work in your course's own materials.\n\n" +
              "*Instructors who teach with the book: you can contribute laboratory or other exercises from the Feedback tab (Contribute…).*") +
            ContributionCatalog.Markdown(labs);
        ShowLaboratory(item, labs);
        _labTab.Header = labs.Count > 0 || item.WordLab is not null ? "Laboratory" : "Laboratory –";
        _flow.SetTip(_labTab, item.WordLab is not null ? "Questions to answer in writing with this item's key terms (Ctrl+4)" : labs.Count > 0 ? "Work outside the book for this item, contributed by an instructor who teaches with the book (Ctrl+4)"
            : "No laboratory exercise for this item; an instructor may contribute one from the Feedback tab (Ctrl+4)");
        _review.Markdown = ReviewMarkdown(item) + ContributionCatalog.Markdown(_contributions.For(item.Id, "review"));
        var examples = _contributions.For(item.Id, "example");
        var exercises = _contributions.For(item.Id, "exercise");
        _exampleStrip.Show(examples);
        _exerciseStrip.Show(exercises);
        // a page with nothing of the book's own but an instructor's example or exercise is a step of the flow
        // and its body says where the contribution is, not that there is none (UX review 3.5.0)
        if (_exampleTitles.Count == 0)
        {
            _exampleTab.Header = examples.Count > 0 ? "Example" : "Example –";
            _example.ShowMessage(examples.Count > 0 ? "This item's example was contributed by an instructor: open Contributed by instructors below."
                : item.Kind == ItemKind.Assess ? "A module check has no example of its own: each item it covers has its own."
                : "This item has no example to try. Its Learn tab has the figures and tables that go with it.");
        }
        if (!_hasExercise)
        {
            _exerciseTab.Header = exercises.Count > 0 ? "Exercise" : _exerciseNoneHeader;
            _exerciseNone.Markdown = exercises.Count > 0
                ? "## An exercise from an instructor\n\nThis item's exercise was contributed by an instructor who teaches with the book: open **Contributed by instructors** below. " +
                  "It is not checked by Statistics+; the item is complete when you press **I have read this** on the Learn tab."
                : "## No exercise for this item\n\nThis item is complete when you have read it: press **I have read this** on the Learn tab.";
            _flow.SetTip(_exerciseTab, exercises.Count > 0 ? "An exercise contributed by an instructor, under the page (Ctrl+3)"
                : "This item has no exercise: it is complete when you have read it (Ctrl+3)");
        }
        // a dash on a tab means nothing for this item (in the path it means in development): a screen reader says so in words
        foreach (var tab in new[] { _exampleTab, _labTab, _exerciseTab })
            System.Windows.Automation.AutomationProperties.SetName(tab, tab.Header is string h && h.EndsWith(" –", StringComparison.Ordinal)
                ? h[..^2] + ", nothing for this item" : tab.Header as string ?? "");
        _flow.Update();
    }
}
