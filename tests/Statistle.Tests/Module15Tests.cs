using System.Globalization;
using Statistle.Core.Analyses;
using Statistle.Core.Document;
using Statistle.Core.Domain;
using Statistle.Core.Methods;
using Statistle.Core.Methods.Inference;
using Statistle.Core.Methods.Regression;

namespace Statistle.Tests;

/// <summary>
/// Module 15 (Part II): nonlinear least squares against NIST's certified values and scipy's curve_fit, the two-level
/// factorial against statsmodels' anova_lm and the published effects of Montgomery's filtration-rate experiment, and the
/// multiple regression's built terms, partial F-test and stationary point against statsmodels and numpy. Every reference
/// number here was computed once, at build time, by scipy 1.18 / statsmodels 0.15 (or is NIST's certified value), and is
/// stored: the tests run without Python.
/// </summary>
public class NonlinearRegressionTests
{
    // NIST StRD nonlinear regression, data sets Misra1a/Misra1d (the same data, two models) and DanWood, Rat42.
    private static readonly double[] MisraX = [77.6, 114.9, 141.1, 190.8, 239.9, 289.0, 332.8, 378.4, 434.8, 477.3, 536.8, 593.1, 689.1, 760.0];
    private static readonly double[] MisraY = [10.07, 14.73, 17.94, 23.93, 29.61, 35.18, 40.02, 44.82, 50.76, 55.05, 61.01, 66.40, 75.47, 81.78];

    private static void Close(double expected, double actual, double relative) =>
        Assert.True(Math.Abs(actual - expected) <= relative * Math.Abs(expected), $"expected {expected:R}, got {actual:R}");

    [Fact]
    public void Misra1a_rise_to_a_limit_matches_NISTs_certified_values()
    {
        (NonlinearFit? fit, string? problem) = NonlinearLeastSquares.Fit(NonlinearForm.RiseToLimit, MisraX, MisraY);
        Assert.Null(problem);
        Assert.NotNull(fit);
        // Certified: b1 = 2.3894212918E+02 (2.7070075241E+00), b2 = 5.5015643181E-04 (7.2668688436E-06), RSS 1.2455138894E-01, sd 1.0187876330E-01.
        Close(238.94212918, fit.Estimates[0], 1e-7);
        Close(5.5015643181e-4, fit.Estimates[1], 1e-7);
        Close(2.7070075241, fit.Parameters[0].StandardError, 1e-5);
        Close(7.2668688436e-6, fit.Parameters[1].StandardError, 1e-5);
        Close(0.12455138894, fit.SumSquaresError, 1e-8);
        Close(0.10187876330, fit.ResidualStandardError, 1e-8);
        Assert.Equal(12, fit.DegreesOfFreedomError);
    }

    [Fact]
    public void DanWood_power_curve_matches_NISTs_certified_values()
    {
        (NonlinearFit? fit, _) = NonlinearLeastSquares.Fit(NonlinearForm.Power, [1.309, 1.471, 1.490, 1.565, 1.611, 1.680], [2.138, 3.421, 3.597, 4.340, 4.882, 5.660]);
        Assert.NotNull(fit);
        // Certified: b1 = 7.6886226176E-01 (1.8281973860E-02), b2 = 3.8604055871E+00 (5.1726610913E-02), RSS 4.3173084083E-03.
        Close(0.76886226176, fit.Estimates[0], 1e-6);
        Close(3.8604055871, fit.Estimates[1], 1e-6);
        Close(0.018281973860, fit.Parameters[0].StandardError, 1e-4);
        Close(0.051726610913, fit.Parameters[1].StandardError, 1e-4);
        Close(4.3173084083e-3, fit.SumSquaresError, 1e-7);
    }

