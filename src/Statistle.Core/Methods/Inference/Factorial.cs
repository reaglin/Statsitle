using MathNet.Numerics.Distributions;

namespace Statistle.Core.Methods.Inference;

/// <summary>One estimable effect of a two-level factorial: its letters, the contrast, and its test.</summary>
/// <param name="Name">The effect in letters: "A", "AB", "ABC".</param>
/// <param name="Effect">The mean response at + minus the mean at −: 2·Σcᵢyᵢ/N.</param>
/// <param name="Coefficient">Half the effect: the regression coefficient on the coded (±1) column.</param>
/// <param name="SumSquares">(Σcᵢyᵢ)²/N, on one degree of freedom.</param>
/// <param name="Aliases">The other effects with the same (or the opposite) column, written "= CD" or "= −CD"; empty in a full factorial.</param>
public sealed record FactorialEffect(string Name, int Order, double Effect, double Coefficient, double SumSquares, double F, double P, string Aliases, int[] Column);

/// <summary>A two-level factorial or fractional factorial analysed by its contrasts.</summary>
public sealed class FactorialResult
{
    public required IReadOnlyList<string> Factors { get; init; }

    public required IReadOnlyList<double> Low { get; init; }

    public required IReadOnlyList<double> High { get; init; }

    public int K => Factors.Count;

    public required int Runs { get; init; }

    /// <summary>Distinct factor-level combinations in the design.</summary>
    public required int Combinations { get; init; }

    /// <summary>How many times each combination was run.</summary>
    public required int Replicates { get; init; }

    /// <summary>p of a 2^(k−p) fraction: 0 for the full factorial.</summary>
    public required int FractionPower { get; init; }

    /// <summary>The defining relation's words (signed, as "ABCD" or "−ABC"); empty for a full factorial.</summary>
    public required IReadOnlyList<string> DefiningWords { get; init; }

    /// <summary>The length of the shortest word in the defining relation (0 for a full factorial).</summary>
    public int Resolution => DefiningWords.Count == 0 ? 0 : DefiningWords.Min(w => w.TrimStart('−').Length);

    public required IReadOnlyList<FactorialEffect> Effects { get; init; }

    /// <summary>Model terms left out because they share a column with an effect already in the list (named in its aliases).</summary>
    public required IReadOnlyList<string> AliasedTerms { get; init; }

    public required double GrandMean { get; init; }

    public required double SsTotal { get; init; }

    public double SsModel => Effects.Sum(e => e.SumSquares);

    public double SsError => Math.Max(0, SsTotal - SsModel);

    public double DfError => Runs - 1 - Effects.Count;

    public double MsError => DfError > 0 ? SsError / DfError : double.NaN;

    public double RSquared => SsTotal > 0 ? SsModel / SsTotal : double.NaN;

    /// <summary>The standard error of an effect, 2√(MS_E/N), when there are error degrees of freedom.</summary>
    public double EffectStandardError => DfError > 0 ? 2 * Math.Sqrt(MsError / Runs) : double.NaN;

    /// <summary>Lenth's pseudo standard error of the effects (Lenth 1989), for a design with no error degrees of freedom.</summary>
    public required double LenthPse { get; init; }

    /// <summary>Lenth's margin of error, t(0.975, m/3)·PSE: an effect beyond it is active at about the 5 % level.</summary>
    public required double LenthMargin { get; init; }

    /// <summary>Lenth's simultaneous margin of error, t(γ, m/3)·PSE with γ = (1 + 0.95^(1/m))/2: allows for testing all m effects.</summary>
    public required double LenthSimultaneousMargin { get; init; }

    public required double[] Fitted { get; init; }

    public required double[] Residuals { get; init; }

    /// <summary>Each factor's coded column (−1 low, +1 high), in run order.</summary>
    public required int[][] Coded { get; init; }

    public required IReadOnlyList<double> Response { get; init; }

