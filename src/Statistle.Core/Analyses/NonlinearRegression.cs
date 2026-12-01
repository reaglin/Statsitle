using System.Globalization;
using System.Text;
using Statistle.Core.Code;
using Statistle.Core.Document;
using Statistle.Core.Domain;
using Statistle.Core.Methods;
using Statistle.Core.Methods.Inference;
using Statistle.Core.Methods.Regression;
using Statistle.Core.Persistence;
using Statistle.Core.Plotting;
using Statistle.Core.Units;

namespace Statistle.Core.Analyses;

/// <summary>
/// Module 15 (Part II): nonlinear regression by least squares — a curve whose parameters do not enter linearly (an
/// exponential, a rise to a limit, a decay to a floor, a power curve, a saturation curve, an S-curve) fitted to (x, y)
/// pairs by the Levenberg–Marquardt search, with the parameters' standard errors, t-tests and intervals, the residual
/// standard error, and the residual plots that say whether the shape is right.
/// </summary>
[StatistleHelp(
    "Nonlinear regression (Module 15): fit a curve such as y = a·(1 − e^(−b·x)) whose parameters cannot be pulled out " +
    "as a straight line's can. Choose the model, give the (x, y) pairs (typed, pasted or from two columns of a data " +
    "table), and the program searches for the parameters that make the sum of squared residuals smallest, starting " +
    "from values it works out from a straight-line fit to a linearized form (or from your own). Read each parameter " +
    "with its standard error, t, p-value and confidence interval; the residual standard error σ̂ is the typical miss " +
    "in y's units. The residuals against x should show no pattern — a curve left in them means the model's shape is " +
    "wrong. The standard errors are large-sample ones, as scipy's curve_fit and R's nls report. The Code tab writes " +
    "scipy.optimize.curve_fit and R's nls.")]
public sealed class NonlinearRegression : Analysis, IHasFigures, IUsesProject, IHasChoices, ILinksTo, IReportsProblem, ICodeSource
{
    private string _xColumn = string.Empty;
    private string _yColumn = string.Empty;
    private NonlinearForm _form = NonlinearForm.RiseToLimit;
    private double _startA = double.NaN;
    private double _startB = double.NaN;
    private double _startC = double.NaN;
    private double _confidence = 0.95;
    private double _predictAt = double.NaN;

    private int _count;
    private string _equation = string.Empty;
    private string _parameterTable = string.Empty;
    private double _a = double.NaN;
    private double _aSe = double.NaN;
    private double _aP = double.NaN;
    private double _aLower = double.NaN;
    private double _aUpper = double.NaN;
    private double _b = double.NaN;
    private double _bSe = double.NaN;
    private double _bP = double.NaN;
    private double _bLower = double.NaN;
    private double _bUpper = double.NaN;
    private double _c = double.NaN;
    private double _cSe = double.NaN;
    private double _cP = double.NaN;
    private double _cLower = double.NaN;
    private double _cUpper = double.NaN;
    private double _residualSe = double.NaN;
    private double _ssError = double.NaN;
    private double _dfError = double.NaN;
    private double _rSquared = double.NaN;
    private double _fittedAt = double.NaN;
    private double _shapiroW = double.NaN;
    private double _shapiroP = double.NaN;
    private string _search = string.Empty;

    public NonlinearRegression()
    {
        Name = "Nonlinear regression";

        // Biochemical oxygen demand (mg/L) of a river sample against days of incubation: it rises toward a limit.
        foreach ((double x, double y) in new[] { (1.0, 6.9), (2, 12.1), (3, 16.3), (4, 19.2), (5, 21.4), (7, 24.6), (10, 27.0), (14, 28.6) })
        {
            Data.Add(x, y);
        }

        Recalculate();
    }

    public override string Title => "Nonlinear regression";

    public override string Summary => "Curves by least squares: exponential, rise to a limit, power, saturation, S-curve (Module 15)";

    public override ToolKind Kind => ToolKind.FreeStanding;

    public override int Order => 42;

    public override bool ResultsBeside => true;

    [StatistleIgnore]
    public StatistleDocument? Project { get; set; }

    [StatistleIgnore]
    public string? Problem { get; private set; }

    [StatistleIgnore]
    public NonlinearFit? Fit { get; private set; }

    // ── Entries ───────────────────────────────────────────────────────────────

