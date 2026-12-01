using System.ComponentModel;
using System.Globalization;
using System.Text;
using MathNet.Numerics.Distributions;
using Statistle.Core.Code;
using Statistle.Core.Document;
using Statistle.Core.Domain;
using Statistle.Core.Methods;
using Statistle.Core.Methods.Inference;
using Statistle.Core.Persistence;
using Statistle.Core.Plotting;
using Statistle.Core.Units;

namespace Statistle.Core.Analyses;

public enum FactorialTerms
{
    [Description("Every interaction")]
    All = 0,

    [Description("Main effects and two-factor interactions")]
    UpToTwoFactor,

    [Description("Main effects only")]
    MainEffects,
}

/// <summary>
/// Module 15 (Part II): a two-level factorial experiment, full (2^k) or fractional (2^(k−p)) — the effects of the factors
/// and their interactions from the contrasts, their analysis of variance when there are error degrees of freedom, and
/// Lenth's method when there are none; the defining relation, the aliases and the resolution of a fraction.
/// </summary>
[StatistleHelp(
    "Two-level factorial design (Module 15): each factor is run at a low and a high level, and every combination (or a " +
    "regular fraction of them) is run. Lay the runs out as rows of a data table: a column per factor holding its setting " +
    "(the real values, or −1 and +1) and a column for the response. The program codes each factor −1 (low) and +1 (high), " +
    "estimates each main effect and interaction as the mean response at + minus the mean at −, and — when runs were " +
    "replicated, or higher interactions are pooled — tests each effect with F against the error mean square. With no " +
    "error degrees of freedom (one run per combination, every interaction in the model) it uses Lenth's pseudo standard " +
    "error to say which effects stand out from the noise. A fraction is recognised from the runs: its defining relation, " +
    "its aliases (effects it cannot tell apart) and its resolution are listed. The Code tab writes the contrasts in numpy " +
    "and the same fit with statsmodels' OLS, and R's lm and anova.")]
public sealed class FactorialDesign : Analysis, IHasFigures, IUsesProject, IHasChoices, ILinksTo, IReportsProblem, ICodeSource
{
    private string _table = string.Empty;
    private string _factors = string.Empty;
    private string _response = string.Empty;
    private FactorialTerms _terms = FactorialTerms.All;
    private double _alpha = 0.05;
    private string _effectOf = string.Empty;

    private int _k;
    private int _runs;
    private int _replicates;
    private string _design = string.Empty;
    private string _factorKey = string.Empty;
    private string _definingRelation = string.Empty;
    private string _aliasStructure = string.Empty;
    private string _effectTable = string.Empty;
    private string _activeEffects = string.Empty;
    private double _grandMean = double.NaN;
    private double _chosenEffect = double.NaN;
    private double _chosenCoefficient = double.NaN;
    private double _chosenSs = double.NaN;
    private double _chosenF = double.NaN;
    private double _chosenP = double.NaN;
    private double _rSquared = double.NaN;
    private double _ssTotal = double.NaN;
    private double _ssError = double.NaN;
    private double _dfError = double.NaN;
    private double _msError = double.NaN;
    private double _effectSe = double.NaN;
    private double _lenthPse = double.NaN;
    private double _lenthMargin = double.NaN;
    private double _lenthSimultaneous = double.NaN;

    public FactorialDesign()
    {
        Name = "Two-level factorial";
        Recalculate();
    }

    public override string Title => "Two-level factorial design";

    public override string Summary => "2^k and fractional factorials: effects, interactions, ANOVA or Lenth's method, aliases (Module 15)";

    public override ToolKind Kind => ToolKind.FreeStanding;

    public override int Order => 52;

    public override bool ResultsBeside => true;

    [StatistleIgnore]
    public StatistleDocument? Project { get; set; }

    [StatistleIgnore]
    public string? Problem { get; private set; }

    [StatistleIgnore]
    public FactorialResult? Result { get; private set; }

    /// <summary>The factor columns analysed, in order, and the response.</summary>
    [StatistleIgnore]
    public (IReadOnlyList<DataColumn> Factors, DataColumn Response)? Columns { get; private set; }

    // ── Entries ───────────────────────────────────────────────────────────────

    [StatistleProperty(Label = "Data table", Role = VariableRole.Input,
        Help = "The table of runs: one row per run, a column per factor and a column for the response.")]
    public string Table
    {
        get => _table;
        set => SetProperty(ref _table, TableId(value));
    }

