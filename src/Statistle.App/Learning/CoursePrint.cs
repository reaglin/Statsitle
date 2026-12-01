using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Learning.Core.Content;
using Statistle.Core.Code;
using Statistle.Core.Plotting;
using Statistle.Learning;

namespace Statistle.App.Learning;

/// <summary>
/// W.12, the Print tab (Ron, 2026-11-30; Learning Core 1.39's shared <c>PrintPanel</c> and <c>ModulePrint</c>, PLUSBOOK-FEATURES.md
/// item 10, "Adopting W.12"): the whole module as text, to print or to save. The core leaves out the module check and every answer; this
/// book gives each item's worked example (its data, every result and where the figures and code are), its exercise as it is set (the
/// data and the results asked for, never their values), and prints its own widgets: a task's data and results as tables, its Python
/// and R as code, a figure by its title, an example to try by what it does.
/// </summary>
public static partial class CoursePrint
{
    /// <summary>The book's print options; <paramref name="built"/> builds (and caches) a task by its id.</summary>
    public static ModulePrintOptions Options(StatsContent content, Func<string, BuiltTask?> built) => new()
    {
        MathAsText = s => s,   // no typed {{math}} in this book: the text prints as written
        Figure = w => Figure(w, content, built),
        Example = item => content.Find(item.Example) is { } t && built(t.Id) is { } b ? Example(b) : null,
        Exercise = item => content.Find(item.Exercise) is { } t && built(t.Id) is { } b ? Exercise(b) : null,
    };

    /// <summary>
    /// The module as printable Markdown: the core's page, with each fenced code block put back as written (the core's page moves
    /// every line that starts with # down a heading level, and a Python or R comment at the start of a line is not a heading).
    /// </summary>
    public static string Markdown(ContentPackage package, LearningModule module, ModulePrintOptions options) =>
        KeepCode(ModulePrint.Markdown(package, module, options));

