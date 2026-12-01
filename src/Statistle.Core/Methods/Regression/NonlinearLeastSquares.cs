using System.ComponentModel;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;

namespace Statistle.Core.Methods.Regression;

/// <summary>The nonlinear models of Module 15, each a curve with two or three parameters an engineer can read.</summary>
public enum NonlinearForm
{
    [Description("Exponential: y = a·e^(b·x)")]
    Exponential = 0,

    [Description("Rise to a limit: y = a·(1 − e^(−b·x))")]
    RiseToLimit,

    [Description("Decay to a floor: y = c + a·e^(−b·x)")]
    DecayToFloor,

    [Description("Power: y = a·x^b")]
    Power,

    [Description("Saturation (Michaelis–Menten): y = a·x/(b + x)")]
    Saturation,

    [Description("Logistic (S-curve): y = a/(1 + e^(−b·(x − c)))")]
    Logistic,
}

/// <summary>One parameter of a nonlinear fit with its large-sample inference.</summary>
public sealed record NonlinearParameter(string Name, double Estimate, double StandardError, double T, double PValue, double Lower, double Upper);

/// <summary>
/// The model as functions: the curve, its gradient in the parameters (the Jacobian's row), and how to start.
/// </summary>
public sealed record NonlinearModel(
    NonlinearForm Form,
    IReadOnlyList<string> Names,
    Func<double, double[], double> Curve,
    Func<double, double[], double[]> Gradient,
    string Equation)
{
    public int Parameters => Names.Count;
}

/// <summary>A converged nonlinear least-squares fit.</summary>
public sealed class NonlinearFit
{
    public required NonlinearModel Model { get; init; }

    public required double[] Estimates { get; init; }

    public required IReadOnlyList<NonlinearParameter> Parameters { get; init; }

    public required double[] Start { get; init; }

    public required double[] Fitted { get; init; }

    public required double[] Residuals { get; init; }

    public required double SumSquaresError { get; init; }

    public required double SumSquaresTotal { get; init; }

    public int N => Fitted.Length;

    public double DegreesOfFreedomError => N - Model.Parameters;

    public double ResidualStandardError => Math.Sqrt(SumSquaresError / DegreesOfFreedomError);

    /// <summary>1 − SS_E/SS_T: the share of y's variation the curve accounts for (no adjusted version is standard here).</summary>
    public double RSquared => SumSquaresTotal > 0 ? 1 - SumSquaresError / SumSquaresTotal : double.NaN;

    public required int Iterations { get; init; }

    public double Predict(double x) => Model.Curve(x, Estimates);
}

/// <summary>
/// Nonlinear least squares by the Levenberg–Marquardt method: minimise SS_E(θ) = Σ(yᵢ − f(xᵢ; θ))² from a starting θ,
/// each step solving (JᵀJ + λ·diag(JᵀJ))δ = Jᵀr, λ shrinking after a step that lowers SS_E and growing after one that does
/// not (Levenberg 1944, Marquardt 1963). At the minimum the standard errors are the large-sample ones,
/// √(σ̂²[(JᵀJ)⁻¹]ⱼⱼ) with σ̂² = SS_E/(n − p), and t on n − p degrees of freedom — what scipy's curve_fit (pcov) and
/// R's summary(nls) report (Bates and Watts 1988, §2.3). Checked against NIST StRD's certified values (Misra1a, DanWood,
/// Misra1d, Rat42).
/// </summary>
public static class NonlinearLeastSquares
{
    public static NonlinearModel Model(NonlinearForm form) => form switch
    {
        NonlinearForm.Exponential => new(form, ["a", "b"],
            (x, p) => p[0] * Math.Exp(p[1] * x),
            (x, p) => { double e = Math.Exp(p[1] * x); return [e, p[0] * x * e]; },
            "y = a·e^(b·x)"),
        NonlinearForm.RiseToLimit => new(form, ["a", "b"],
            (x, p) => p[0] * (1 - Math.Exp(-p[1] * x)),
            (x, p) => { double e = Math.Exp(-p[1] * x); return [1 - e, p[0] * x * e]; },
            "y = a·(1 − e^(−b·x))"),
        NonlinearForm.DecayToFloor => new(form, ["a", "b", "c"],
            (x, p) => p[2] + p[0] * Math.Exp(-p[1] * x),
            (x, p) => { double e = Math.Exp(-p[1] * x); return [e, -p[0] * x * e, 1]; },
            "y = c + a·e^(−b·x)"),
        NonlinearForm.Power => new(form, ["a", "b"],
            (x, p) => p[0] * Math.Pow(x, p[1]),
            (x, p) => { double v = Math.Pow(x, p[1]); return [v, p[0] * v * Math.Log(x)]; },
            "y = a·x^b"),
        NonlinearForm.Saturation => new(form, ["a", "b"],
            (x, p) => p[0] * x / (p[1] + x),
            (x, p) => { double d = p[1] + x; return [x / d, -p[0] * x / (d * d)]; },
            "y = a·x/(b + x)"),
        NonlinearForm.Logistic => new(form, ["a", "b", "c"],
            (x, p) => p[0] / (1 + Math.Exp(-p[1] * (x - p[2]))),
            (x, p) =>
            {
                double e = Math.Exp(-p[1] * (x - p[2])), d = 1 + e;
                return [1 / d, p[0] * (x - p[2]) * e / (d * d), -p[0] * p[1] * e / (d * d)];
            },
            "y = a/(1 + e^(−b·(x − c)))"),
        _ => throw new ArgumentOutOfRangeException(nameof(form)),
    };