    [StatistleProperty(Label = "Factor columns", Role = VariableRole.Input,
        Help = "The factors' column names, separated by commas, in the order they get the letters A, B, C … ('Temperature, " +
               "Pressure, Time'). Each column holds exactly two values: the factor's low and high setting (−1 and +1 work " +
               "too). Leave blank to use every column except the response.")]
    public string Factors
    {
        get => _factors;
        set => SetProperty(ref _factors, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Response column", Role = VariableRole.Input,
        Help = "The measured result of each run.")]
    public string Response
    {
        get => _response;
        set => SetProperty(ref _response, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Terms in the model", Role = VariableRole.Design,
        Help = "Which effects to estimate. Every interaction uses all the runs' information on effects (with one run per " +
               "combination nothing is left for error, and Lenth's method judges the effects). Leaving out the higher " +
               "interactions pools them into error — sensible when three-factor and higher interactions are expected to " +
               "be negligible, as they usually are (the sparsity-of-effects principle).")]
    public FactorialTerms Terms
    {
        get => _terms;
        set => SetProperty(ref _terms, value);
    }

    [StatistleProperty(Label = "Significance level (α)", Decimals = 3, Unit = ValueKind.Probability, Role = VariableRole.Input, Min = 0.0001, Max = 0.5,
        Help = "The level for the F-tests of the effects; 0.05 is usual. Lenth's margins always use 5 %: changing α does not move them.")]
    public double Alpha
    {
        get => _alpha;
        set => SetProperty(ref _alpha, value);
    }

    [StatistleProperty(Label = "Effect to read", Role = VariableRole.Input,
        Help = "Optional: one effect, by its letters ('A', 'AC', 'ABC') or by its factors' names joined with * " +
               "('Temperature*Time'). Its estimate, coefficient, sum of squares and test are then shown as numbers below. " +
               "An effect aliased with another reads that alias's estimate.")]
    public string EffectOf
    {
        get => _effectOf;
        set => SetProperty(ref _effectOf, value ?? string.Empty);
    }

    // ── Results ───────────────────────────────────────────────────────────────

    [StatistleProperty(Label = "Factors (k)", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Calculated,
        Help = "How many factors the design varies.")]
    public int K
    {
        get => _k;
        set => SetProperty(ref _k, value);
    }

    [StatistleProperty(Label = "Runs (N)", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Calculated,
        Help = "How many runs (rows) were analysed: the combinations times the replicates.")]
    public int Runs
    {
        get => _runs;
        set => SetProperty(ref _runs, value);
    }

    [StatistleProperty(Label = "Replicates (n)", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Calculated,
        Help = "How many times each combination of levels was run.")]
    public int Replicates
    {
        get => _replicates;
        set => SetProperty(ref _replicates, value);
    }

    [StatistleProperty(Label = "Design", Role = VariableRole.Output,
        Help = "The design the runs make: a full 2^k factorial or a 2^(k−p) fraction with its resolution, and the replicates.")]
    public string Design
    {
        get => _design;
        set => SetProperty(ref _design, value);
    }

    [StatistleProperty(Label = "Factor letters", Role = VariableRole.Calculated,
        Help = "The letter each factor goes by in the effects, and its low (−1) and high (+1) setting.")]
    public string FactorKey
    {
        get => _factorKey;
        set => SetProperty(ref _factorKey, value);
    }

    [StatistleProperty(Label = "Defining relation", Role = VariableRole.Output,
        Help = "For a fraction, the words whose column is the same in every run (I = ABCD): the generator and its " +
               "products. Multiply an effect by a word to find its alias. A full factorial has none.")]
    public string DefiningRelation
    {
        get => _definingRelation;
        set => SetProperty(ref _definingRelation, value);
    }

    [StatistleProperty(Label = "Aliases", Role = VariableRole.Output,
        Help = "Effects the fraction cannot tell apart, because their columns are the same (A = BCD): each estimate below is " +
               "really the sum of the effects in its alias chain. A full factorial has none.")]
    public string AliasStructure
    {
        get => _aliasStructure;
        set => SetProperty(ref _aliasStructure, value);
    }

    [StatistleProperty(Label = "Effects", Role = VariableRole.Output,
        Help = "One line per effect in the model: the effect (mean at + minus mean at −), the coefficient (half the effect, " +
               "the slope on the coded column), the sum of squares, its share of the total variation, F and p (when there " +
               "is error to test against), and its aliases.")]
    public string EffectTable
    {
        get => _effectTable;
        set => SetProperty(ref _effectTable, value);
    }

    [StatistleProperty(Label = "Effects judged active", Role = VariableRole.Output,
        Help = "The effects that stand out: p < α by the F-test, or beyond Lenth's margin of error when there is no error to test against.")]
    public string ActiveEffects
    {
        get => _activeEffects;
        set => SetProperty(ref _activeEffects, value);
    }

    [StatistleProperty(Label = "Grand mean", Decimals = 4, Role = VariableRole.Calculated,
        Help = "The mean response over all the runs: the intercept of the coded model.")]
    public double GrandMean
    {
        get => _grandMean;
        set => SetProperty(ref _grandMean, value);
    }