    [StatistleProperty(Label = "x column", Role = VariableRole.Input,
        Help = "The data table column for x, the predictor (time, dose, load …), or 'Entered below' to type the pairs.")]
    public string XColumn
    {
        get => _xColumn;
        set => SetProperty(ref _xColumn, value ?? string.Empty);
    }

    [StatistleProperty(Label = "y column", Role = VariableRole.Input,
        Help = "The column for y, the response the curve describes. The two columns must have the same number of rows.")]
    public string YColumn
    {
        get => _yColumn;
        set => SetProperty(ref _yColumn, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Data (x, y)", ReportLabel = "Observations (x, y)", Role = VariableRole.Input,
        Help = "The observations, one pair per line: x then y, separated by a tab, a comma or a semicolon. Paste two " +
               "columns from a spreadsheet. At least one more pair than the model has parameters.")]
    public DataSeries Data { get; } = new();

    [StatistleProperty(Label = "Model", Role = VariableRole.Design,
        Help = "The shape of the curve. Exponential: growth (b > 0) or decay (b < 0) from a; rise to a limit: starts at 0 " +
               "and levels off at a (oxygen demand, a charging capacitor, strength gain); decay to a floor: falls from c + a " +
               "toward c (a part cooling to room temperature); power: y = a·x^b (a scaling law); saturation: rises to a, " +
               "half-way at x = b (an enzyme, an adsorber, a server under load); logistic: an S-curve from 0 to a with its " +
               "steepest point at x = c (adoption, growth). Choose from what you know of the process, then check the residuals.")]
    public NonlinearForm Form
    {
        get => _form;
        set => SetProperty(ref _form, value);
    }

    [StatistleProperty(Label = "Start for a, optional", Decimals = 4, Role = VariableRole.Design,
        Help = "Where the search starts for a. Leave blank and the program works a start out from a straight-line fit to " +
               "a linearized form of the model. Give one when the search does not settle: a rough value from a graph is enough.")]
    public double StartA
    {
        get => _startA;
        set => SetProperty(ref _startA, value);
    }

    [StatistleProperty(Label = "Start for b, optional", Decimals = 4, Role = VariableRole.Design,
        Help = "Where the search starts for b; blank for the program's own start. For a rate (exponential, rise, decay) b " +
               "is about 1 over the x at which the curve has done two thirds of its change; for the power curve it is the " +
               "exponent; for the saturation curve the x at half the limit; for the S-curve its steepness, about 4 over the " +
               "x-distance it takes to rise from 12 % to 88 % of a.")]
    public double StartB
    {
        get => _startB;
        set => SetProperty(ref _startB, value);
    }

    [StatistleProperty(Label = "Start for c, optional", Decimals = 4, Role = VariableRole.Design,
        Help = "Where the search starts for c (the floor, or the S-curve's mid-point); blank for the program's own start.")]
    public double StartC
    {
        get => _startC;
        set => SetProperty(ref _startC, value);
    }

    [StatistleProperty(Label = "Confidence level", Decimals = 3, Unit = ValueKind.Probability, Role = VariableRole.Input, Min = 0.5, Max = 0.9999,
        Help = "For the parameters' confidence intervals, estimate ± t·SE on n − p degrees of freedom.")]
    public double Confidence
    {
        get => _confidence;
        set => SetProperty(ref _confidence, value);
    }

    [StatistleProperty(Label = "Predict at x₀, optional", Decimals = 4, Role = VariableRole.Input,
        Help = "An x at which to read the fitted curve. Inside the range of the data the curve is supported by them; " +
               "outside it the answer rests on the model's shape alone.")]
    public double PredictAt
    {
        get => _predictAt;
        set => SetProperty(ref _predictAt, value);
    }

    // ── Results ───────────────────────────────────────────────────────────────

    [StatistleProperty(Label = "Observations (n)", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Calculated,
        Help = "How many (x, y) pairs were fitted.")]
    public int Count
    {
        get => _count;
        set => SetProperty(ref _count, value);
    }

    [StatistleProperty(Label = "Equation", Role = VariableRole.Output,
        Help = "The fitted curve with its parameters.")]
    public string Equation
    {
        get => _equation;
        set => SetProperty(ref _equation, value);
    }

    [StatistleProperty(Label = "Parameters", Role = VariableRole.Output,
        Help = "One line per parameter: estimate, standard error, t, p-value and the confidence interval.")]
    public string ParameterTable
    {
        get => _parameterTable;
        set => SetProperty(ref _parameterTable, value);
    }