    [Fact]
    public void Misra1d_and_Rat42_reparametrized_match_NIST_and_scipy()
    {
        // Misra1d: y = b1·b2·x/(1 + b2·x) is the saturation curve with a = b1 and b = 1/b2. Certified b1 = 4.3736970754E+02,
        // b2 = 3.0227324449E-04, RSS 5.6419295283E-02; scipy: SE(a) 3.6489179, SE(b) 32.105333.
        (NonlinearFit? sat, _) = NonlinearLeastSquares.Fit(NonlinearForm.Saturation, MisraX, MisraY);
        Assert.NotNull(sat);
        Close(437.36970754, sat.Estimates[0], 1e-6);
        Close(1 / 3.0227324449e-4, sat.Estimates[1], 1e-6);
        Close(5.6419295283e-2, sat.SumSquaresError, 1e-7);
        Close(3.6489179, sat.Parameters[0].StandardError, 1e-4);
        Close(32.105333, sat.Parameters[1].StandardError, 1e-4);

        // Rat42: y = b1/(1 + exp(b2 − b3·x)) is the S-curve with a = b1, b = b3, c = b2/b3. Certified b1 = 7.2462237576E+01,
        // b2 = 2.6180768402E+00, b3 = 6.7359200066E-02, RSS 8.0565229338E+00.
        (NonlinearFit? s, _) = NonlinearLeastSquares.Fit(NonlinearForm.Logistic, [9, 14, 21, 28, 42, 57, 63, 70, 79], [8.93, 10.80, 18.59, 22.33, 39.35, 56.11, 61.73, 64.62, 67.08]);
        Assert.NotNull(s);
        Close(72.462237576, s.Estimates[0], 1e-6);
        Close(0.067359200066, s.Estimates[1], 1e-5);
        Close(2.6180768402 / 0.067359200066, s.Estimates[2], 1e-5);
        Close(8.0565229338, s.SumSquaresError, 1e-7);
    }

    [Fact]
    public void Exponential_and_decay_to_a_floor_match_scipy_curve_fit()
    {
        (NonlinearFit? e, _) = NonlinearLeastSquares.Fit(NonlinearForm.Exponential, [0, 1, 2, 3, 4, 5, 6, 8], [100, 74, 55, 41, 30.5, 22.8, 16.9, 9.3]);
        Assert.NotNull(e);
        Close(99.83339828, e.Estimates[0], 1e-7);
        Close(-0.29673844, e.Estimates[1], 1e-6);
        Close(0.1216674, e.Parameters[0].StandardError, 1e-5);
        Close(0.00065497, e.Parameters[1].StandardError, 1e-4);
        Close(0.12124614082867197, e.SumSquaresError, 1e-7);

        // A casting cooling toward room temperature (not the data of item 15.3's exercise).
        (NonlinearFit? floor, _) = NonlinearLeastSquares.Fit(NonlinearForm.DecayToFloor, [0, 2, 4, 6, 8, 10, 14, 18, 24, 30], [404, 330, 276, 219, 180, 148, 105, 75, 55, 33]);
        Assert.NotNull(floor);
        Close(383.734193, floor.Estimates[0], 1e-6);
        Close(0.109254101, floor.Estimates[1], 1e-6);
        Close(21.7763466, floor.Estimates[2], 1e-6);
        Close(4.07209537, floor.Parameters[0].StandardError, 1e-5);
        Close(0.00310928235, floor.Parameters[1].StandardError, 1e-5);
        Close(3.82362047, floor.Parameters[2].StandardError, 1e-5);
        Close(95.63752066781178, floor.SumSquaresError, 1e-7);
        Close(64.93435857902685, floor.Predict(20), 1e-7);
    }