    [StatistleProperty(Label = "Chosen effect", Decimals = 4, Role = VariableRole.Output,
        Help = "The effect named in 'Effect to read': the mean response at its + level minus the mean at its − level, " +
               "2·Σcᵢyᵢ/N, in the response's units.")]
    public double ChosenEffect
    {
        get => _chosenEffect;
        set => SetProperty(ref _chosenEffect, value);
    }

    [StatistleProperty(Label = "Coefficient of the chosen effect", Decimals = 4, Role = VariableRole.Output,
        Help = "Half the effect: the change in the response per unit of the coded variable, which runs from −1 to +1.")]
    public double ChosenCoefficient
    {
        get => _chosenCoefficient;
        set => SetProperty(ref _chosenCoefficient, value);
    }

    [StatistleProperty(Label = "SS of the chosen effect", Decimals = 4, Role = VariableRole.Output,
        Help = "(Σcᵢyᵢ)²/N, on one degree of freedom: the variation in the response this effect accounts for.")]
    public double ChosenSs
    {
        get => _chosenSs;
        set => SetProperty(ref _chosenSs, value);
    }

    [StatistleProperty(Label = "F of the chosen effect", Decimals = 4, Role = VariableRole.Output,
        Help = "SS of the effect over MS_E, on 1 and the error degrees of freedom.")]
    public double ChosenF
    {
        get => _chosenF;
        set => SetProperty(ref _chosenF, value);
    }

    [StatistleProperty(Label = "p-value of the chosen effect", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "Below α: the effect is larger than the run-to-run scatter explains.")]
    public double ChosenP
    {
        get => _chosenP;
        set => SetProperty(ref _chosenP, value);
    }

    [StatistleProperty(Label = "R²", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "The share of the response's variation the effects in the model account for, SS_model/SS_T.")]
    public double RSquared
    {
        get => _rSquared;
        set => SetProperty(ref _rSquared, value);
    }

    [StatistleProperty(Label = "SS total", Decimals = 4, Role = VariableRole.Calculated,
        Help = "Σ(yᵢ − ȳ)²: the variation the effects and the error share.")]
    public double SsTotal
    {
        get => _ssTotal;
        set => SetProperty(ref _ssTotal, value);
    }

    [StatistleProperty(Label = "SS error", Decimals = 4, Role = VariableRole.Output,
        Help = "SS_T minus the effects' sums of squares: the replicates' scatter and any terms pooled into error.")]
    public double SsError
    {
        get => _ssError;
        set => SetProperty(ref _ssError, value);
    }

    [StatistleProperty(Label = "Error degrees of freedom", Decimals = 0, Role = VariableRole.Calculated,
        Help = "N − 1 − (the number of effects in the model). Zero for one run per combination with every interaction in the model.")]
    public double DfError
    {
        get => _dfError;
        set => SetProperty(ref _dfError, value);
    }

    [StatistleProperty(Label = "MS error", Decimals = 4, Role = VariableRole.Output,
        Help = "SS_E over its degrees of freedom: the estimate of σ², the run-to-run variance.")]
    public double MsError
    {
        get => _msError;
        set => SetProperty(ref _msError, value);
    }

    [StatistleProperty(Label = "Standard error of an effect", Decimals = 4, Role = VariableRole.Calculated,
        Help = "2√(MS_E/N): the same for every effect in an orthogonal design. An effect more than about twice this is worth a look.")]
    public double EffectSe
    {
        get => _effectSe;
        set => SetProperty(ref _effectSe, value);
    }

    [StatistleProperty(Label = "Lenth's pseudo standard error (PSE)", Decimals = 4, Role = VariableRole.Output,
        Help = "With no error degrees of freedom, a standard error for the effects worked out from the small ones: s₀ = " +
               "1.5·median|effect|, then PSE = 1.5·median of the |effects| below 2.5·s₀ (Lenth, 1989). Most effects are " +
               "usually noise, so the median of their sizes measures the noise.")]
    public double LenthPse
    {
        get => _lenthPse;
        set => SetProperty(ref _lenthPse, value);
    }

    [StatistleProperty(Label = "Lenth's margin of error", Decimals = 4, Role = VariableRole.Output,
        Help = "t(0.975, m/3)·PSE, m the number of effects: an effect larger than this in size is active at about the 5 % level.")]
    public double LenthMargin
    {
        get => _lenthMargin;
        set => SetProperty(ref _lenthMargin, value);
    }

    [StatistleProperty(Label = "Lenth's simultaneous margin of error", Decimals = 4, Role = VariableRole.Calculated,
        Help = "t(γ, m/3)·PSE with γ = (1 + 0.95^(1/m))/2: the stricter line, allowing for judging all m effects at once.")]
    public double LenthSimultaneous
    {
        get => _lenthSimultaneous;
        set => SetProperty(ref _lenthSimultaneous, value);
    }