    [StatistleProperty(Label = "Parameter a", Decimals = 4, Role = VariableRole.Output,
        Help = "The least-squares estimate of a: the starting level (exponential, power), the limit (rise, saturation, " +
               "S-curve), or the drop above the floor (decay to a floor), in y's units.")]
    public double A
    {
        get => _a;
        set => SetProperty(ref _a, value);
    }

    [StatistleProperty(Label = "Standard error of a", Decimals = 4, Role = VariableRole.Output,
        Help = "√(σ̂²[(JᵀJ)⁻¹]₁₁), with J the curve's derivatives in the parameters at the fit: how much a would vary from sample to sample.")]
    public double ASe
    {
        get => _aSe;
        set => SetProperty(ref _aSe, value);
    }

    [StatistleProperty(Label = "p-value of a", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Calculated,
        Help = "The two-sided test of a = 0, from t = a/SE(a) on n − p degrees of freedom.")]
    public double AP
    {
        get => _aP;
        set => SetProperty(ref _aP, value);
    }

    [StatistleProperty(Label = "Lower limit for a", Decimals = 4, Role = VariableRole.Calculated,
        Help = "a − t·SE(a): the lower end of the confidence interval for a.")]
    public double ALower
    {
        get => _aLower;
        set => SetProperty(ref _aLower, value);
    }

    [StatistleProperty(Label = "Upper limit for a", Decimals = 4, Role = VariableRole.Calculated,
        Help = "a + t·SE(a): the upper end of the confidence interval for a.")]
    public double AUpper
    {
        get => _aUpper;
        set => SetProperty(ref _aUpper, value);
    }

    [StatistleProperty(Label = "Parameter b", Decimals = 4, Role = VariableRole.Output,
        Help = "The least-squares estimate of b: the rate (exponential, rise, decay; per unit of x), the exponent (power), " +
               "the x at half the limit (saturation), or the steepness (S-curve).")]
    public double B
    {
        get => _b;
        set => SetProperty(ref _b, value);
    }

    [StatistleProperty(Label = "Standard error of b", Decimals = 4, Role = VariableRole.Output,
        Help = "√(σ̂²[(JᵀJ)⁻¹]₂₂): how much b would vary from sample to sample.")]
    public double BSe
    {
        get => _bSe;
        set => SetProperty(ref _bSe, value);
    }

    [StatistleProperty(Label = "p-value of b", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Calculated,
        Help = "The two-sided test of b = 0, from t = b/SE(b) on n − p degrees of freedom.")]
    public double BP
    {
        get => _bP;
        set => SetProperty(ref _bP, value);
    }

    [StatistleProperty(Label = "Lower limit for b", Decimals = 4, Role = VariableRole.Calculated,
        Help = "b − t·SE(b): the lower end of the confidence interval for b.")]
    public double BLower
    {
        get => _bLower;
        set => SetProperty(ref _bLower, value);
    }

    [StatistleProperty(Label = "Upper limit for b", Decimals = 4, Role = VariableRole.Calculated,
        Help = "b + t·SE(b): the upper end of the confidence interval for b.")]
    public double BUpper
    {
        get => _bUpper;
        set => SetProperty(ref _bUpper, value);
    }

    [StatistleProperty(Label = "Parameter c", Decimals = 4, Role = VariableRole.Output,
        Help = "The least-squares estimate of c: the floor the decay levels off at, or the x at the S-curve's mid-point.")]
    public double C
    {
        get => _c;
        set => SetProperty(ref _c, value);
    }

    [StatistleProperty(Label = "Standard error of c", Decimals = 4, Role = VariableRole.Output,
        Help = "√(σ̂²[(JᵀJ)⁻¹]₃₃): how much c would vary from sample to sample.")]
    public double CSe
    {
        get => _cSe;
        set => SetProperty(ref _cSe, value);
    }

    [StatistleProperty(Label = "p-value of c", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Calculated,
        Help = "The two-sided test of c = 0, from t = c/SE(c) on n − p degrees of freedom.")]
    public double CP
    {
        get => _cP;
        set => SetProperty(ref _cP, value);
    }

    [StatistleProperty(Label = "Lower limit for c", Decimals = 4, Role = VariableRole.Calculated,
        Help = "c − t·SE(c): the lower end of the confidence interval for c.")]
    public double CLower
    {
        get => _cLower;
        set => SetProperty(ref _cLower, value);
    }

