using System.Windows;
using System.Windows.Controls;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Core.Progress;
using Learning.Wpf;
using Learning.Wpf.Controls;
using Learning.Wpf.Shell;

namespace Statistle.App.Learning;

/// <summary>
/// Learning Core 4 in the Course (4.0.0, Ron 2026-12-30): the lesson in pages with the bar that turns them; Next and Previous through every
/// page, example and question, "like a book taking the student through everything"; the writing lab; a module's Glossary and Outcomes; and
/// the Glossary as a window over the book, one of its Tools.
/// </summary>
public sealed partial class CoursePage
{
    private PagerBar _learnPager = null!;
    private readonly OutcomesPanel _outcomes = new();
    private readonly WordLabPanel _wordLab = new() { Visibility = Visibility.Collapsed };
    private Border _outcomesPage = new();
    private StepStops? _learnStops, _exampleStops, _exerciseStops;
    private int _examplePart;

    /// <summary>The bar under the lesson: Previous page, "Page 2 of 5 · heading", Next page (for the tests).</summary>
    public PagerBar LearnPager => _learnPager;

    /// <summary>The writing lab on the Laboratory tab (for the tests).</summary>
    public WordLabPanel WordLab => _wordLab;

    /// <summary>A module's Outcomes page (for the tests).</summary>
    public OutcomesPanel OutcomesView => _outcomes;

    private bool HasWritingLab => _item?.WordLab is not null;

    private bool OnQuestions => _item?.Quiz is not null && _content.Find(_item.Exercise) is null;

    /// <summary>The Learn tab's bar, made before the tab is (it turns the lesson's pages).</summary>
    private PagerBar BuildPager()
    {
        _learn.Paged = true;
        _learnPager = new PagerBar(_learn)
        {
            After = () => _item is not null ? _flow.After(LearningStep.Learn) : null,
            Before = () => _item is { } i && _path.PreviousInOrder(i) is { } p ? ($"item {p.Number}", _flow.StepPrevious) : null,
        };
        return _learnPager;
    }

    /// <summary>Called once, after the flow is made.</summary>
    private void InitializeStops()
    {
        _flow.Stops = StopsOf;
        _flow.Say = text => Status?.Invoke(text);
        _learn.PageChanged += () => { FitLearnFooter(); _flow.Update(); };
        _quiz.After = () => _flow.After(LearningStep.Exercise);
        _quiz.BeforeTab = () => _flow.Before(LearningStep.Exercise);
        _quiz.QuestionChanged += () => _flow.Update();
        // 4.0.0 (Ron, 2026-12-31): Previous and Next at the foot of every learning tab; questions one at a time have their own
        _flow.TurnsItself = step => step == LearningStep.Exercise && OnQuestions && _quiz.StopCount > 1;
        _flow.AddBars(_learnPager);
        _outcomes.Open = item => _path.Select(item);
        _wordLab.OpenTerm = entry => OpenGlossary()?.ShowTerm(entry);
        _wordLab.ShowExample = () => OpenExample(_exampleTitles.Count);
        LearningTheme.Apply(_quiz);   // it looks its colors up when it loads, which may be before it is on the screen
        LearningTheme.Apply(_outcomes);
        LearningTheme.Apply(_wordLab);
        _outcomesPage = new Border { Child = _outcomes, Padding = new Thickness(16, 12, 16, 8), Tag = "outcomes" };
        _latest = new(this);
    }

    /// <summary>The line under the bar gives way to the lesson, except beside I have read this.</summary>
    private void FitLearnFooter() =>
        _learnFooter.Visibility = _learn.PageCount > 1 && _read.Visibility != Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;

    private IStepStops? StopsOf(LearningStep step) => step switch
    {
        LearningStep.Learn => _learnStops ??= new(() => _learn.PageCount, () => _learn.PageIndex, i => $"page {i + 1}",
            i => { if (i == 0) _learn.OpenAt(0); else _learn.ShowPage(i); }, () => _learn.OpenAt(int.MaxValue)),
        LearningStep.Example => _exampleStops ??= new(() => _exampleTitles.Count, () => _examplePart,
            i => HasWritingExample && i == _exampleTitles.Count - 1 ? "finished writing answer" : $"example {i + 1}", ShowExamplePart),
        LearningStep.Exercise => _exerciseStops ??= new(() => OnQuestions ? _quiz.StopCount : 1, () => OnQuestions ? _quiz.QuestionIndex : 0,
            i => OnQuestions ? $"question {i + 1}" : "exercise", i => { if (OnQuestions) _quiz.ShowQuestion(i); }, null,
            () => OnQuestions && _quiz.HasUncheckedAnswers
                ? $"Your answers in {_item!.Number} are not checked yet: Previous goes back to them, then press Check my answers." : null),
        _ => null,
    };