    // ── Calculation ───────────────────────────────────────────────────────────

    public int MaxOrder(int k) => Terms switch
    {
        FactorialTerms.MainEffects => 1,
        FactorialTerms.UpToTwoFactor => Math.Min(2, k),
        _ => k,
    };

    public override void Recalculate()
    {
        Result = null;
        Columns = null;
        K = Runs = Replicates = 0;
        Design = FactorKey = DefiningRelation = AliasStructure = EffectTable = ActiveEffects = string.Empty;
        GrandMean = ChosenEffect = ChosenCoefficient = ChosenSs = ChosenF = ChosenP = RSquared = SsTotal = SsError = DfError = MsError = EffectSe = double.NaN;
        LenthPse = LenthMargin = LenthSimultaneous = double.NaN;

        DataTable? table = TableChosen();

        if (table is null)
        {
            Problem = DataSources.ChooseOrAdd(this, "Choose the data table of runs.");
            return;
        }

        DataColumn? y = table.Columns.Column(Response);

        if (y is null)
        {
            Problem = "Choose the response column.";
            return;
        }

        List<DataColumn> factors = [];

        if (string.IsNullOrWhiteSpace(Factors))
        {
            factors.AddRange(table.Columns.Columns.Where(c => !ReferenceEquals(c, y)));
        }
        else
        {
            foreach (string name in Factors.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                DataColumn? column = table.Columns.Column(name);

                if (column is null)
                {
                    Problem = $"The table has no column named '{name}'. Its columns are: {string.Join(", ", table.Columns.Names)}.";
                    return;
                }

                if (ReferenceEquals(column, y))
                {
                    Problem = $"'{name}' is the response; it cannot also be a factor.";
                    return;
                }

                if (factors.Contains(column))
                {
                    Problem = $"'{name}' is listed twice.";
                    return;
                }

                factors.Add(column);
            }
        }

        if (double.IsNaN(Alpha) || Alpha <= 0 || Alpha >= 1)
        {
            Problem = "Enter a significance level between 0 and 1.";
            return;
        }

        (FactorialResult? r, string? problem) = Factorial.Analyse([.. factors.Select(c => c.Name)], [.. factors.Select(c => (IReadOnlyList<double>)c.Values)], y.Values, MaxOrder(factors.Count));
        Problem = problem;

        if (r is null)
        {
            return;
        }

        Result = r;
        Columns = (factors, y);
        K = r.K;
        Runs = r.Runs;
        Replicates = r.Replicates;
        Design = r.Description;
        FactorKey = string.Join("; ", Enumerable.Range(0, r.K).Select(j => $"{Factorial.Letters[j]} = {r.Factors[j]} (−1 = {r.Low[j]:G6}, +1 = {r.High[j]:G6})"));
        DefiningRelation = r.DefiningWords.Count == 0 ? "None: a full factorial" : "I = " + string.Join(" = ", r.DefiningWords);
        var chains = r.Effects.Where(e => e.Aliases.Length > 0).Select(e => $"{e.Name} = {e.Aliases}").ToList();
        AliasStructure = chains.Count == 0 ? "None: every effect in the model is estimated on its own" : string.Join("; ", chains);
        GrandMean = r.GrandMean;
        RSquared = r.RSquared;
        SsTotal = r.SsTotal;
        DfError = r.DfError;

        if (r.DfError > 0)
        {
            SsError = r.SsError;
            MsError = r.MsError;
            EffectSe = r.EffectStandardError;
        }
        else
        {
            LenthPse = r.LenthPse;
            LenthMargin = r.LenthMargin;
            LenthSimultaneous = r.LenthSimultaneousMargin;
        }

        IReadOnlyList<string> active = Active();
        ActiveEffects = active.Count == 0
            ? (r.DfError > 0 ? $"None at α = {Alpha:G3}" : double.IsNaN(r.LenthMargin) ? "Not judged: too few effects for Lenth's method" : "None beyond Lenth's margin of error")
            : string.Join(", ", active) + (r.DfError > 0 ? $" (p < {Alpha:G3})" : " (beyond Lenth's margin of error)");

        StringBuilder rows = new("effect: estimate, coefficient, SS, % of SS_T, F, p, aliases");
        foreach (FactorialEffect e in r.Effects)
        {
            string share = r.SsTotal > 0 ? (100 * e.SumSquares / r.SsTotal).ToString("F1", CultureInfo.CurrentCulture) : "—";
            string f = double.IsNaN(e.F) ? "—" : e.F.ToString("F3", CultureInfo.CurrentCulture);
            string p = double.IsNaN(e.P) ? "—" : e.P.ToString("F4", CultureInfo.CurrentCulture);
            rows.Append('\n').Append(CultureInfo.CurrentCulture, $"{e.Name}: {e.Effect:G6}, {e.Coefficient:G6}, {e.SumSquares:G6}, {share}, {f}, {p}, {(e.Aliases.Length == 0 ? "—" : "= " + e.Aliases)}");
        }

        EffectTable = rows.ToString();

        if (Chosen() is FactorialEffect chosen)
        {
            ChosenEffect = chosen.Effect;
            ChosenCoefficient = chosen.Coefficient;
            ChosenSs = chosen.SumSquares;
            ChosenF = chosen.F;
            ChosenP = chosen.P;
        }
        else if (EffectOf.Trim().Length > 0)
        {
            // Say why nothing is read, rather than leave the chosen effect blank in silence (UX review 2026-12-01).
            int mask = MaskOf(EffectOf.Trim(), r);
            Problem = mask <= 0
                ? $"'{EffectOf.Trim()}' in Effect to read is not an effect of this design. Use the letters ({string.Join(", ", Enumerable.Range(0, r.K).Select(j => $"{Factorial.Letters[j]} = {r.Factors[j]}"))}), as AC, or the factors' names joined with *."
                : $"{Factorial.Word(mask)} is not in the model with these Terms in the model: it is pooled into error. Choose Every interaction to read it.";
        }
    }