    [StatistleProperty(Label = "Upper limit for c", Decimals = 4, Role = VariableRole.Calculated,
        Help = "c + t·SE(c): the upper end of the confidence interval for c.")]
    public double CUpper
    {
        get => _cUpper;
        set => SetProperty(ref _cUpper, value);
    }

    [StatistleProperty(Label = "Residual standard error (σ̂)", Decimals = 4, Role = VariableRole.Output,
        Help = "√(SS_E/(n − p)), p the number of parameters: the typical miss of the curve, in y's units. Compare models " +
               "fitted to the same y by it — the smaller, the closer the curve, other things being equal.")]
    public double ResidualSe
    {
        get => _residualSe;
        set => SetProperty(ref _residualSe, value);
    }

    [StatistleProperty(Label = "SS error", Decimals = 4, Role = VariableRole.Calculated,
        Help = "SS_E = Σ(yᵢ − ŷᵢ)², the smallest sum of squared residuals the search found.")]
    public double SsError
    {
        get => _ssError;
        set => SetProperty(ref _ssError, value);
    }

    [StatistleProperty(Label = "Error degrees of freedom", Decimals = 0, Role = VariableRole.Calculated,
        Help = "n − p: the pairs left after the parameters are estimated.")]
    public double DfError
    {
        get => _dfError;
        set => SetProperty(ref _dfError, value);
    }

    [StatistleProperty(Label = "R² (1 − SS_E/SS_T)", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "The share of y's variation around its mean that the curve accounts for. For a nonlinear curve it is a " +
               "description only: it has no F-test behind it and can mislead for a curve without an intercept, so judge " +
               "the fit by σ̂ and the residual plots.")]
    public double RSquared
    {
        get => _rSquared;
        set => SetProperty(ref _rSquared, value);
    }

    [StatistleProperty(Label = "Fitted y at x₀", Decimals = 4, Role = VariableRole.Output,
        Help = "The curve at the x₀ given above.")]
    public double FittedAt
    {
        get => _fittedAt;
        set => SetProperty(ref _fittedAt, value);
    }

    [StatistleProperty(Label = "Shapiro–Wilk W of residuals", Decimals = 4, Role = VariableRole.Calculated,
        Help = "The normality check of the residuals, which the t-tests and intervals assume. Read with the Q–Q plot.")]
    public double ShapiroW
    {
        get => _shapiroW;
        set => SetProperty(ref _shapiroW, value);
    }

    [StatistleProperty(Label = "Shapiro–Wilk p of residuals", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Calculated,
        Help = "p > 0.05: no evidence against normal residuals.")]
    public double ShapiroP
    {
        get => _shapiroP;
        set => SetProperty(ref _shapiroP, value);
    }

    [StatistleProperty(Label = "Search", Role = VariableRole.Calculated,
        Help = "Where the search started and how many steps it took to settle. The same minimum from two different starts " +
               "is a good sign it is the least-squares one.")]
    public string Search
    {
        get => _search;
        set => SetProperty(ref _search, value);
    }

    // ── Calculation ───────────────────────────────────────────────────────────

    public override void Recalculate()
    {
        string? note = DataSources.PullPairs(this, XColumn, YColumn, Data);
        string? problem = FitCurve();
        Problem = note is null ? problem : problem is null || Data.Count == 0 ? note : note + " " + problem;
    }

    /// <summary>The pairs fitted (both values present), in the order given.</summary>
    [StatistleIgnore]
    public (double[] X, double[] Y) Pairs { get; private set; } = ([], []);