    [Fact]
    public void The_analysis_fits_its_own_example_and_says_what_stops_a_fit()
    {
        // The oxygen-demand example it opens with: scipy a = 29.105136 (0.12113237), b = 0.26903244 (0.00279589), Shapiro W 0.905883.
        var nl = new NonlinearRegression();
        Assert.Null(nl.Problem);
        Assert.Equal(29.105136, nl.A, 5);
        Assert.Equal(0.26903244, nl.B, 6);
        Assert.Equal(0.12113237, nl.ASe, 6);
        Assert.Equal(0.00279589, nl.BSe, 7);
        Assert.Equal(Math.Sqrt(0.10062497327867734 / 6), nl.ResidualSe, 7);
        Assert.Equal(0.905883391076059, nl.ShapiroW, 4);
        Assert.Contains("worked out from a straight-line fit", nl.Search, StringComparison.Ordinal);
        Assert.True(double.IsNaN(nl.C));

        // The same minimum from a start of the learner's own.
        nl.StartA = 50;
        nl.StartB = 1;
        nl.Recalculate();
        Assert.Equal(29.105136, nl.A, 5);
        Assert.Contains("your values", nl.Search, StringComparison.Ordinal);

        // A three-parameter model shows c; a power curve refuses x = 0.
        nl.Form = NonlinearForm.DecayToFloor;
        Assert.Contains(MethodScope.VisibleProperties(nl), p => p.XmlName == nameof(NonlinearRegression.C));
        nl.Form = NonlinearForm.Power;
        Assert.DoesNotContain(MethodScope.VisibleProperties(nl), p => p.XmlName == nameof(NonlinearRegression.C));
        nl.StartA = nl.StartB = double.NaN;
        nl.Data.Add(0, 1);
        nl.Recalculate();
        Assert.Contains("x above 0", nl.Problem, StringComparison.Ordinal);
    }
}

public class FactorialDesignTests
{
    /// <summary>A project with one table of runs.</summary>
    public static FactorialDesign Design(string name, IReadOnlyDictionary<string, double[]> columns, string response, Action<FactorialDesign>? set = null)
    {
        var project = new StatistleDocument();
        DataTable table = project.AddTable(name);
        foreach ((string column, double[] values) in columns)
        {
            table.Columns.AddColumn(column, values);
        }

        var design = new FactorialDesign { Project = project, Table = table.Id.ToString(CultureInfo.InvariantCulture), Response = response };
        set?.Invoke(design);
        design.Recalculate();
        return design;
    }

    private static double[] Coded(int k, int reps, int factor) =>
        [.. Enumerable.Range(0, (1 << k) * reps).Select(i => ((i % (1 << k)) >> factor & 1) == 1 ? 1.0 : -1.0)];

    /// <summary>Item 15.5's moulding experiment: 2³, two replicates, in standard order.</summary>
    public static FactorialDesign Shrinkage(Action<FactorialDesign>? set = null) => Design("Moulding", new Dictionary<string, double[]>
    {
        ["Temperature"] = [.. Coded(3, 2, 0).Select(v => v > 0 ? 240.0 : 200)],
        ["Pressure"] = [.. Coded(3, 2, 1).Select(v => v > 0 ? 90.0 : 60)],
        ["Hold time"] = [.. Coded(3, 2, 2).Select(v => v > 0 ? 8.0 : 4)],
        ["Shrinkage"] = [1.88, 1.42, 2.03, 1.54, 1.56, 1.27, 1.59, 1.48, 1.97, 1.4, 2.02, 1.51, 1.59, 1.33, 1.63, 1.44],
    }, "Shrinkage", set);