    /// <summary>The design in words: "2³ full factorial, 2 replicates (16 runs)", "2⁴⁻¹ fractional factorial, resolution IV (8 runs)".</summary>
    public string Description
    {
        get
        {
            string runs = $"{Runs} run{(Runs == 1 ? "" : "s")}";
            string reps = Replicates > 1 ? $", {Replicates} replicates" : ", one replicate";
            return FractionPower == 0
                ? $"2^{K} full factorial{reps} ({runs})"
                : $"2^({K}−{FractionPower}) fractional factorial, 1/{1 << FractionPower} fraction, resolution {Roman(Resolution)}{reps} ({runs})";
        }
    }

    public static string Roman(int n) => n switch { 1 => "I", 2 => "II", 3 => "III", 4 => "IV", 5 => "V", 6 => "VI", 7 => "VII", 8 => "VIII", _ => n.ToString(System.Globalization.CultureInfo.InvariantCulture) };
}

/// <summary>
/// The analysis of a two-level factorial experiment by contrasts (Montgomery and Runger, Ch. 14; Montgomery, Design and
/// Analysis of Experiments, Ch. 6 and 8). Each factor is coded −1 (its lower level) and +1 (its higher); the column of an
/// interaction is the product of its factors' columns. For an orthogonal design the effect is the contrast Σcᵢyᵢ over N/2
/// and its sum of squares is (Σcᵢyᵢ)²/N — exactly what least squares on the coded columns gives. A fraction is found from
/// the columns themselves: a term whose column equals (or is the negative of) an earlier one is its alias, and a word whose
/// column is all +1 (or all −1) belongs to the defining relation.
/// </summary>
public static class Factorial
{
    public const string Letters = "ABCDEFGHJKLMNPQRSTUVWXYZ";   // I and O left out, as is usual (I is the identity)

    /// <summary>The letters of a term from its bit mask: bit j is factor j.</summary>
    public static string Word(int mask)
    {
        var text = new System.Text.StringBuilder();
        for (int j = 0; j < Letters.Length; j++)
        {
            if ((mask & (1 << j)) != 0)
            {
                text.Append(Letters[j]);
            }
        }

        return text.ToString();
    }

    /// <summary>The bit mask of a word ("AB" → 3); −1 when a letter is not one of the first k.</summary>
    public static int Mask(string word, int k)
    {
        int mask = 0;
        foreach (char ch in word.ToUpperInvariant())
        {
            int j = Letters.IndexOf(ch, StringComparison.Ordinal);
            if (j < 0 || j >= k)
            {
                return -1;
            }

            mask |= 1 << j;
        }

        return mask;
    }