    private string? FitCurve()
    {
        Fit = null;
        Count = 0;
        Equation = ParameterTable = Search = string.Empty;
        A = ASe = AP = ALower = AUpper = B = BSe = BP = BLower = BUpper = C = CSe = CP = CLower = CUpper = double.NaN;
        ResidualSe = SsError = DfError = RSquared = FittedAt = ShapiroW = ShapiroP = double.NaN;
        List<double> xs = [], ys = [];

        foreach (DataPoint point in Data.Points)
        {
            if (!double.IsNaN(point.X) && !double.IsNaN(point.Y))
            {
                xs.Add(point.X);
                ys.Add(point.Y);
            }
        }

        Pairs = ([.. xs], [.. ys]);

        if (double.IsNaN(Confidence) || Confidence <= 0 || Confidence >= 1)
        {
            return "Enter a confidence level between 0 and 1.";
        }

        NonlinearModel model = NonlinearLeastSquares.Model(Form);
        double[]? start = null;

        if (!double.IsNaN(StartA) || !double.IsNaN(StartB) || (model.Parameters == 3 && !double.IsNaN(StartC)))
        {
            // Any start left blank comes from the automatic one.
            double[] automatic = xs.Count >= 2 ? NonlinearLeastSquares.AutomaticStart(Form, xs, ys) : [.. Enumerable.Repeat(1.0, model.Parameters)];
            start = [double.IsNaN(StartA) ? automatic[0] : StartA, double.IsNaN(StartB) ? automatic[1] : StartB];
            if (model.Parameters == 3)
            {
                start = [.. start, double.IsNaN(StartC) ? automatic[2] : StartC];
            }
        }

        if (xs.Count < model.Parameters + 1)
        {
            return $"Enter at least {model.Parameters + 1} (x, y) pairs: the model has {model.Parameters} parameters, and one more pair is needed to estimate the error.";
        }

        (NonlinearFit? fit, string? problem) = NonlinearLeastSquares.Fit(Form, xs, ys, start, Confidence);

        if (fit is null)
        {
            return problem;
        }

        Fit = fit;
        Count = fit.N;
        StringBuilder equation = new("y = ");
        string F(int k) => Format(fit.Estimates[k]);
        equation.Append(Form switch
        {
            NonlinearForm.Exponential => $"{F(0)}·e^({F(1)}·x)",
            NonlinearForm.RiseToLimit => $"{F(0)}·(1 − e^(−{F(1)}·x))",
            NonlinearForm.DecayToFloor => $"{F(2)} + {F(0)}·e^(−{F(1)}·x)",
            NonlinearForm.Power => $"{F(0)}·x^{F(1)}",
            NonlinearForm.Saturation => $"{F(0)}·x/({F(1)} + x)",
            NonlinearForm.Logistic => $"{F(0)}/(1 + e^(−{F(1)}·(x − {F(2)})))",
            _ => string.Empty,
        });
        // Signs read as written: "c + -5·…" is "c − 5·…", and "e^(−-0.2·x)" is "e^(0.2·x)".
        Equation = equation.ToString().Replace("+ -", "− ", StringComparison.Ordinal).Replace("−-", "", StringComparison.Ordinal).Replace("(x − -", "(x + ", StringComparison.Ordinal);
        StringBuilder rows = new("parameter: estimate, se, t, p, CI lower, CI upper");

        foreach (NonlinearParameter p in fit.Parameters)
        {
            rows.Append('\n').Append(CultureInfo.CurrentCulture, $"{p.Name}: {p.Estimate:G6}, {p.StandardError:G4}, {p.T:F3}, {p.PValue:F4}, {p.Lower:G6}, {p.Upper:G6}");
        }

        ParameterTable = rows.ToString();
        NonlinearParameter pa = fit.Parameters[0], pb = fit.Parameters[1];
        (A, ASe, AP, ALower, AUpper) = (pa.Estimate, pa.StandardError, pa.PValue, pa.Lower, pa.Upper);
        (B, BSe, BP, BLower, BUpper) = (pb.Estimate, pb.StandardError, pb.PValue, pb.Lower, pb.Upper);

        if (fit.Parameters.Count == 3)
        {
            NonlinearParameter pc = fit.Parameters[2];
            (C, CSe, CP, CLower, CUpper) = (pc.Estimate, pc.StandardError, pc.PValue, pc.Lower, pc.Upper);
        }

        ResidualSe = fit.ResidualStandardError;
        SsError = fit.SumSquaresError;
        DfError = fit.DegreesOfFreedomError;
        RSquared = fit.RSquared;
        FittedAt = double.IsNaN(PredictAt) ? double.NaN : fit.Predict(PredictAt);
        AssumptionCheck normality = Nonparametric.ShapiroWilk(fit.Residuals);
        ShapiroW = normality.Statistic;
        ShapiroP = normality.PValue;
        double[] typed = [StartA, StartB, StartC];
        string startText = string.Join(", ", model.Names.Zip(fit.Start).Select((t, k) => $"{t.First} = {Format(t.Second)}" + (start is not null && !double.IsNaN(typed[k]) ? " (yours)" : "")));
        string from = start is null
            ? "worked out from a straight-line fit to a linearized form"
            : Enumerable.Range(0, model.Parameters).All(k => !double.IsNaN(typed[k])) ? "your values" : "the rest worked out from a linearized fit";
        Search = $"Started at {startText} ({from}); settled after {fit.Iterations} step{(fit.Iterations == 1 ? "" : "s")}.";
        return null;
    }