    [Fact]
    public void A_replicated_2_cubed_matches_statsmodels_anova_lm()
    {
        FactorialDesign d = Shrinkage(x => x.EffectOf = "AC");
        Assert.Null(d.Problem);
        Assert.Equal(3, d.K);
        Assert.Equal(2, d.Replicates);
        Assert.StartsWith("2^3 full factorial, 2 replicates", d.Design, StringComparison.Ordinal);
        Assert.Equal(8, d.DfError);
        // statsmodels: ols('y ~ A*B*C').fit(); anova_lm(fit, typ=2): MS_E 0.001075; A:C SS 0.08703 (F 80.95349, p 0.00002).
        Assert.Equal(0.001075, d.MsError, 9);
        Assert.Equal(0.1475, d.ChosenEffect, 9);
        Assert.Equal(0.07375, d.ChosenCoefficient, 9);
        Assert.Equal(0.1475 * 0.1475 * 16 / 4, d.ChosenSs, 9);
        Assert.Equal(80.95349, d.ChosenF, 4);
        Effect(d, "A", -0.36, 482.23256);
        Effect(d, "B", 0.1025, 39.09302);
        Effect(d, "AB", 0.035, 4.55814);
        Effect(d, "C", -0.235, 205.48837);
        Effect(d, "BC", -0.005, 0.09302);
        Effect(d, "ABC", 0.0275, 2.81395);
        Assert.Equal(0.76815, d.Result!.Effects.Single(e => e.Name == "BC").P, 4);
        Assert.Equal("A, C, AC, B (p < 0.05)", d.ActiveEffects);
        Assert.Equal("None: a full factorial", d.DefiningRelation);

        // By the factors' names, in either order.
        d.EffectOf = "Hold time * Temperature";
        d.Recalculate();
        Assert.Equal(0.1475, d.ChosenEffect, 9);
    }

    private static void Effect(FactorialDesign d, string name, double effect, double f)
    {
        FactorialEffect e = d.Result!.Effects.Single(x => x.Name == name);
        Assert.Equal(effect, e.Effect, 9);
        Assert.Equal(f, e.F, 4);
    }

    [Fact]
    public void Montgomerys_filtration_rate_effects_and_Lenths_margins()
    {
        // Montgomery, Design and Analysis of Experiments, Example 6.2 (2⁴, one replicate): the published effects, and
        // Lenth's PSE 2.625, ME 6.747777, SME 13.698960 as computed by numpy/scipy from Lenth (1989).
        double[] y = [45, 71, 48, 65, 68, 60, 80, 65, 43, 100, 45, 104, 75, 86, 70, 96];
        FactorialDesign d = Design("Filtration", new Dictionary<string, double[]>
        {
            ["A"] = Coded(4, 1, 0), ["B"] = Coded(4, 1, 1), ["C"] = Coded(4, 1, 2), ["D"] = Coded(4, 1, 3), ["Rate"] = y,
        }, "Rate");
        Assert.Null(d.Problem);
        Assert.Equal(0, d.DfError);
        var published = new Dictionary<string, double>
        {
            ["A"] = 21.625, ["B"] = 3.125, ["C"] = 9.875, ["D"] = 14.625, ["AB"] = 0.125, ["AC"] = -18.125, ["AD"] = 16.625, ["BC"] = 2.375,
            ["BD"] = -0.375, ["CD"] = -1.125, ["ABC"] = 1.875, ["ABD"] = 4.125, ["ACD"] = -1.625, ["BCD"] = -2.625, ["ABCD"] = 1.375,
        };
        Assert.Equal(published.Count, d.Result!.Effects.Count);
        foreach (FactorialEffect e in d.Result.Effects)
        {
            Assert.Equal(published[e.Name], e.Effect, 9);
        }

        Assert.Equal(2.625, d.LenthPse, 9);
        Assert.Equal(6.747777318545326, d.LenthMargin, 6);
        Assert.Equal(13.698959562802404, d.LenthSimultaneous, 6);
        Assert.Equal("A, AC, AD, D, C (beyond Lenth's margin of error)", d.ActiveEffects);
        Assert.True(double.IsNaN(d.MsError));
        Assert.Contains(MethodScope.VisibleProperties(d), p => p.XmlName == nameof(FactorialDesign.LenthPse));
        Assert.DoesNotContain(MethodScope.VisibleProperties(d), p => p.XmlName == nameof(FactorialDesign.MsError));

        // Pooling the three- and four-factor interactions gives error to test against.
        d.Terms = FactorialTerms.UpToTwoFactor;
        d.Recalculate();
        Assert.Equal(5, d.DfError);
        Assert.Equal(10, d.Result!.Effects.Count);
    }