    /// <summary>
    /// Analyses the runs. <paramref name="maxOrder"/> is the highest interaction in the model (k for every interaction);
    /// the terms above it are pooled into error. Null with a reason when the runs are not a two-level orthogonal design.
    /// </summary>
    public static (FactorialResult? Result, string? Problem) Analyse(IReadOnlyList<string> names, IReadOnlyList<IReadOnlyList<double>> factors, IReadOnlyList<double> y, int maxOrder)
    {
        int k = factors.Count, n = y.Count;

        if (k < 2)
        {
            return (null, "Name at least two factor columns: a factorial varies two or more factors together.");
        }

        if (k > 10)
        {
            return (null, "At most ten factors.");
        }

        if (factors.Any(f => f.Count != n))
        {
            return (null, "Every factor column and the response must have the same number of rows (one row per run).");
        }

        if (y.Any(double.IsNaN) || factors.Any(f => f.Any(double.IsNaN)))
        {
            return (null, "A cell is blank. Every run needs a level for each factor and a response.");
        }

        double[] low = new double[k], high = new double[k];
        int[][] coded = new int[k][];

        for (int j = 0; j < k; j++)
        {
            double[] levels = [.. factors[j].Distinct().Order()];
            if (levels.Length != 2)
            {
                return (null, $"'{names[j]}' has {levels.Length} different value{(levels.Length == 1 ? "" : "s")}: a two-level factorial needs exactly two, its low and its high level (−1 and +1, or the real settings). " +
                              (levels.Length > 2 ? "Centre points or a third level belong in Multiple regression. If this column is not a factor (a run number, say), list only the factor columns in Factor columns." : "A factor that never changes cannot have an effect."));
            }

            (low[j], high[j]) = (levels[0], levels[1]);
            coded[j] = [.. factors[j].Select(v => v == levels[1] ? 1 : -1)];
        }

        // How often each combination appears.
        var counts = new Dictionary<int, int>();
        for (int i = 0; i < n; i++)
        {
            int key = 0;
            for (int j = 0; j < k; j++)
            {
                if (coded[j][i] > 0)
                {
                    key |= 1 << j;
                }
            }

            counts[key] = counts.GetValueOrDefault(key) + 1;
        }

        int combinations = counts.Count;
        if (counts.Values.Distinct().Count() != 1)
        {
            int most = counts.Values.Max();
            string odd = string.Join("; ", counts.Where(kv => kv.Value != most).Select(kv => string.Concat(Enumerable.Range(0, k).Select(j => $"{Letters[j]}{((kv.Key >> j & 1) == 1 ? "+" : "−")}")) + $" run {kv.Value} time{(kv.Value == 1 ? "" : "s")}"));
            return (null, $"The runs are not balanced: every combination must be run the same number of times ({most} here), but {odd}. Look for a mistyped level or a missing row.");
        }

        int replicates = counts.Values.First();
        int fractionPower = 0;
        while ((combinations << fractionPower) < (1 << k))
        {
            fractionPower++;
        }

        if ((combinations << fractionPower) != (1 << k))
        {
            return (null, $"{combinations} different combinations is not a full 2^{k} factorial ({1 << k}) or a regular fraction of it (half, a quarter …).");
        }

        // Every term's column; the defining relation from the columns that are constant.
        int all = (1 << k) - 1;
        var column = new Dictionary<int, int[]>();
        List<string> defining = [];

        for (int mask = 1; mask <= all; mask++)
        {
            int[] c = new int[n];
            for (int i = 0; i < n; i++)
            {
                int product = 1;
                for (int j = 0; j < k; j++)
                {
                    if ((mask & (1 << j)) != 0)
                    {
                        product *= coded[j][i];
                    }
                }

                c[i] = product;
            }

            column[mask] = c;
            if (c.All(v => v == 1))
            {
                defining.Add(Word(mask));
            }
            else if (c.All(v => v == -1))
            {
                defining.Add("−" + Word(mask));
            }
        }

        if (defining.Count != (1 << fractionPower) - 1)
        {
            return (null, "The runs are not a regular fraction: the factor columns are not built from one another by multiplication (a generator such as D = ABC). Check first for a mistyped level; a fraction is planned by setting each extra factor's column to a product of the others'.");
        }

        // Terms in order: by order, then by letters.
        int[] terms = [.. Enumerable.Range(1, all).Where(m => BitCount(m) <= maxOrder).OrderBy(BitCount).ThenBy(m => Word(m), StringComparer.Ordinal)];
        List<int> estimable = [];
        List<string> aliased = [];

        foreach (int mask in terms)
        {
            int[] c = column[mask];
            if (Math.Abs(c.Sum()) == n)
            {
                aliased.Add(Word(mask) + " = I");   // a word of the defining relation: confounded with the mean
                continue;
            }

            int? same = estimable.Cast<int?>().FirstOrDefault(e => Math.Abs(Dot(column[e!.Value], c)) == n);
            if (same is not null)
            {
                aliased.Add(Word(mask));
                continue;
            }

            if (estimable.Any(e => Dot(column[e], c) != 0) || c.Sum() != 0)
            {
                return (null, "The design is not orthogonal: the columns of two effects overlap. Every combination of levels must appear equally often.");
            }

            estimable.Add(mask);
        }

        double mean = y.Average();
        double ssTotal = y.Sum(v => (v - mean) * (v - mean));
        List<FactorialEffect> effects = [];

        foreach (int mask in estimable)
        {
            int[] c = column[mask];
            double contrast = 0;
            for (int i = 0; i < n; i++)
            {
                contrast += c[i] * y[i];
            }

            // Its aliases among all the terms (any order), signed.
            List<string> others = [];
            for (int other = 1; other <= all; other++)
            {
                if (other == mask)
                {
                    continue;
                }

                int d = Dot(column[other], c);
                if (d == n)
                {
                    others.Add(Word(other));
                }
                else if (d == -n)
                {
                    others.Add("−" + Word(other));
                }
            }

            effects.Add(new FactorialEffect(Word(mask), BitCount(mask), contrast / (n / 2.0), contrast / n, contrast * contrast / n, double.NaN, double.NaN,
                others.Count == 0 ? string.Empty : string.Join(" = ", others.OrderBy(w => w.TrimStart('−').Length).ThenBy(w => w.TrimStart('−'), StringComparer.Ordinal)), c));
        }

        double ssModel = effects.Sum(e => e.SumSquares);
        double dfError = n - 1 - effects.Count;
        double msError = dfError > 0 ? Math.Max(0, ssTotal - ssModel) / dfError : double.NaN;

        if (dfError > 0)
        {
            effects = [.. effects.Select(e =>
            {
                double f = msError > 0 ? e.SumSquares / msError : double.PositiveInfinity;
                double p = double.IsPositiveInfinity(f) ? 0 : 1 - FisherSnedecor.CDF(1, dfError, f);
                return e with { F = f, P = p };
            })];
        }

        double[] fitted = new double[n];
        for (int i = 0; i < n; i++)
        {
            fitted[i] = mean + effects.Sum(e => e.Coefficient * e.Column[i]);
        }

        (double pse, double margin, double simultaneous) = Lenth([.. effects.Select(e => e.Effect)]);

        return (new FactorialResult
        {
            Factors = names,
            Low = low,
            High = high,
            Runs = n,
            Combinations = combinations,
            Replicates = replicates,
            FractionPower = fractionPower,
            DefiningWords = [.. defining.OrderBy(w => w.TrimStart('−').Length).ThenBy(w => w.TrimStart('−'), StringComparer.Ordinal)],
            Effects = effects,
            AliasedTerms = aliased,
            GrandMean = mean,
            SsTotal = ssTotal,
            LenthPse = pse,
            LenthMargin = margin,
            LenthSimultaneousMargin = simultaneous,
            Fitted = fitted,
            Residuals = [.. Enumerable.Range(0, n).Select(i => y[i] - fitted[i])],
            Coded = coded,
            Response = y,
        }, null);
    }