    private static string Format(double v) => v.ToString("G5", CultureInfo.CurrentCulture);

    /// <summary>The fitted curve at x (NaN before a fit).</summary>
    public double FittedValue(double x) => Fit?.Predict(x) ?? double.NaN;

    public IReadOnlyList<ChoiceOption> ChoicesFor(string propertyName) =>
        propertyName is nameof(XColumn) or nameof(YColumn) ? DataSources.ColumnChoices(this) : [];

    public StatistleObject? LinkedObject(string propertyName) => propertyName switch
    {
        nameof(XColumn) => DataSources.Table(this, XColumn),
        nameof(YColumn) => DataSources.Table(this, YColumn),
        nameof(Data) => DataSources.Table(this, XColumn) ?? DataSources.Table(this, YColumn),
        _ => null,
    };

    public IReadOnlyList<PlotSpec> Figures(UnitSelection? units)
    {
        if (Fit is null)
        {
            return Data.Count == 0 ? [] : [RegressionFigures.Scatter($"{Name} — observations", "x", "y", Data.XValues, Data.YValues, null)];
        }

        return
        [
            RegressionFigures.Scatter($"{Name} — {Equation}", "x", "y", Pairs.X, Pairs.Y, FittedValue),
            RegressionFigures.ResidualsAgainst($"{Name} — residuals against x", "x", Pairs.X, Fit.Residuals),
            AnovaFigures.ResidualQq($"{Name} — normal Q–Q plot of residuals", Fit.Residuals),
        ];
    }

    /// <summary>The curve as Python (numpy) or R source in x and the parameter names.</summary>
    public static string CurveSource(NonlinearForm form, CodeLanguage language)
    {
        bool py = language == CodeLanguage.Python;
        string exp = py ? "np.exp" : "exp";
        return form switch
        {
            NonlinearForm.Exponential => $"a * {exp}(b * x)",
            NonlinearForm.RiseToLimit => $"a * (1 - {exp}(-b * x))",
            NonlinearForm.DecayToFloor => $"c + a * {exp}(-b * x)",
            NonlinearForm.Power => py ? "a * x**b" : "a * x^b",
            NonlinearForm.Saturation => "a * x / (b + x)",
            NonlinearForm.Logistic => $"a / (1 + {exp}(-b * (x - c)))",
            _ => throw new ArgumentOutOfRangeException(nameof(form)),
        };
    }