    /// <summary>A half fraction like item 15.6's: D = ABC, eight runs, with an AC = BD interaction.</summary>
    public static FactorialDesign HalfFraction(Action<FactorialDesign>? set = null)
    {
        double[] a = Coded(3, 1, 0), b = Coded(3, 1, 1), c = Coded(3, 1, 2);
        return Design("Catalyst", new Dictionary<string, double[]>
        {
            ["Temperature"] = a, ["Concentration"] = b, ["Stirring"] = c, ["Time"] = [.. Enumerable.Range(0, 8).Select(i => a[i] * b[i] * c[i])],
            ["Yield"] = [57.7, 72.9, 67.9, 67.3, 68.1, 76.5, 61.5, 87.1],
        }, "Yield", set);
    }

    [Fact]
    public void A_half_fraction_finds_its_defining_relation_aliases_and_resolution()
    {
        FactorialDesign d = HalfFraction(x => x.Terms = FactorialTerms.UpToTwoFactor);
        Assert.Null(d.Problem);
        FactorialResult r = d.Result!;
        Assert.Equal(1, r.FractionPower);
        Assert.Equal(["ABCD"], r.DefiningWords);
        Assert.Equal(4, r.Resolution);
        Assert.Equal("I = ABCD", d.DefiningRelation);
        Assert.StartsWith("2^(4−1) fractional factorial, 1/2 fraction, resolution IV", d.Design, StringComparison.Ordinal);
        // Seven estimable effects: A, B, C, D and AB = CD, AC = BD, AD = BC; nothing left for error.
        Assert.Equal(["A", "B", "C", "D", "AB", "AC", "AD"], r.Effects.Select(e => e.Name));
        Assert.Equal(["BC", "BD", "CD"], r.AliasedTerms);
        Assert.Equal("BCD", r.Effects.Single(e => e.Name == "A").Aliases);
        Assert.Equal("BD", r.Effects.Single(e => e.Name == "AC").Aliases);
        Assert.Equal(12.15, r.Effects.Single(e => e.Name == "A").Effect, 9);
        Assert.Equal(4.85, r.Effects.Single(e => e.Name == "AC").Effect, 9);
        Assert.Equal(0, d.DfError);

        // Reading an aliased effect reads its alias chain's estimate.
        d.EffectOf = "BD";
        d.Recalculate();
        Assert.Equal(4.85, d.ChosenEffect, 9);
    }

    [Fact]
    public void Runs_that_are_not_a_two_level_design_are_refused_with_a_reason()
    {
        FactorialDesign three = Design("T", new Dictionary<string, double[]> { ["A"] = [1, 2, 3, 1], ["B"] = [1, 1, 2, 2], ["y"] = [1, 2, 3, 4] }, "y");
        Assert.Contains("two-level factorial needs exactly two", three.Problem, StringComparison.Ordinal);
        FactorialDesign unbalanced = Design("U", new Dictionary<string, double[]> { ["A"] = [-1, 1, -1, 1, 1], ["B"] = [-1, -1, 1, 1, 1], ["y"] = [1, 2, 3, 4, 5] }, "y");
        Assert.Contains("not balanced", unbalanced.Problem, StringComparison.Ordinal);
        FactorialDesign odd = Design("O", new Dictionary<string, double[]> { ["A"] = [-1, 1, -1], ["B"] = [-1, -1, 1], ["y"] = [1, 2, 3] }, "y");
        Assert.NotNull(odd.Problem);
    }
}

public class ModelTermsTests
{
    private static MultipleRegression Fit(Dictionary<string, double[]> columns, string response, string predictors, Action<MultipleRegression>? set = null)
    {
        var project = new StatistleDocument();
        DataTable table = project.AddTable("Data");
        foreach ((string column, double[] values) in columns)
        {
            table.Columns.AddColumn(column, values);
        }

        var m = new MultipleRegression { Project = project, Table = table.Id.ToString(CultureInfo.InvariantCulture), Response = response, Predictors = predictors, Folds = 0 };
        set?.Invoke(m);
        m.Recalculate();
        return m;
    }

