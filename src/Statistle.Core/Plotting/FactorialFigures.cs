using MathNet.Numerics.Distributions;
using Statistle.Core.Methods.Inference;

namespace Statistle.Core.Plotting;

/// <summary>The pictures of a two-level factorial: the effects on normal paper, their Pareto chart, the main effects and an interaction.</summary>
public static class FactorialFigures
{
    private static readonly string[] Palette = ["#C0392B", "#2E8B57", "#8E44AD", "#D68910", "#1F2933", "#16A085", "#7F8C8D", "#3B6EA5"];

    /// <summary>
    /// The effects against normal quantiles. Effects that are only noise fall on a line through 0 (drawn with slope
    /// 1/σ_effect); an active effect sits off it, and is named in the legend.
    /// </summary>
    public static PlotSpec NormalEffects(string title, FactorialResult result, IReadOnlyCollection<string> active, double effectSd)
    {
        var ordered = result.Effects.OrderBy(e => e.Effect).ToList();
        int m = ordered.Count;
        double[] z = [.. Enumerable.Range(1, m).Select(i => Normal.InvCDF(0, 1, (i - 0.5) / m))];
        List<PlotSeries> series = [];
        double low = ordered[0].Effect, high = ordered[^1].Effect;

        if (effectSd > 0 && double.IsFinite(effectSd))
        {
            double zLow = z[0], zHigh = z[^1];
            series.Add(new LineSeries("Noise only", AxisSide.Left, [zLow * effectSd, zHigh * effectSd], [zLow, zHigh]) { ColorHint = "#B8C4D0", Width = 1.5 });
        }

        List<double> qx = [], qy = [];
        int colour = 0;

        for (int i = 0; i < m; i++)
        {
            if (active.Contains(ordered[i].Name))
            {
                series.Add(new MarkerSeries(ordered[i].Name, AxisSide.Left, [ordered[i].Effect], [z[i]]) { ColorHint = Palette[colour++ % Palette.Length], Size = 10 });
            }
            else
            {
                qx.Add(ordered[i].Effect);
                qy.Add(z[i]);
            }
        }

        if (qx.Count > 0)
        {
            series.Insert(effectSd > 0 && double.IsFinite(effectSd) ? 1 : 0, new MarkerSeries("Other effects", AxisSide.Left, qx, qy) { ColorHint = "#3B6EA5" });
        }

        double pad = Math.Max((high - low) * 0.08, 1e-9);
        return new PlotSpec
        {
            Title = title,
            Axes = [new AxisSpec(AxisSide.Bottom, "effect", Min: Math.Min(low, 0) - pad, Max: Math.Max(high, 0) + pad), new AxisSpec(AxisSide.Left, "normal quantile")],
            Series = series,
            Legend = LegendCorner.LowerRight,
        };
    }

    /// <summary>The absolute effects from largest to smallest, with the line an effect must pass to count as active.</summary>
    public static PlotSpec Pareto(string title, FactorialResult result, double threshold, string thresholdName)
    {
        var sorted = result.Effects.OrderByDescending(e => Math.Abs(e.Effect)).ToList();
        int m = sorted.Count;
        double[] x = [.. Enumerable.Range(1, m).Select(i => (double)i)];
        List<PlotSeries> series = [new BarSeries("|effect|", AxisSide.Left, x, [.. sorted.Select(e => Math.Abs(e.Effect))], 0.6) { ColorHint = "#3B6EA5" }];
        double top = Math.Max(sorted[0].Effect is var e0 ? Math.Abs(e0) : 0, double.IsFinite(threshold) ? threshold : 0);

        if (double.IsFinite(threshold) && threshold > 0)
        {
            series.Add(new LineSeries(thresholdName, AxisSide.Left, [0.5, m + 0.5], [threshold, threshold]) { ColorHint = "#C0392B", Width = 2 });
        }

        return new PlotSpec
        {
            Title = title,
            ShowLegend = double.IsFinite(threshold) && threshold > 0,
            Axes =
            [
                new AxisSpec(AxisSide.Bottom, "effect", Min: 0.5, Max: m + 0.5, TickLabels: [.. sorted.Select(e => e.Name)]),
                new AxisSpec(AxisSide.Left, "|effect|", Min: 0, Max: top * 1.1 + 1e-9),
            ],
            Series = series,
        };
    }

    /// <summary>Each factor's mean response at its low (−1) and high (+1) level: the steeper the line, the larger the main effect.</summary>
    public static PlotSpec MainEffects(string title, FactorialResult result, string valueLabel)
    {
        List<PlotSeries> series = [];
        for (int j = 0; j < result.K; j++)
        {
            int[] c = result.Coded[j];
            double lowMean = Mean(result.Response, c, -1), highMean = Mean(result.Response, c, 1);
            string name = $"{Factorial.Letters[j]} {result.Factors[j]}";
            series.Add(new LineSeries(name, AxisSide.Left, [-1, 1], [lowMean, highMean]) { ColorHint = Palette[j % Palette.Length], Width = 2 });
            series.Add(new MarkerSeries(string.Empty, AxisSide.Left, [-1, 1], [lowMean, highMean]) { ColorHint = Palette[j % Palette.Length] });
        }

        series.Add(new LineSeries("Grand mean", AxisSide.Left, [-1.2, 1.2], [result.GrandMean, result.GrandMean]) { ColorHint = "#B8C4D0", Width = 1 });

        return new PlotSpec
        {
            Title = title,
            Axes =
            [
                new AxisSpec(AxisSide.Bottom, "coded level (−1 low, +1 high)", Min: -1.3, Max: 1.3, TickLabels: null),
                new AxisSpec(AxisSide.Left, $"mean {valueLabel}"),
            ],
            Series = series,
        };
    }

    /// <summary>The mean response at the four combinations of two factors: parallel lines mean no interaction.</summary>
    public static PlotSpec Interaction(string title, FactorialResult result, int a, int b, string valueLabel)
    {
        int[] ca = result.Coded[a], cb = result.Coded[b];
        List<PlotSeries> series = [];

        foreach ((int level, string colour) in new[] { (-1, "#3B6EA5"), (1, "#C0392B") })
        {
            double[] y = [.. new[] { -1, 1 }.Select(la => Mean(result.Response, ca, la, cb, level))];
            string name = $"{Factorial.Letters[b]} {result.Factors[b]} {(level < 0 ? "low" : "high")} ({(level < 0 ? result.Low[b] : result.High[b]):G6})";
            series.Add(new LineSeries(name, AxisSide.Left, [-1, 1], y) { ColorHint = colour, Width = 2 });
            series.Add(new MarkerSeries(string.Empty, AxisSide.Left, [-1, 1], y) { ColorHint = colour });
        }

        return new PlotSpec
        {
            Title = title,
            Axes =
            [
                new AxisSpec(AxisSide.Bottom, $"{Factorial.Letters[a]} {result.Factors[a]} (−1 = {result.Low[a]:G6}, +1 = {result.High[a]:G6})", Min: -1.3, Max: 1.3),
                new AxisSpec(AxisSide.Left, $"mean {valueLabel}"),
            ],
            Series = series,
        };
    }

    private static double Mean(IReadOnlyList<double> y, int[] c, int level, int[]? c2 = null, int level2 = 0)
    {
        double sum = 0;
        int count = 0;
        for (int i = 0; i < y.Count; i++)
        {
            if (c[i] == level && (c2 is null || c2[i] == level2))
            {
                sum += y[i];
                count++;
            }
        }

        return count > 0 ? sum / count : double.NaN;
    }
}