    // ---- The writing lab: questions to answer in writing with the item's key terms ------------------------------------------

    private bool HasWritingExample => _item?.WordLab?.Example is not null;

    /// <summary>The Laboratory tab: the writing lab, with instructors' labs under it; or their page, when the item has none.</summary>
    private void ShowLaboratory(LearningItem item, IReadOnlyList<Contribution> contributed)
    {
        var writing = item.WordLab is not null;
        _wordLab.Visibility = writing ? Visibility.Visible : Visibility.Collapsed;
        _lab.Visibility = !writing || contributed.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        Grid.SetRow(_lab, writing ? 1 : 0);
        _lab.MaxHeight = writing ? 260 : double.PositiveInfinity;
        if (!writing) _wordLab.Forget();
        else if (_wordLab.Item != item) _wordLab.Show(item, _content.Package.Glossary, _session?.Data, Save);
    }

    // ---- A module's Outcomes ----------------------------------------------------------------------------------------------

    private void ShowModuleOutcomes(LearningModule module)
    {
        var kept = KeepNoteDraft();
        _item = null;
        _outcomes.Show(module);
        _right.Content = _outcomesPage;
        ScreenHelp("a module's outcomes",
            "What you will be able to do when you finish the module. Choose an outcome to read what it means and how you show it, and to see the items that teach it; press one to open it.");
        Status?.Invoke((kept is null ? "" : kept + " ") + $"Module {module.Number}: what you will be able to do, and the items that teach it.");
    }

    // ---- The Glossary: a window over the book -----------------------------------------------------------------------------

    // the shelf is the program's, so its Glossary asks for the Course when it is opened (one per UI thread: tests build several)
    [ThreadStatic] private static WeakReference<CoursePage>? _latest;

    /// <summary>For the tests only: places a tool's window before it is shown (off the desktop).</summary>
    public static Action<Window>? PlaceTool { get; set; }

    /// <summary>Makes the Glossary's window, for the Tools (App.SetUpLearning).</summary>
    public static Window CreateGlossary()
    {
        if (_latest is null || !_latest.TryGetTarget(out var course)) throw new InvalidOperationException("The Glossary needs the Course.");
        var w = new GlossaryWindow("Statistics+", () => course._content.Package, course.OpenFromGlossary);
        LearningTheme.Apply(w);   // without the course's colors its page is black (Ron, 2026-12-31: "too dark")
        if (Window.GetWindow(course) is { IsLoaded: true } book)
        {
            w.Icon = book.Icon;
            w.Owner = book;
            w.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            w.ShowActivated = book.ShowActivated;
        }
        PlaceTool?.Invoke(w);
        return w;
    }

    private static GlossaryWindow? OpenGlossary() => ToolShelf.Open(GlossaryWindow.ToolId) as GlossaryWindow;

    /// <summary>The Glossary over the book: at a term (a key term in a lesson was clicked), or the whole book's. The lesson stays where it was.</summary>
    public void ShowGlossary(GlossaryEntry? entry = null)
    {
        if (OpenGlossary() is not { } w) return;
        if (entry is null) w.ShowBook(); else w.ShowTerm(entry);
    }

    /// <summary>Whether the Course can be read now: not while "Who is learning?" covers it (set by the window).</summary>
    public Func<bool> CanOpenItems { get; set; } = () => true;

    /// <summary>The Glossary opened an item: the window shows the Course.</summary>
    public event Action? CourseRequested;

    private string? OpenFromGlossary(LearningItem item, GlossaryEntry entry)
    {
        if (!CanOpenItems()) return "Sign in first, in the book's window. Then an item number opens its lesson.";
        CourseRequested?.Invoke();
        OpenItem(item);
        Status?.Invoke($"{item}: the key term “{entry.Term}” is marked with a dotted underline where it is first used.");
        if (ToolShelf.OpenWindow(GlossaryWindow.ToolId) is { } glossary) glossary.Owner = null;   // it steps behind the lesson it opened
        if (Window.GetWindow(this) is { } book)
        {
            if (book.WindowState == WindowState.Minimized) book.WindowState = WindowState.Normal;
            if (book.ShowActivated) book.Activate();
        }
        return null;
    }

    /// <summary>The questions draw their figures as the pages do.</summary>
    private sealed class Figures(CoursePage page) : IMarkdownWidgetRenderer
    {
        public UIElement? Render(WidgetTag widget) => page.WidgetElement(widget);
    }
}