    public static readonly double[] Feed = [0.10, 0.15, 0.20, 0.25, 0.30, 0.35, 0.40, 0.45, 0.10, 0.15, 0.20, 0.25, 0.30, 0.35, 0.40, 0.45];
    public static readonly double[] Coolant = [0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1];
    public static readonly double[] Roughness = [0.9, 1.3, 1.43, 1.8, 2.31, 2.62, 2.82, 3.03, 0.48, 0.63, 0.97, 0.91, 1.13, 1.26, 1.62, 1.61];

    [Fact]
    public void An_interaction_term_and_the_partial_F_test_match_statsmodels()
    {
        // statsmodels OLS on feed, coolant, feed·coolant: 0.2852, 6.331, −0.1224, −3.0095; compare_f_test against feed alone:
        // F 209.28733762933717, p 4.68593845202868e-10, q 2.
        MultipleRegression m = Fit(new() { ["Feed"] = Feed, ["Coolant"] = Coolant, ["Roughness"] = Roughness }, "Roughness", "Feed, Coolant, Feed*Coolant",
            x => { x.TermsToTest = "Coolant, Coolant*Feed"; x.CoefficientOf = "Feed*Coolant"; });
        Assert.Null(m.Problem);
        Assert.Equal("Feed, Coolant, Feed*Coolant", m.PredictorsUsed);
        Assert.Equal(-3.0095, m.ChosenEstimate, 4);
        Assert.Equal(2, m.PartialQ);
        Assert.Equal(209.28733762933717, m.PartialF, 6);
        Assert.True(m.PartialP < 1e-8);
        Assert.Equal(0.9839, m.AdjustedRSquared, 4);
        Assert.Contains(MethodScope.VisibleProperties(m), p => p.XmlName == nameof(MultipleRegression.PartialF));
        Assert.DoesNotContain(MethodScope.VisibleProperties(m), p => p.XmlName == nameof(MultipleRegression.StationaryX1));

        // A term not in the model is named; with no terms to test the partial F is hidden.
        m.TermsToTest = "Feed^2";
        m.Recalculate();
        Assert.Contains("not a term of the fitted model", m.Problem, StringComparison.Ordinal);
        m.TermsToTest = string.Empty;
        m.Recalculate();
        Assert.DoesNotContain(MethodScope.VisibleProperties(m), p => p.XmlName == nameof(MultipleRegression.PartialF));
    }

    [Fact]
    public void Item_15_2s_example_steps_say_what_statsmodels_says()
    {
        // Item 15.2's reactor, as its example to try promises (statsmodels and the same 5-fold loop, computed once):
        // line adj R² 0.1404, CV 12.5205; quadratic 0.9903, CV 0.9019, VIF 171.156; cubic 0.9890, CV 1.7459; centred VIF 1.15625, Tc_s 1.032062.
        double[] t = [60, 65, 70, 75, 80, 85, 90, 95, 100, 105];
        double[] y = [68.0, 76.3, 83.5, 86.2, 91.0, 92.5, 91.4, 88.3, 84.5, 79.7];
        var columns = new Dictionary<string, double[]> { ["Temperature"] = t, ["Tc"] = [.. t.Select(v => v - 85)], ["Yield"] = y };
        MultipleRegression line = Fit(columns, "Yield", "Temperature", x => x.Folds = 5);
        Assert.Equal(0.1404, line.AdjustedRSquared, 4);
        Assert.Equal(12.5205, line.CvRmse, 2);
        Assert.Equal(string.Empty, line.StationaryPoint);
        MultipleRegression quadratic = Fit(columns, "Yield", "Temperature, Temperature^2", x => x.Folds = 5);
        Assert.Equal(0.9903, quadratic.AdjustedRSquared, 4);
        Assert.Equal(0.9019, quadratic.CvRmse, 2);
        Assert.Equal(171.156, quadratic.MaxVif, 2);
        MultipleRegression cubic = Fit(columns, "Yield", "Temperature, Temperature^2, Temperature^3", x => x.Folds = 5);
        Assert.Null(cubic.Problem);
        Assert.Equal(0.9890, cubic.AdjustedRSquared, 4);
        Assert.Equal(1.7459, cubic.CvRmse, 2);
        MultipleRegression centred = Fit(columns, "Yield", "Tc, Tc^2", x => x.Folds = 5);
        Assert.Equal(quadratic.RSquared, centred.RSquared, 10);
        Assert.Equal(1.15625, centred.MaxVif, 4);
        Assert.Equal(1.032062, centred.StationaryX1, 5);

        // Item 15.1's steps: the parallel lines, and the interaction alone (t² = 48.717).
        var machining = new Dictionary<string, double[]> { ["Feed"] = Feed, ["Coolant"] = Coolant, ["Roughness"] = Roughness };
        MultipleRegression parallel = Fit(machining, "Roughness", "Feed, Coolant", x => x.TermsToTest = "Coolant");
        Assert.Equal(0.9248, parallel.AdjustedRSquared, 4);
        Assert.Equal(0.2135, parallel.ResidualSe, 4);
        Assert.Equal(79.1892, parallel.PartialF, 3);
        Assert.Equal(48.7172, Fit(machining, "Roughness", "Feed, Coolant, Feed*Coolant", x => x.TermsToTest = "Feed*Coolant").PartialF, 3);
        Assert.Equal(0.5049, Fit(machining, "Roughness", "Feed").AdjustedRSquared, 4);
    }