    /// <summary>The effects judged active: p &lt; α, or beyond Lenth's margin, largest first.</summary>
    public IReadOnlyList<string> Active()
    {
        if (Result is not { } r)
        {
            return [];
        }

        IEnumerable<FactorialEffect> chosen = r.DfError > 0
            ? r.Effects.Where(e => e.P < Alpha)
            : double.IsNaN(r.LenthMargin) ? [] : r.Effects.Where(e => Math.Abs(e.Effect) > r.LenthMargin);
        return [.. chosen.OrderByDescending(e => Math.Abs(e.Effect)).Select(e => e.Name)];
    }

    /// <summary>The effect named in <see cref="EffectOf"/>, or the estimable effect it is aliased with; null when none.</summary>
    public FactorialEffect? Chosen()
    {
        if (Result is not { } r || EffectOf.Trim().Length == 0)
        {
            return null;
        }

        int mask = MaskOf(EffectOf.Trim(), r);
        if (mask <= 0)
        {
            return null;
        }

        string word = Factorial.Word(mask);
        if (r.Effects.FirstOrDefault(e => e.Name == word) is { } own)
        {
            return own;
        }

        // Read through its alias chain; an alias with a minus sign (A = −BCD when I = −ABCD) is the chain's estimate negated.
        foreach (FactorialEffect e in r.Effects)
        {
            foreach (string alias in e.Aliases.Split(" = ", StringSplitOptions.RemoveEmptyEntries))
            {
                if (alias.TrimStart('−') == word)
                {
                    return alias.StartsWith('−') ? e with { Effect = -e.Effect, Coefficient = -e.Coefficient } : e;
                }
            }
        }

        return null;
    }

    /// <summary>A typed effect as a bit mask: factor names joined by *, × or : ("Temperature*Time"), or letters ("AC", "ca").</summary>
    private static int MaskOf(string text, FactorialResult r)
    {
        int byNames = MaskOfNames(text, r);
        return byNames > 0 ? byNames : Factorial.Mask(text.Replace(" ", "", StringComparison.Ordinal), r.K);
    }