    /// <summary>Why the data cannot be fitted by this model at all (a power curve needs x &gt; 0), or null.</summary>
    public static string? Unsuitable(NonlinearForm form, IReadOnlyList<double> x, IReadOnlyList<double> y) => form switch
    {
        NonlinearForm.Power when x.Any(v => v <= 0) => "The power model y = a·x^b needs every x above 0 (x^b is not defined at 0 or below for most b).",
        NonlinearForm.Saturation when x.Any(v => v < 0) => "The saturation model y = a·x/(b + x) is for x of 0 or more (a concentration, a load).",
        _ => null,
    };

    /// <summary>
    /// Starting values from a straight-line fit to a linearized form of the model (the usual route in Bates and Watts,
    /// Chapter 3): ln y on x for the exponential, ln y on ln x for the power curve, 1/y on 1/x for the saturation curve, the
    /// logit for the S-curve, and a guessed asymptote for the rise, the floor and the S-curve.
    /// </summary>
    public static double[] AutomaticStart(NonlinearForm form, IReadOnlyList<double> x, IReadOnlyList<double> y)
    {
        int n = x.Count;
        double yMax = y.Max(), yMin = y.Min(), range = Math.Max(yMax - yMin, 1e-12);
        int first = Enumerable.Range(0, n).MinBy(i => x[i]), last = Enumerable.Range(0, n).MaxBy(i => x[i]);
        double xSpan = Math.Max(x.Max() - x.Min(), 1e-12);

        switch (form)
        {
            case NonlinearForm.Exponential:
            {
                double sign = y.All(v => v < 0) ? -1 : 1;
                var (b0, b1, ok) = Line(x, y, (xi, yi) => sign * yi > 0 ? (xi, Math.Log(sign * yi)) : null);
                return ok ? [sign * Math.Exp(b0), b1] : [y.Average(), 0];
            }

            case NonlinearForm.RiseToLimit:
            {
                double a = Math.Abs(yMax) >= Math.Abs(yMin) ? 1.2 * yMax : 1.2 * yMin;
                double sxx = 0, sxz = 0;
                for (int i = 0; i < n; i++)
                {
                    double ratio = y[i] / a;
                    if (ratio < 1 && x[i] > 0)
                    {
                        double z = -Math.Log(1 - ratio);
                        sxx += x[i] * x[i];
                        sxz += x[i] * z;
                    }
                }

                double b = sxx > 0 && sxz > 0 ? sxz / sxx : 1 / Math.Max(x.Average(), 1e-12);
                return [a, b];
            }

            case NonlinearForm.DecayToFloor:
            {
                bool falling = y[first] > y[last];
                double c = falling ? yMin - 0.1 * range : yMax + 0.1 * range;
                var (b0, b1, ok) = Line(x, y, (xi, yi) => (falling ? yi - c : c - yi) is > 0 and var d ? (xi, Math.Log(d)) : null);
                if (!ok)
                {
                    return [falling ? range : -range, 1 / xSpan, c];
                }

                return [falling ? Math.Exp(b0) : -Math.Exp(b0), -b1, c];
            }

            case NonlinearForm.Power:
            {
                var (b0, b1, ok) = Line(x, y, (xi, yi) => xi > 0 && yi > 0 ? (Math.Log(xi), Math.Log(yi)) : null);
                return ok ? [Math.Exp(b0), b1] : [y.Average(), 1];
            }

            case NonlinearForm.Saturation:
            {
                var (b0, b1, ok) = Line(x, y, (xi, yi) => xi > 0 && yi > 0 ? (1 / xi, 1 / yi) : null);
                if (ok && b0 > 0 && b1 > 0)
                {
                    return [1 / b0, b1 / b0];
                }

                double half = x.OrderBy(v => v).ElementAt(n / 2);
                return [1.2 * yMax, Math.Max(half, 1e-6)];
            }

            case NonlinearForm.Logistic:
            {
                double a = yMax + 0.1 * range;
                double floor = Math.Min(0, yMin);
                var (b0, b1, ok) = Line(x, y, (xi, yi) => yi - floor > 0 && a - yi > 0 ? (xi, Math.Log((yi - floor) / (a - yi))) : null);
                if (ok && Math.Abs(b1) > 1e-12)
                {
                    return [a, b1, -b0 / b1];
                }

                return [a, 4 / xSpan, x.Average()];
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(form));
        }
    }