    [Fact]
    public void Terms_are_read_in_every_spelling_the_book_shows_and_a_miss_is_named()
    {
        // UX review 2026-12-01: Feed:Coolant, Coolant*Feed, Speed², Speed**2 are the same terms; Coefficient to read in any order.
        var machining = new Dictionary<string, double[]> { ["Feed"] = Feed, ["Coolant"] = Coolant, ["Roughness"] = Roughness };
        MultipleRegression colon = Fit(machining, "Roughness", "Feed, Coolant, Feed:Coolant", x => { x.CoefficientOf = "Coolant * Feed"; x.TermsToTest = "coolant, coolant:feed"; });
        Assert.Null(colon.Problem);
        Assert.Equal(-3.0095, colon.ChosenEstimate, 4);
        Assert.Equal(209.28733762933717, colon.PartialF, 6);
        Assert.Equal(colon.RSquared, Fit(machining, "Roughness", "Feed, Coolant, Feed*Coolant").RSquared, 12);
        Assert.Contains("listed twice", Fit(machining, "Roughness", "Feed, Coolant, Feed*Coolant, Coolant*Feed").Problem, StringComparison.Ordinal);
        MultipleRegression squared = Fit(machining, "Roughness", "Feed, Feed²", x => x.CoefficientOf = "Feed**2");
        Assert.Null(squared.Problem);
        Assert.False(double.IsNaN(squared.ChosenEstimate));
        Assert.Contains("nothing on one side", Fit(machining, "Roughness", "Feed, Feed*").Problem, StringComparison.Ordinal);
        Assert.Contains("is not a term of the model", Fit(machining, "Roughness", "Feed, Coolant", x => x.CoefficientOf = "Feeed").Problem, StringComparison.Ordinal);

        // A model with a square but no product: the stationary-point rows stay and name what is missing.
        double[] x1 = [-1, 1, -1, 1, -1.414, 1.414, 0, 0, 0, 0, 0, 0, 0];
        double[] x2 = [-1, -1, 1, 1, 0, 0, -1.414, 1.414, 0, 0, 0, 0, 0];
        double[] y = [75.5, 77.8, 71.3, 77.4, 72.2, 77.3, 78.0, 73.8, 79.5, 80.3, 80.1, 80.3, 79.7];
        MultipleRegression partial = Fit(new() { ["x1"] = x1, ["x2"] = x2, ["Yield"] = y }, "Yield", "x1, x2, x1^2, x2^2");
        Assert.Contains(MethodScope.VisibleProperties(partial), p => p.XmlName == nameof(MultipleRegression.StationaryNature));
        Assert.Contains("missing: x1*x2", partial.StationaryNature, StringComparison.Ordinal);
    }