    /// <summary>Inside a ``` fence, a line the core turned from "# comment" into "## comment" goes back to one #.</summary>
    public static string KeepCode(string markdown)
    {
        var lines = markdown.Split('\n');
        var inside = false;
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].TrimStart().StartsWith("```", StringComparison.Ordinal)) { inside = !inside; continue; }
            if (inside) lines[i] = MovedHeading().Replace(lines[i], "# ");
        }
        return string.Join('\n', lines);
    }

    [GeneratedRegex(@"^#{2,4} ")]
    private static partial Regex MovedHeading();

    /// <summary>The book's widgets as printed lines; null for one the core prints by itself.</summary>
    public static IEnumerable<string>? Figure(WidgetTag w, StatsContent content, Func<string, BuiltTask?> built)
    {
        if (w.Name.Equals("try", StringComparison.OrdinalIgnoreCase))
        {
            var title = TrySpec.Parse(w.Argument, out _) is { } spec && content.Find(spec.TaskId) is { } task ? task.Title : null;
            return ["", "*An example to try (on the Example tab in Statistics+" + (title is null ? "" : ", from " + title) +
                        "): change its values and watch the results and the figure change.*", ""];
        }
        if (!StatsContent.WidgetNames.Contains(w.Name.ToLowerInvariant()) || w.Name is "example" or "see-example") return null;
        var (id, number) = StatsContent.WidgetArgument(w.Argument);
        if (built(id) is not { } b) return ["", "*A figure (drawn in Statistics+).*", ""];
        switch (w.Name.ToLowerInvariant())
        {
            case "figure":
                var figures = b.Analysis is IHasFigures drawable ? drawable.Figures(null) : [];
                var name = number >= 1 && number <= figures.Count && figures[number - 1].Title.Length > 0 ? figures[number - 1].Title : null;
                return ["", name is null ? "*A figure (drawn in Statistics+).*" : $"*Figure: {name} (drawn in Statistics+).*", ""];
            case "data":
                return ["", .. DataLines(b), ""];
            case "results":
                return ["", .. ResultLines(b), ""];
            case "code":
                return ["", .. CodeLines(b), ""];
            default:
                return null;
        }
    }

    /// <summary>The worked example: the situation, the data, every result, and where its figures and code are.</summary>
    public static PrintedTask Example(BuiltTask b)
    {
        var md = new StringBuilder();
        if (b.Task.Intro.Trim().Length > 0) md.AppendLine(b.Task.Intro.Trim()).AppendLine();
        md.AppendLine("**The data**").AppendLine();
        foreach (var line in DataLines(b)) md.AppendLine(line);
        md.AppendLine().AppendLine($"**The results** ({b.Analysis.Title})").AppendLine();
        foreach (var line in ResultLines(b)) md.AppendLine(line);
        md.AppendLine().Append("*Its figures, and the Python and R that give the same numbers, are on the Example tab in Statistics+.*");
        return new PrintedTask(b.Task.Title, md.ToString());
    }

    /// <summary>The exercise as it is set: the situation, the data, and the results asked for, never their values.</summary>
    public static PrintedTask Exercise(BuiltTask b)
    {
        var md = new StringBuilder();
        if (b.Task.Intro.Trim().Length > 0) md.AppendLine(b.Task.Intro.Trim()).AppendLine();
        md.AppendLine("**The data**").AppendLine();
        foreach (var line in DataLines(b)) md.AppendLine(line);
        if (b.Expected.Count > 0)
        {
            md.AppendLine().AppendLine("**Work out**").AppendLine();
            foreach (var e in b.Expected) md.AppendLine("- " + e.Label + " (" + Precision(e) + "): ________");
        }
        return new PrintedTask(b.Task.Title, md.ToString().TrimEnd());
    }

    /// <summary>A task's data as a Markdown table (a column per variable), or the values it starts from.</summary>
    public static IEnumerable<string> DataLines(BuiltTask b)
    {
        var columns = TaskWorkspace.DataColumns(b);
        if (columns.Count == 0)
        {
            var given = TaskWorkspace.GivenValues(b);
            if (given.Count == 0) { yield return "*No data table: the numbers it starts from are in the text above.*"; yield break; }
            yield return "| Given | Value |";
            yield return "|---|---|";
            foreach (var (label, value) in given) yield return $"| {Cell(label)} | {Cell(value)} |";
            yield break;
        }
        var rowLabels = TaskWorkspace.RowLabels(b);
        yield return "| " + (rowLabels is null ? "#" : "Row") + " | " + string.Join(" | ", columns.Select(c => Cell(c.Name))) + " |";
        yield return "|---|" + string.Concat(columns.Select(_ => "---:|"));
        var decimals = columns.Select(c => c.Values.Select(Decimals).DefaultIfEmpty(0).Max()).ToList();
        var rows = columns.Max(c => c.Values.Length);
        for (var r = 0; r < rows; r++)
        {
            var name = rowLabels is not null && r < rowLabels.Count ? rowLabels[r] : (r + 1).ToString(CultureInfo.CurrentCulture);
            yield return $"| {Cell(name)} | " + string.Join(" | ", columns.Select((c, k) =>
                r < c.Values.Length ? c.Values[r].ToString("F" + decimals[k], CultureInfo.CurrentCulture) : "")) + " |";
        }
    }

    /// <summary>Every result the analysis shows (as the Example tab lists them), as a table.</summary>
    public static IEnumerable<string> ResultLines(BuiltTask b)
    {
        yield return "| Result | Value |";
        yield return "|---|---|";
        foreach (var property in Statistle.Core.Methods.MethodScope.VisibleProperties(b.Analysis).Where(p => p.IsResult && !p.Hidden))
        {
            var shown = b.Analysis.Display(property);
            if (shown.Length == 0 || shown == "—") continue;
            var unit = Statistle.Core.Units.UnitSystem.BaseUnit(property.Unit).Label;
            yield return $"| {Cell(property.Label)} | {Cell(shown + (unit.Length > 0 ? " " + unit : ""))} |";
        }
    }

    /// <summary>The analysis's Python and R, each as a fenced block.</summary>
    public static IEnumerable<string> CodeLines(BuiltTask b)
    {
        foreach (var (language, fence, name) in new[] { (CodeLanguage.Python, "python", "Python"), (CodeLanguage.R, "r", "R") })
        {
            if (StatsContent.Code(b, language) is not { Length: > 0 } code) continue;
            yield return $"**{name}**";
            yield return "";
            yield return "```" + fence;
            foreach (var line in code.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd().Split('\n')) yield return line;
            yield return "```";
            yield return "";
        }
    }

    /// <summary>How an answer is to be written, as the Exercise tab's box says it: its unit and the decimals it needs.</summary>
    public static string Precision(ExpectedResult e)
    {
        var unit = Statistle.Core.Units.UnitSystem.BaseUnit(e.Property.Unit).Label;
        var how = e.Property.Decimals <= 0 ? "a whole number" : e.Tolerance < 0.005 ? "at least three decimals" : "two decimals";
        return unit.Length > 0 ? unit + ", " + how : how;
    }

    private static string Cell(string text) => text.Replace("|", "/", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);

    private static int Decimals(double value)
    {
        for (var d = 0; d < 6; d++)
            if (Math.Abs(value - Math.Round(value, d)) < 1e-9) return d;
        return 6;
    }
}