    /// <summary>Least-squares line through the points the transform keeps; ok when at least two with spread in u.</summary>
    private static (double Intercept, double Slope, bool Ok) Line(IReadOnlyList<double> x, IReadOnlyList<double> y, Func<double, double, (double U, double V)?> transform)
    {
        List<(double U, double V)> points = [];
        for (int i = 0; i < x.Count; i++)
        {
            if (transform(x[i], y[i]) is { } p && double.IsFinite(p.U) && double.IsFinite(p.V))
            {
                points.Add(p);
            }
        }

        if (points.Count < 2)
        {
            return (double.NaN, double.NaN, false);
        }

        double mu = points.Average(p => p.U), mv = points.Average(p => p.V);
        double suu = points.Sum(p => (p.U - mu) * (p.U - mu)), suv = points.Sum(p => (p.U - mu) * (p.V - mv));
        if (suu <= 0)
        {
            return (double.NaN, double.NaN, false);
        }

        double slope = suv / suu;
        return (mv - slope * mu, slope, true);
    }

    /// <summary>
    /// Fits the model to the pairs from <paramref name="start"/> (or the automatic start when null). Null with a reason
    /// when there are too few points, the model does not suit the data, or the search does not converge.
    /// </summary>
    public static (NonlinearFit? Fit, string? Problem) Fit(NonlinearForm form, IReadOnlyList<double> x, IReadOnlyList<double> y, double[]? start = null, double confidence = 0.95)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        NonlinearModel model = Model(form);
        int n = x.Count, m = model.Parameters;

        if (n != y.Count)
        {
            return (null, "x and y must have the same number of values.");
        }

        if (n < m + 1)
        {
            return (null, $"At least {m + 1} pairs are needed to fit {m} parameters and estimate the error.");
        }

        if (Unsuitable(form, x, y) is { } unsuitable)
        {
            return (null, unsuitable);
        }

        double[] p0 = start is { } s && s.Length == m && s.All(double.IsFinite) ? [.. s] : AutomaticStart(form, x, y);
        double[] p = [.. p0];

        double Sse(double[] q)
        {
            double sum = 0;
            for (int i = 0; i < n; i++)
            {
                double r = y[i] - model.Curve(x[i], q);
                sum += r * r;
            }

            return double.IsFinite(sum) ? sum : double.PositiveInfinity;
        }

        double sse = Sse(p);
        if (!double.IsFinite(sse))
        {
            return (null, "The curve cannot be worked out at the starting values. Type rough values read from a graph of the data in Start for a and Start for b (and Start for c).");
        }

        double lambda = 1e-3;
        int iterations = 0;
        bool converged = false;