    [Fact]
    public void A_quadratic_in_one_variable_finds_its_minimum()
    {
        // Item 15.2's van: statsmodels 10.163636 − 0.090462·s + 0.000693·s²; −b₁/(2b₂) = 65.25136612021804; partial F for s² 49.19272254165426.
        double[] speed = [30, 40, 50, 60, 70, 80, 90, 100, 110, 120];
        double[] fuel = [8.0, 7.9, 7.2, 7.2, 7.2, 7.5, 7.3, 8.4, 8.6, 9.2];
        MultipleRegression m = Fit(new() { ["Speed"] = speed, ["Fuel"] = fuel }, "Fuel", "Speed, Speed^2", x => x.TermsToTest = "Speed^2");
        Assert.Null(m.Problem);
        Assert.Equal(65.25136612021804, m.StationaryX1, 6);
        Assert.True(double.IsNaN(m.StationaryX2));
        Assert.StartsWith("A minimum", m.StationaryNature, StringComparison.Ordinal);
        Assert.Contains("inside the range", m.StationaryNature, StringComparison.Ordinal);
        Assert.Equal(49.19272254165426, m.PartialF, 6);
        Assert.Equal(0.8946, m.AdjustedRSquared, 4);
    }

    [Fact]
    public void A_second_order_surface_finds_its_stationary_point_as_numpy_does()
    {
        // Item 15.7's central composite design: statsmodels' coefficients, numpy.linalg.solve for x_s = (0.33316035, −0.25070154),
        // ŷ_s 80.47025227860195, eigenvalues of B −2.83935337, −1.7288018 (a maximum).
        double[] x1 = [-1, 1, -1, 1, -1.414, 1.414, 0, 0, 0, 0, 0, 0, 0];
        double[] x2 = [-1, -1, 1, 1, 0, 0, -1.414, 1.414, 0, 0, 0, 0, 0];
        double[] y = [75.5, 77.8, 71.3, 77.4, 72.2, 77.3, 78.0, 73.8, 79.5, 80.3, 80.1, 80.3, 79.7];
        MultipleRegression m = Fit(new() { ["x1"] = x1, ["x2"] = x2, ["Yield"] = y }, "Yield", "x1, x2, x1^2, x2^2, x1*x2");
        Assert.Null(m.Problem);
        Assert.Equal(0.33316035, m.StationaryX1, 6);
        Assert.Equal(-0.25070154, m.StationaryX2, 6);
        Assert.Equal(80.47025227860195, m.StationaryResponse, 6);
        Assert.StartsWith("A maximum; eigenvalues of B −2.839, −1.729", m.StationaryNature.Replace("-", "−", StringComparison.Ordinal), StringComparison.Ordinal);

        // Without the product term it is not a full second-order model, so no stationary point is claimed, and the rows say why.
        MultipleRegression partial = Fit(new() { ["x1"] = x1, ["x2"] = x2, ["Yield"] = y }, "Yield", "x1, x2, x1^2, x2^2");
        Assert.True(double.IsNaN(partial.StationaryX1));
        Assert.StartsWith("Not found", partial.StationaryNature, StringComparison.Ordinal);
    }

    [Fact]
    public void A_built_term_names_what_is_wrong_with_it()
    {
        MultipleRegression m = Fit(new() { ["Speed"] = [1, 2, 3, 4, 5], ["Fuel"] = [2, 3, 5, 4, 6] }, "Fuel", "Speed, Speed^9");
        Assert.Contains("is not a power this program builds", m.Problem, StringComparison.Ordinal);
        m.Predictors = "Speed, Speed*Load";
        m.Recalculate();
        Assert.Contains("'Load', which is not a column", m.Problem, StringComparison.Ordinal);
        m.Predictors = "Speed, Speed^2, Speed^2";
        m.Recalculate();
        Assert.Contains("listed twice", m.Problem, StringComparison.Ordinal);
    }
}