    /// <summary>A typed effect read as factor names; −1 when a part is not a factor's name (a factor called "Bead" is never B·E·A·D).</summary>
    private static int MaskOfNames(string text, FactorialResult r)
    {
        int mask = 0;
        foreach (string part in text.Split(['*', '×', ':'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int j = Enumerable.Range(0, r.K).FirstOrDefault(i => string.Equals(r.Factors[i], part, StringComparison.OrdinalIgnoreCase), -1);
            if (j < 0)
            {
                return -1;
            }

            mask |= 1 << j;
        }

        return mask;
    }

    private static string TableId(string? value)
    {
        (int id, _) = DataSources.Split(value);
        return id > 0 ? id.ToString(CultureInfo.InvariantCulture) : value ?? string.Empty;
    }

    private DataTable? TableChosen() =>
        int.TryParse(Table, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) ? Project?.Tables.FirstOrDefault(t => t.Id == id) : null;

    public IReadOnlyList<ChoiceOption> ChoicesFor(string propertyName)
    {
        if (propertyName == nameof(Table))
        {
            return Project is null ? [] : [.. Project.Tables.Select(t => new ChoiceOption(t.Id.ToString(CultureInfo.InvariantCulture), t.Name))];
        }

        if (propertyName == nameof(Response))
        {
            return TableChosen() is DataTable table ? [.. table.Columns.Columns.Select(c => new ChoiceOption(c.Name, c.Name))] : [];
        }

        return [];
    }

    public StatistleObject? LinkedObject(string propertyName) =>
        propertyName is nameof(Table) or nameof(Response) or nameof(Factors) ? TableChosen() : null;

    public IReadOnlyList<PlotSpec> Figures(UnitSelection? units)
    {
        if (Result is not { } r || Columns is not { } columns)
        {
            return [];
        }

        string y = columns.Response.Name;
        HashSet<string> active = [.. Active()];
        double sd = r.DfError > 0 ? r.EffectStandardError : r.LenthPse;
        double threshold = r.DfError > 0
            ? StudentT.InvCDF(0, 1, r.DfError, 1 - Alpha / 2) * r.EffectStandardError
            : r.LenthMargin;
        string thresholdName = r.DfError > 0 ? $"t·SE at α = {Alpha:G3}" : "Lenth's margin of error";
        List<PlotSpec> figures =
        [
            FactorialFigures.Pareto($"{Name} — effects, largest first", r, threshold, thresholdName),
            FactorialFigures.NormalEffects($"{Name} — effects on normal probability paper", r, active, sd),
            FactorialFigures.MainEffects($"{Name} — main effects on {y}", r, y),
        ];

        if (r.Effects.Where(e => e.Order == 2).MaxBy(e => Math.Abs(e.Effect)) is { } interaction)
        {
            int[] pair = [.. Enumerable.Range(0, r.K).Where(j => (Factorial.Mask(interaction.Name, r.K) & (1 << j)) != 0)];
            figures.Add(FactorialFigures.Interaction($"{Name} — the {interaction.Name} interaction", r, pair[0], pair[1], y));
        }

        return figures;
    }

    public string Code(CodeLanguage language)
    {
        var s = new ScriptBuilder(language);

        if (Result is not { } r || Columns is not { } columns)
        {
            return string.Empty;
        }

        string[] ids = [.. columns.Factors.Select(c => CodeText.Identifier(c.Name))];
        string y = CodeText.Identifier(columns.Response.Name, "y");
        if (ids.Contains(y) || ids.Any(id => id.Length == 1 && char.IsUpper(id[0])))
        {
            y = "y";
        }

        s.Imports(scipyStats: true, pandas: true, statsmodels: true);
        s.Either(string.Empty, "# Base R: lm and anova on the coded columns");
        s.Comment("One row per run: each factor's setting and the response");

        for (int j = 0; j < ids.Length; j++)
        {
            s.Vector(ids[j], columns.Factors[j].Values);
        }

        s.Vector(y, columns.Response.Values);
        s.Assign("alpha", Math.Round(Alpha, 10));
        s.Line();
        s.Comment("Coded levels: −1 at the low setting, +1 at the high (cA for factor A, cB for B … in the order of the factors)");

        for (int j = 0; j < ids.Length; j++)
        {
            string letter = "c" + Factorial.Letters[j];
            string high = CodeText.Number(r.High[j], language);
            s.Either($"{letter} = np.where({ids[j]} == {high}, 1, -1)", $"{letter} <- ifelse({ids[j]} == {high}, 1, -1)");
        }

        s.Comment("The column of an interaction is the product of its factors' columns");
        string Product(string word, bool py) => string.Join(" * ", word.Select(ch => "c" + ch));
        s.Either("cols = {" + string.Join(", ", r.Effects.Select(e => $"'{e.Name}': {Product(e.Name, true)}")) + "}",
                 "X <- data.frame(" + string.Join(", ", r.Effects.Select(e => $"{e.Name} = {Product(e.Name, false)}")) + ")");
        s.Either($"N = len({y})", $"N <- length({y})");
        s.Comment("Effect = mean at + minus mean at − = Σcy/(N/2); its sum of squares (Σcy)²/N");
        s.Either($"effect = {{name: c @ {y} / (N / 2) for name, c in cols.items()}}", $"effect <- sapply(X, function(c) sum(c * {y}) / (N / 2))");
        s.Either($"ss = {{name: (c @ {y}) ** 2 / N for name, c in cols.items()}}", $"ss <- sapply(X, function(c) sum(c * {y})^2 / N)");
        s.Either($"ss_total = np.sum(({y} - {y}.mean()) ** 2)", $"ss_total <- sum(({y} - mean({y}))^2)");
        s.Either("df_error = N - 1 - len(cols)", "df_error <- N - 1 - ncol(X)");
        s.Line();
        s.PrintRaw("Factors (k)", ids.Length.ToString(CultureInfo.InvariantCulture), ids.Length.ToString(CultureInfo.InvariantCulture));
        s.PrintRaw("Runs (N)", "N", "N");
        s.PrintRaw("Replicates (n)", r.Replicates.ToString(CultureInfo.InvariantCulture), r.Replicates.ToString(CultureInfo.InvariantCulture));
        s.PrintText("Design", Design);
        s.PrintText("Factor letters", FactorKey);
        s.PrintText("Defining relation", DefiningRelation);
        s.PrintText("Aliases", AliasStructure);
        s.Print("Grand mean", $"{y}.mean()", $"mean({y})", 4);
        s.Print("R²", "sum(ss.values()) / ss_total", "sum(ss) / ss_total", 4);
        s.Print("SS total", "ss_total", "ss_total", 4);
        s.PrintRaw("Error degrees of freedom", "df_error", "df_error");

        if (r.DfError > 0)
        {
            s.Either("ss_error = ss_total - sum(ss.values())", "ss_error <- ss_total - sum(ss)");
            s.Either("ms_error = ss_error / df_error", "ms_error <- ss_error / df_error");
            s.Either("f_stat = {name: v / ms_error for name, v in ss.items()}", "f_stat <- ss / ms_error");
            s.Either("p_val = {name: stats.f.sf(v, 1, df_error) for name, v in f_stat.items()}", "p_val <- pf(f_stat, 1, df_error, lower.tail = FALSE)");
            s.Print("SS error", "ss_error", "ss_error", 4);
            s.Print("MS error", "ms_error", "ms_error", 4);
            s.Print("Standard error of an effect", "2 * np.sqrt(ms_error / N)", "2 * sqrt(ms_error / N)", 4);
            s.Either("print(\"Effects:\")\nfor name in cols:\n    print(f\"  {name} = {effect[name]:.6g}, coefficient {effect[name] / 2:.6g}, SS {ss[name]:.6g}, F {f_stat[name]:.3f}, p {p_val[name]:.4f}\")",
                     "cat(\"Effects:\\n\"); print(data.frame(effect = effect, coefficient = effect / 2, SS = ss, F = f_stat, p = p_val))");
        }
        else
        {
            s.Comment("No error degrees of freedom: Lenth's pseudo standard error (Technometrics, 1989)");
            s.Either("e = np.array(list(effect.values())); m = len(e)", "e <- effect; m <- length(e)");
            s.Either("s0 = 1.5 * np.median(np.abs(e))", "s0 <- 1.5 * median(abs(e))");
            s.Either("pse = 1.5 * np.median(np.abs(e)[np.abs(e) < 2.5 * s0])", "pse <- 1.5 * median(abs(e)[abs(e) < 2.5 * s0])");
            s.Either("me = stats.t.ppf(0.975, m / 3) * pse", "me <- qt(0.975, m / 3) * pse");
            s.Either("sme = stats.t.ppf((1 + 0.95 ** (1 / m)) / 2, m / 3) * pse", "sme <- qt((1 + 0.95^(1 / m)) / 2, m / 3) * pse");
            s.Print("Lenth's pseudo standard error (PSE)", "pse", "pse", 4);
            s.Print("Lenth's margin of error", "me", "me", 4);
            s.Print("Lenth's simultaneous margin of error", "sme", "sme", 4);
            s.Either("print(\"Effects:\")\nfor name in cols:\n    print(f\"  {name} = {effect[name]:.6g}, coefficient {effect[name] / 2:.6g}, SS {ss[name]:.6g}\")",
                     "cat(\"Effects:\\n\"); print(data.frame(effect = effect, coefficient = effect / 2, SS = ss))");
        }

        s.PrintText("Effects judged active", ActiveEffects);

        if (Chosen() is FactorialEffect chosen)
        {
            s.Comment($"The effect to read: {chosen.Name}");
            s.Print("Chosen effect", $"effect['{chosen.Name}']", $"effect[[\"{chosen.Name}\"]]", 4);
            s.Print("Coefficient of the chosen effect", $"effect['{chosen.Name}'] / 2", $"effect[[\"{chosen.Name}\"]] / 2", 4);
            s.Print("SS of the chosen effect", $"ss['{chosen.Name}']", $"ss[[\"{chosen.Name}\"]]", 4);

            if (r.DfError > 0)
            {
                s.Print("F of the chosen effect", $"f_stat['{chosen.Name}']", $"f_stat[[\"{chosen.Name}\"]]", 4);
                s.Print("p-value of the chosen effect", $"p_val['{chosen.Name}']", $"p_val[[\"{chosen.Name}\"]]", 4);
            }
        }

        s.Line();
        s.Comment("The same model by least squares on the coded columns: each coefficient is half its effect");
        s.Either($"fit = sm.OLS({y}, sm.add_constant(pd.DataFrame(cols))).fit()", $"fit <- lm({y} ~ ., data = cbind(X, {y} = {y}))");
        s.Either("print(fit.params)", r.DfError > 0 ? "print(anova(fit))" : "print(coef(fit))");
        return s.ToString();
    }
}

/// <summary>The effects of a two-level design from its contrasts.</summary>
public sealed class FactorialEffects : CalculationMethod<FactorialDesign>
{
    public override string Name => "Effects of a two-level factorial";

    public override string Description =>
        "Each factor coded −1/+1; an interaction's column is the product of its factors' columns. Effect = Σcᵢyᵢ/(N/2), " +
        "coefficient = effect/2, SS = (Σcᵢyᵢ)²/N on 1 degree of freedom. A fraction's defining relation is the set of words " +
        "whose column is constant; two effects with equal (or opposite) columns are aliases; the resolution is the length of " +
        "the shortest word.";

    public override string Citation =>
        "Montgomery, D. C. and Runger, G. C., Applied Statistics and Probability for Engineers, 7th ed., 2018, Chapter 14 " +
        "(2^k factorial designs, single replicates, fractional replication); Montgomery, D. C., Design and Analysis of " +
        "Experiments, 9th ed., 2017, Chapters 6 and 8; Box, G. E. P., Hunter, J. S. and Hunter, W. G., Statistics for " +
        "Experimenters, 2nd ed., 2005, Chapters 5–6.";

    public override IReadOnlyList<string> Inputs =>
        [nameof(FactorialDesign.Table), nameof(FactorialDesign.Factors), nameof(FactorialDesign.Response), nameof(FactorialDesign.Terms), nameof(FactorialDesign.Alpha), nameof(FactorialDesign.EffectOf)];

    public override IReadOnlyList<string> Outputs =>
    [
        nameof(FactorialDesign.K), nameof(FactorialDesign.Runs), nameof(FactorialDesign.Replicates), nameof(FactorialDesign.Design), nameof(FactorialDesign.FactorKey),
        nameof(FactorialDesign.DefiningRelation), nameof(FactorialDesign.AliasStructure), nameof(FactorialDesign.EffectTable), nameof(FactorialDesign.ActiveEffects),
        nameof(FactorialDesign.GrandMean), nameof(FactorialDesign.ChosenEffect), nameof(FactorialDesign.ChosenCoefficient), nameof(FactorialDesign.ChosenSs),
        nameof(FactorialDesign.RSquared), nameof(FactorialDesign.SsTotal), nameof(FactorialDesign.DfError),
    ];

    public override void Apply(FactorialDesign subject) => subject.Recalculate();
}

/// <summary>The F-tests, when there are error degrees of freedom (replicates, or terms pooled into error).</summary>
public sealed class FactorialAnova : CalculationMethod<FactorialDesign>
{
    public override string Name => "Analysis of variance of the effects";

    public override string Description =>
        "SS_E = SS_T − Σ SS(effects) on N − 1 − m degrees of freedom; F = SS(effect)/MS_E on 1 and those degrees of freedom; " +
        "the standard error of an effect 2√(MS_E/N).";

    public override string Citation =>
        "Montgomery, D. C. and Runger, G. C., Applied Statistics and Probability for Engineers, 7th ed., 2018, Chapter 14 " +
        "(analysis of the 2^k design); Montgomery, D. C., Design and Analysis of Experiments, 9th ed., 2017, Chapter 6.";

    public override IReadOnlyList<string> Inputs => [];

    public override IReadOnlyList<string> Outputs =>
        [nameof(FactorialDesign.ChosenF), nameof(FactorialDesign.ChosenP), nameof(FactorialDesign.SsError), nameof(FactorialDesign.MsError), nameof(FactorialDesign.EffectSe)];

    public override bool IsApplicableTo(FactorialDesign subject) => subject is not null && (subject.Result is null || subject.Result.DfError > 0);

    public override void Apply(FactorialDesign subject) => subject.Recalculate();
}

/// <summary>Lenth's method, when nothing is left for error.</summary>
public sealed class LenthMethod : CalculationMethod<FactorialDesign>
{
    public override string Name => "Lenth's method for an unreplicated design";

    public override string Description =>
        "s₀ = 1.5·median|cⱼ|; PSE = 1.5·median{|cⱼ| : |cⱼ| < 2.5·s₀}; margin of error ME = t(0.975, m/3)·PSE; simultaneous " +
        "margin SME = t(γ, m/3)·PSE with γ = (1 + 0.95^(1/m))/2, m the number of effects.";

    public override string Citation =>
        "Lenth, R. V., Quick and easy analysis of unreplicated factorials, Technometrics 31(4), 1989, 469–473; Montgomery, " +
        "D. C., Design and Analysis of Experiments, 9th ed., 2017, §6.5.";

    public override IReadOnlyList<string> Inputs => [];

    public override IReadOnlyList<string> Outputs =>
        [nameof(FactorialDesign.LenthPse), nameof(FactorialDesign.LenthMargin), nameof(FactorialDesign.LenthSimultaneous)];

    public override bool IsApplicableTo(FactorialDesign subject) => subject is not null && subject.Result is { DfError: <= 0 };

    public override void Apply(FactorialDesign subject) => subject.Recalculate();
}