        for (; iterations < 1000; iterations++)
        {
            Matrix<double> j = Jacobian(model, x, p);
            Vector<double> r = Vector<double>.Build.Dense(n, i => y[i] - model.Curve(x[i], p));
            Matrix<double> a = j.TransposeThisAndMultiply(j);
            Vector<double> g = j.TransposeThisAndMultiply(r);

            // Gradient small relative to the fit: at a minimum.
            if (g.AbsoluteMaximum() <= 1e-15 * Math.Max(1, a.Diagonal().AbsoluteMaximum()))
            {
                converged = true;
                break;
            }

            bool improved = false;

            while (lambda < 1e16)
            {
                Matrix<double> damped = a.Clone();
                for (int k = 0; k < m; k++)
                {
                    damped[k, k] += lambda * Math.Max(a[k, k], 1e-300);
                }

                Vector<double> delta;
                try
                {
                    delta = damped.Solve(g);
                }
                catch (ArgumentException)
                {
                    lambda *= 10;
                    continue;
                }

                if (!delta.All(double.IsFinite))
                {
                    lambda *= 10;
                    continue;
                }

                double[] trial = [.. Enumerable.Range(0, m).Select(k => p[k] + delta[k])];
                double trialSse = Sse(trial);

                if (trialSse < sse)
                {
                    double drop = sse - trialSse;
                    bool smallStep = Enumerable.Range(0, m).All(k => Math.Abs(delta[k]) <= 1e-10 * (Math.Abs(p[k]) + 1e-10));
                    p = trial;
                    lambda = Math.Max(lambda / 10, 1e-12);
                    improved = true;

                    if (drop <= 1e-14 * Math.Max(sse, 1e-300) || smallStep)
                    {
                        sse = trialSse;
                        converged = true;
                    }

                    sse = trialSse;
                    break;
                }

                lambda *= 10;
            }

            if (converged)
            {
                break;
            }

            if (!improved)
            {
                // No step lowers SS_E even with heavy damping. That is a minimum only when the gradient, scaled to the
                // curvature, is small there too; otherwise the search has stalled away from one (accuracy review 2026-12-01).
                double stall = Enumerable.Range(0, m).Max(k => Math.Abs(g[k]) / Math.Sqrt(Math.Max(a[k, k], 1e-300) * Math.Max(sse, 1e-300)));
                converged = stall <= 1e-6;
                break;
            }
        }

        if (!converged || !p.All(double.IsFinite))
        {
            return (null, "The search for the least-squares values did not settle. Type rough values read from a graph of the data in Start for a and Start for b (and Start for c), or try another Model.");
        }

        Matrix<double> jacobian = Jacobian(model, x, p);
        Matrix<double> jtj = jacobian.TransposeThisAndMultiply(jacobian);
        // Judge the conditioning on JᵀJ scaled to unit diagonal, so parameters on very different scales do not matter.
        Matrix<double> scaled = Matrix<double>.Build.Dense(m, m, (r, c) => jtj[r, c] / Math.Sqrt(Math.Max(jtj[r, r], 1e-300) * Math.Max(jtj[c, c], 1e-300)));
        if (jtj.Diagonal().Any(v => !(v > 0)) || scaled.Determinant() is var det && (!double.IsFinite(det) || det < 1e-14))
        {
            return (null, "The parameters cannot all be estimated from these x values (the curve is flat in one of them). Use data that cover more of the curve.");
        }

        Matrix<double> inverse = jtj.Inverse();
        double df = n - m;
        double sigma2 = sse / df;
        double tCrit = StudentT.InvCDF(0, 1, df, 1 - (1 - confidence) / 2);
        List<NonlinearParameter> parameters = [];

        for (int k = 0; k < m; k++)
        {
            double se = Math.Sqrt(sigma2 * inverse[k, k]);
            double t = se > 0 ? p[k] / se : double.NaN;
            double pv = double.IsNaN(t) ? double.NaN : 2 * (1 - StudentT.CDF(0, 1, df, Math.Abs(t)));
            parameters.Add(new NonlinearParameter(model.Names[k], p[k], se, t, pv, p[k] - tCrit * se, p[k] + tCrit * se));
        }

        double mean = y.Average();
        double[] fitted = [.. Enumerable.Range(0, n).Select(i => model.Curve(x[i], p))];

        return (new NonlinearFit
        {
            Model = model,
            Estimates = p,
            Parameters = parameters,
            Start = p0,
            Fitted = fitted,
            Residuals = [.. Enumerable.Range(0, n).Select(i => y[i] - fitted[i])],
            SumSquaresError = sse,
            SumSquaresTotal = y.Sum(v => (v - mean) * (v - mean)),
            Iterations = iterations,
        }, null);
    }

    private static Matrix<double> Jacobian(NonlinearModel model, IReadOnlyList<double> x, double[] p)
    {
        Matrix<double> j = Matrix<double>.Build.Dense(x.Count, model.Parameters);
        for (int i = 0; i < x.Count; i++)
        {
            double[] row = model.Gradient(x[i], p);
            for (int k = 0; k < row.Length; k++)
            {
                j[i, k] = row[k];
            }
        }

        return j;
    }
}