    public string Code(CodeLanguage language)
    {
        var s = new ScriptBuilder(language);

        if (Fit is null)
        {
            return string.Empty;
        }

        string[] names = [.. Fit.Model.Names];
        s.Imports(scipyStats: true);
        s.Either("from scipy.optimize import curve_fit", "# Base R: nls fits a nonlinear model by least squares");
        s.Line();
        s.Comment("The observations");
        s.Vector("x", Pairs.X).Vector("y", Pairs.Y);
        s.Assign("conf", Math.Round(Confidence, 10));
        s.Line();
        s.Comment($"The model: {Fit.Model.Equation}");
        s.Comment("The search starts where the program's did (" + Search.Split(';')[0].Replace("Started at ", "", StringComparison.Ordinal) + ")");

        if (s.IsPython)
        {
            s.Line($"def f(x, {string.Join(", ", names)}):");
            s.Line($"    return {CurveSource(Form, language)}");
            s.Line();
            s.Line($"start = [{string.Join(", ", Fit.Start.Select(v => CodeText.Number(v, language)))}]");
            s.Line("est, cov = curve_fit(f, x, y, p0=start, ftol=1e-12, xtol=1e-12)   # Levenberg-Marquardt, as the program, to its precision");
            s.Line("se = np.sqrt(np.diag(cov))                # large-sample standard errors, sigma^2 (J'J)^-1");
            s.Line("n, p = len(y), len(est)");
            s.Line("resid = y - f(x, *est)");
            s.Line("sse = np.sum(resid ** 2)");
            s.Line("df = n - p");
            s.Line("t = est / se");
            s.Line("pv = 2 * stats.t.sf(np.abs(t), df)");
            s.Line("t_crit = stats.t.ppf(1 - (1 - conf) / 2, df)");
        }
        else
        {
            s.Line($"fit <- nls(y ~ {CurveSource(Form, language)}, start = list({string.Join(", ", names.Zip(Fit.Start).Select(t => $"{t.First} = {CodeText.Number(t.Second, language)}"))}),");
            s.Line("           control = nls.control(maxiter = 500, tol = 1e-8))");
            s.Line("est <- coef(fit); se <- sqrt(diag(vcov(fit)))");
            s.Line("n <- length(y); p <- length(est)");
            s.Line("resid <- residuals(fit)");
            s.Line("sse <- sum(resid^2)");
            s.Line("df <- n - p");
            s.Line("t <- est / se");
            s.Line("pv <- 2 * pt(abs(t), df, lower.tail = FALSE)");
            s.Line("t_crit <- qt(1 - (1 - conf) / 2, df)");
        }

        s.Line();
        s.PrintRaw("Observations (n)", "n", "n");
        s.PrintText("Equation", Equation);
        s.Either("print(\"Parameters:\")", "cat(\"Parameters:\\n\")");
        s.Either("for name, e, sd, tv, pval in zip(" + $"[{string.Join(", ", names.Select(nm => $"'{nm}'"))}]" + ", est, se, t, pv):\n    print(f\"  {name}: {e:.6g}, se {sd:.4g}, t {tv:.3f}, p {pval:.4f}, CI {e - t_crit * sd:.6g} to {e + t_crit * sd:.6g}\")",
                 "print(cbind(estimate = est, se = se, t = t, p = pv, lower = est - t_crit * se, upper = est + t_crit * se))");

        for (int k = 0; k < names.Length; k++)
        {
            string nm = names[k];
            string label = nm.ToUpperInvariant() switch { "A" => "a", "B" => "b", _ => "c" };
            s.Print($"Parameter {label}", $"est[{k}]", $"est[[\"{nm}\"]]", 4);
            s.Print($"Standard error of {label}", $"se[{k}]", $"se[[\"{nm}\"]]", 4);
            s.Print($"p-value of {label}", $"pv[{k}]", $"pv[[\"{nm}\"]]", 4);

            {
                s.Print($"Lower limit for {label}", $"est[{k}] - t_crit * se[{k}]", $"est[[\"{nm}\"]] - t_crit * se[[\"{nm}\"]]", 4);
                s.Print($"Upper limit for {label}", $"est[{k}] + t_crit * se[{k}]", $"est[[\"{nm}\"]] + t_crit * se[[\"{nm}\"]]", 4);
            }
        }

        s.Print("Residual standard error (σ̂)", "np.sqrt(sse / df)", "sqrt(sse / df)", 4);
        s.Print("SS error", "sse", "sse", 4);
        s.PrintRaw("Error degrees of freedom", "df", "df");
        s.Print("R² (1 − SS_E/SS_T)", "1 - sse / np.sum((y - y.mean()) ** 2)", "1 - sse / sum((y - mean(y))^2)", 4);

        if (!double.IsNaN(FittedAt))
        {
            s.Assign("x0", PredictAt);
            s.Print("Fitted y at x₀", "f(x0, *est)", "predict(fit, data.frame(x = x0))", 4);
        }

        s.Either("w, p_w = stats.shapiro(resid)", "sw <- shapiro.test(resid); w <- sw$statistic; p_w <- sw$p.value");
        s.Print("Shapiro–Wilk W of residuals", "w", "w", 4);
        s.Print("Shapiro–Wilk p of residuals", "p_w", "p_w", 4);
        s.PrintText("Search", Search);
        return s.ToString();
    }
}

/// <summary>While columns are chosen, the pairs come from them and are locked.</summary>
public sealed class NonlinearRegressionSource : CalculationMethod<NonlinearRegression>
{
    public override string Name => "Data table columns";

    public override string Description => "The (x, y) pairs are copied from the chosen columns, paired row by row.";

    public override string Citation => "Statistics+ project data.";

    public override IReadOnlyList<string> Inputs => [];

    public override IReadOnlyList<string> Outputs => [nameof(NonlinearRegression.Data)];