    /// <summary>
    /// Lenth's method (Technometrics 31, 1989, 469–473): s₀ = 1.5·median|cⱼ|, PSE = 1.5·median of the |cⱼ| below 2.5·s₀,
    /// margin of error t(0.975, d)·PSE and simultaneous margin t(γ, d)·PSE with d = m/3 and γ = (1 + 0.95^(1/m))/2.
    /// </summary>
    public static (double Pse, double Margin, double SimultaneousMargin) Lenth(IReadOnlyList<double> effects)
    {
        int m = effects.Count;
        if (m < 3)
        {
            return (double.NaN, double.NaN, double.NaN);
        }

        double s0 = 1.5 * Median(effects.Select(Math.Abs));
        double[] small = [.. effects.Select(Math.Abs).Where(v => v < 2.5 * s0)];
        if (small.Length == 0 || s0 <= 0)
        {
            return (double.NaN, double.NaN, double.NaN);
        }

        double pse = 1.5 * Median(small);
        double d = m / 3.0;
        double gamma = (1 + Math.Pow(0.95, 1.0 / m)) / 2;
        return (pse, StudentT.InvCDF(0, 1, d, 0.975) * pse, StudentT.InvCDF(0, 1, d, gamma) * pse);
    }

    private static double Median(IEnumerable<double> values)
    {
        double[] v = [.. values.Order()];
        return v.Length % 2 == 1 ? v[v.Length / 2] : (v[v.Length / 2 - 1] + v[v.Length / 2]) / 2;
    }

    private static int Dot(int[] a, int[] b)
    {
        int s = 0;
        for (int i = 0; i < a.Length; i++)
        {
            s += a[i] * b[i];
        }

        return s;
    }

    public static int BitCount(int mask) => System.Numerics.BitOperations.PopCount((uint)mask);
}