    public override IReadOnlyList<string> Generates => [nameof(NonlinearRegression.Data)];

    public override bool IsApplicableTo(NonlinearRegression subject) =>
        subject is not null && (DataSources.Split(subject.XColumn).TableId > 0 || DataSources.Split(subject.YColumn).TableId > 0);

    public override void Apply(NonlinearRegression subject) => subject.Recalculate();
}

/// <summary>Nonlinear least squares: what every model shares.</summary>
public abstract class NonlinearCurveMethod : CalculationMethod<NonlinearRegression>
{
    public override string Description =>
        "Minimise SS_E(θ) = Σ(yᵢ − f(xᵢ; θ))² by the Levenberg–Marquardt search from a start (a straight-line fit to a " +
        "linearized form, or the values entered): each step solves (JᵀJ + λ·diag(JᵀJ))δ = Jᵀr. At the minimum σ̂² = SS_E/(n − p), " +
        "SE(θⱼ) = √(σ̂²[(JᵀJ)⁻¹]ⱼⱼ), t = θⱼ/SE on n − p degrees of freedom, intervals θⱼ ± t·SE (large-sample, as curve_fit and nls).";

    public override string Citation =>
        "Bates, D. M. and Watts, D. G., Nonlinear Regression Analysis and Its Applications, Wiley, 1988, Chapters 2–3; " +
        "Marquardt, D. W., J. SIAM 11(2), 1963, 431–441; NIST/SEMATECH e-Handbook of Statistical Methods, §4.1.4.2 " +
        "(nonlinear least squares regression); verified against the NIST StRD nonlinear regression certified values.";

    public override IReadOnlyList<string> Outputs =>
    [
        nameof(NonlinearRegression.Count), nameof(NonlinearRegression.Equation), nameof(NonlinearRegression.ParameterTable),
        nameof(NonlinearRegression.A), nameof(NonlinearRegression.ASe), nameof(NonlinearRegression.AP), nameof(NonlinearRegression.ALower), nameof(NonlinearRegression.AUpper),
        nameof(NonlinearRegression.B), nameof(NonlinearRegression.BSe), nameof(NonlinearRegression.BP), nameof(NonlinearRegression.BLower), nameof(NonlinearRegression.BUpper),
        nameof(NonlinearRegression.ResidualSe), nameof(NonlinearRegression.SsError), nameof(NonlinearRegression.DfError), nameof(NonlinearRegression.RSquared),
        nameof(NonlinearRegression.FittedAt), nameof(NonlinearRegression.ShapiroW), nameof(NonlinearRegression.ShapiroP), nameof(NonlinearRegression.Search),
        .. ThirdParameter,
    ];

    protected virtual IReadOnlyList<string> ThirdParameter => [];

    public override void Apply(NonlinearRegression subject) => subject.Recalculate();
}

public sealed class TwoParameterCurve : NonlinearCurveMethod
{
    public override string Name => "Nonlinear least squares, two parameters";

    public override IReadOnlyList<string> Inputs =>
    [
        nameof(NonlinearRegression.Data), nameof(NonlinearRegression.Form), nameof(NonlinearRegression.StartA), nameof(NonlinearRegression.StartB),
        nameof(NonlinearRegression.Confidence), nameof(NonlinearRegression.PredictAt),
    ];

    public override bool IsApplicableTo(NonlinearRegression subject) => subject is not null && NonlinearLeastSquares.Model(subject.Form).Parameters == 2;
}

public sealed class ThreeParameterCurve : NonlinearCurveMethod
{
    public override string Name => "Nonlinear least squares, three parameters";

    public override IReadOnlyList<string> Inputs =>
    [
        nameof(NonlinearRegression.Data), nameof(NonlinearRegression.Form), nameof(NonlinearRegression.StartA), nameof(NonlinearRegression.StartB),
        nameof(NonlinearRegression.StartC), nameof(NonlinearRegression.Confidence), nameof(NonlinearRegression.PredictAt),
    ];

    protected override IReadOnlyList<string> ThirdParameter => [nameof(NonlinearRegression.C), nameof(NonlinearRegression.CSe), nameof(NonlinearRegression.CP), nameof(NonlinearRegression.CLower), nameof(NonlinearRegression.CUpper)];

    public override bool IsApplicableTo(NonlinearRegression subject) => subject is not null && NonlinearLeastSquares.Model(subject.Form).Parameters == 3;
}
