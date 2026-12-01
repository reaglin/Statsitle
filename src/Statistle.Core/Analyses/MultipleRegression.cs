using System.ComponentModel;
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

public enum VariableSelection
{
    [Description("All the predictors listed")]
    AllEntered = 0,

    [Description("Forward selection (add while p < 0.05)")]
    Forward,

    [Description("Backward elimination (drop while p ≥ 0.05)")]
    Backward,
}

/// <summary>
/// EGN3443 Modules 12 and 13: multiple linear regression of a response on several predictors
/// from one data table — the coefficient table with VIFs, R² and adjusted R², the F-test,
/// forward or backward selection, the residual diagnostics, and k-fold cross-validation.
/// </summary>
[StatistleHelp(
    "Multiple linear regression (Modules 12 and 13): ŷ = b₀ + b₁x₁ + b₂x₂ + … fitted by least " +
    "squares to columns of one data table. Choose the table, the response column and the " +
    "predictor columns (by name, separated by commas; blank means every other column). Read " +
    "the coefficient table — each coefficient is the change in y per unit of its predictor " +
    "with the others held constant, with its standard error, t, p-value and variance inflation " +
    "factor — then R² and adjusted R² (which does not rise just because a predictor was added), " +
    "the F-test of the whole model, and the residual standard error. Forward selection adds " +
    "the most significant predictor while one has p < 0.05; backward elimination starts from " +
    "all and drops the least significant while one has p ≥ 0.05. VIF above about 5 (some say " +
    "10) means predictors that overlap and coefficients that cannot be trusted one by one. " +
    "k-fold cross-validation reports the prediction error on held-out rows, the honest " +
    "measure of how the model would do on new data; compare it with the in-sample error. The " +
    "Code tab writes the fit with statsmodels' OLS and R's lm. Module 15: build terms in Predictor columns (speed^2, " +
    "feed*coolant), test a group of terms together with the partial F-test, and fit a second-order response surface to " +
    "find its stationary point.")]
public sealed class MultipleRegression : Analysis, IHasFigures, IUsesProject, IHasChoices, ILinksTo, IReportsProblem, ICodeSource
{
    private string _table = string.Empty;
    private string _response = string.Empty;
    private string _predictors = string.Empty;
    private VariableSelection _selection = VariableSelection.AllEntered;
    private double _confidence = 0.95;
    private double _folds = 5;
    private double _holdOutShare = 0.2;
    private double _holdOutSeed = 1;
    private double _holdOutCount = double.NaN;
    private string _holdOutRowList = string.Empty;
    private double _holdOutRmse = double.NaN;

    private int _count;
    private string _predictorsUsed = string.Empty;
    private string _equation = string.Empty;
    private string _coefficientTable = string.Empty;
    private double _rSquared = double.NaN;
    private double _adjustedRSquared = double.NaN;
    private double _residualSe = double.NaN;
    private double _fStatistic = double.NaN;
    private double _fP = double.NaN;
    private double _dfRegression = double.NaN;
    private double _dfError = double.NaN;
    private double _maxVif = double.NaN;
    private string _maxVifPredictor = string.Empty;
    private double _durbinWatson = double.NaN;
    private double _shapiroW = double.NaN;
    private double _shapiroP = double.NaN;
    private double _maxCooksD = double.NaN;
    private string _influential = string.Empty;
    private double _maxLeverage = double.NaN;
    private double _inSampleRmse = double.NaN;
    private double _cvRmse = double.NaN;
    private string _selectionNote = string.Empty;
    private string _coefficientOf = string.Empty;
    private double _chosenEstimate = double.NaN;
    private double _chosenSe = double.NaN;
    private double _chosenT = double.NaN;
    private double _chosenP = double.NaN;
    private string _termsToTest = string.Empty;
    private double _ssError = double.NaN;
    private double _partialF = double.NaN;
    private double _partialP = double.NaN;
    private double _partialQ = double.NaN;
    private string _stationaryPoint = string.Empty;
    private double _stationaryX1 = double.NaN;
    private double _stationaryX2 = double.NaN;
    private double _stationaryResponse = double.NaN;
    private string _stationaryNature = string.Empty;

    public MultipleRegression()
    {
        Name = "Multiple regression";
        Recalculate();
    }

    public override string Title => "Multiple regression";

    public override string Summary => "Several predictors: coefficients, VIF, adjusted R², selection, diagnostics, cross-validation (Modules 12–13); interactions, polynomials, the partial F-test and response surfaces (Module 15)";

    public override ToolKind Kind => ToolKind.FreeStanding;

    public override int Order => 41;

    public override bool ResultsBeside => true;

    [StatistleIgnore]
    public StatistleDocument? Project { get; set; }

    [StatistleIgnore]
    public string? Problem { get; private set; }

    [StatistleIgnore]
    public LinearModel? Model { get; private set; }

    /// <summary>The columns fitted, in order, with the response last — for the figures and the code.</summary>
    [StatistleIgnore]
    public IReadOnlyList<DataColumn> Columns { get; private set; } = [];

    [StatistleIgnore]
    public DataColumn? ResponseColumn { get; private set; }

    // ── Entries ───────────────────────────────────────────────────────────────

    [StatistleProperty(Label = "Data table", Role = VariableRole.Input,
        Help = "The table holding the response and the predictors as columns of equal length, " +
               "one row per observation.")]
    public string Table
    {
        get => _table;
        set => SetProperty(ref _table, TableId(value));
    }

    [StatistleProperty(Label = "Response column (y)", Role = VariableRole.Input,
        Help = "The column being predicted — the outcome the predictors are meant to explain.")]
    public string Response
    {
        get => _response;
        set => SetProperty(ref _response, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Predictor columns", Role = VariableRole.Input,
        Help = "The predictors' column names, separated by commas — 'size, age, bedrooms'. Leave " +
               "blank to use every column of the table except the response. Each name must be spelled " +
               "as a column header of the table (capitals do not matter); a name the table does not have is reported " +
               "with the table's column names. A term can also be built from columns (Module 15): " +
               "'speed^2' squares a column (a polynomial term), 'speed*coolant' multiplies two (an " +
               "interaction; feed:coolant and speed² are read too). Give the columns themselves too: 'speed, speed^2' or 'speed, coolant, " +
               "speed*coolant'. With every variable, its square and every product of two, the model " +
               "is a second-order response surface and its stationary point is found.")]
    public string Predictors
    {
        get => _predictors;
        set => SetProperty(ref _predictors, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Variable selection", Role = VariableRole.Design,
        Help = "Fit all the predictors listed, or let the data choose: forward selection adds " +
               "one predictor at a time (the one with the smallest p-value) while it is " +
               "significant at 0.05; backward elimination starts with all and removes the " +
               "least significant while its p ≥ 0.05. Selection is exploratory — report that " +
               "you used it.")]
    public VariableSelection Selection
    {
        get => _selection;
        set => SetProperty(ref _selection, value);
    }

    [StatistleProperty(Label = "Confidence level", Decimals = 3, Unit = ValueKind.Probability, Role = VariableRole.Input, Min = 0.5, Max = 0.9999,
        Help = "For the coefficients' confidence intervals in the table.")]
    public double Confidence
    {
        get => _confidence;
        set => SetProperty(ref _confidence, value);
    }

    [StatistleProperty(Label = "Coefficient to read", Role = VariableRole.Input,
        Help = "Optional: the name of one predictor in the model (or '(Intercept)'). Its line of " +
               "the coefficient table is then also shown as numbers below — the coefficient b, " +
               "its standard error, t and p-value — to copy or compare. Leave blank to skip; a " +
               "predictor that selection dropped shows '—'.")]
    public string CoefficientOf
    {
        get => _coefficientOf;
        set => SetProperty(ref _coefficientOf, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Terms to test together", Role = VariableRole.Input,
        Help = "Optional (Module 15): one or more terms of the model, separated by commas ('coolant, speed*coolant'). " +
               "The partial F-test then asks whether they add anything together, by comparing the model with and " +
               "without them: F = ((SS_E without − SS_E with)/q)/MS_E with them, q the number of terms tested. With " +
               "one term it is the square of that term's t. Leave blank to skip.")]
    public string TermsToTest
    {
        get => _termsToTest;
        set => SetProperty(ref _termsToTest, value ?? string.Empty);
    }

    [StatistleProperty(Label = "Cross-validation folds (k)", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Design, Min = 0, Max = 50,
        Help = "How many folds for k-fold cross-validation: the rows are cut into k contiguous " +
               "blocks (as scikit-learn's KFold without shuffling), each held out in turn while " +
               "the model is fitted to the rest. 5 or 10 are usual; n gives leave-one-out; 0 " +
               "skips it.")]
    public double Folds
    {
        get => _folds;
        set => SetProperty(ref _folds, value);
    }

    [StatistleProperty(Label = "Hold-out share", Decimals = 2, Unit = ValueKind.Probability, Role = VariableRole.Design, Min = 0, Max = 0.5,
        Help = "The share of rows set aside as a test set for a hold-out check: the model is " +
               "fitted to the other rows and tested once on these. 0.2 to 0.3 is usual (as " +
               "scikit-learn's train_test_split(test_size=0.2)); 0 skips it. One split depends " +
               "on which rows were drawn, which is why k-fold cross-validation averages over k.")]
    public double HoldOutShare
    {
        get => _holdOutShare;
        set => SetProperty(ref _holdOutShare, value);
    }

    [StatistleProperty(Label = "Hold-out seed", Decimals = 0, Role = VariableRole.Design, Min = 0,
        Help = "Fixes which rows are drawn for the test set: the same seed gives the same rows " +
               "every time (the program's own random numbers, as in Simulation). Change it to " +
               "see how much the test RMSE moves with the split. The Python and R list the rows " +
               "drawn, since numpy and R would draw others from the same seed.")]
    public double HoldOutSeed
    {
        get => _holdOutSeed;
        set => SetProperty(ref _holdOutSeed, value);
    }

    // ── Results ───────────────────────────────────────────────────────────────

    [StatistleProperty(Label = "Observations (n)", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Calculated,
        Help = "How many complete rows were fitted.")]
    public int Count
    {
        get => _count;
        set => SetProperty(ref _count, value);
    }

    [StatistleProperty(Label = "Predictors in the model", Role = VariableRole.Output,
        Help = "The predictors the fitted model uses — all those listed, or those selection kept.")]
    public string PredictorsUsed
    {
        get => _predictorsUsed;
        set => SetProperty(ref _predictorsUsed, value);
    }

    [StatistleProperty(Label = "Equation", Role = VariableRole.Output,
        Help = "The fitted equation with its coefficients.")]
    public string Equation
    {
        get => _equation;
        set => SetProperty(ref _equation, value);
    }

    [StatistleProperty(Label = "Coefficients", Role = VariableRole.Output,
        Help = "One line per coefficient: estimate, standard error, t, p-value, the confidence " +
               "interval, and the variance inflation factor. A small p says the predictor adds " +
               "information beyond the others; a large VIF says it overlaps them.")]
    public string CoefficientTable
    {
        get => _coefficientTable;
        set => SetProperty(ref _coefficientTable, value);
    }

    [StatistleProperty(Label = "Chosen coefficient (b)", Decimals = 4, Role = VariableRole.Output,
        Help = "The estimate for the predictor named in 'Coefficient to read': the change in y for " +
               "one unit more of that predictor with the other predictors held fixed (a partial " +
               "regression coefficient), in y's units per unit of the predictor.")]
    public double ChosenEstimate
    {
        get => _chosenEstimate;
        set => SetProperty(ref _chosenEstimate, value);
    }

    [StatistleProperty(Label = "Standard error of b", Decimals = 4, Role = VariableRole.Output,
        Help = "How much the chosen coefficient would vary from sample to sample: √(σ̂² [(XᵀX)⁻¹]ⱼⱼ).")]
    public double ChosenSe
    {
        get => _chosenSe;
        set => SetProperty(ref _chosenSe, value);
    }

    [StatistleProperty(Label = "t statistic of b", Decimals = 4, Role = VariableRole.Output,
        Help = "b / SE(b): the test of H₀: βⱼ = 0 with the other predictors in the model, on n − k − 1 degrees of freedom.")]
    public double ChosenT
    {
        get => _chosenT;
        set => SetProperty(ref _chosenT, value);
    }

    [StatistleProperty(Label = "p-value of b", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "The two-sided p-value of the chosen coefficient's t: small means the predictor adds " +
               "information beyond the others in the model.")]
    public double ChosenP
    {
        get => _chosenP;
        set => SetProperty(ref _chosenP, value);
    }

    [StatistleProperty(Label = "R²", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "The fraction of y's variation the model explains. It never falls when a " +
               "predictor is added, however useless — hence adjusted R².")]
    public double RSquared
    {
        get => _rSquared;
        set => SetProperty(ref _rSquared, value);
    }

    [StatistleProperty(Label = "Adjusted R²", Decimals = 4, Role = VariableRole.Output,
        Help = "1 − (1 − R²)(n − 1)/(n − p): R² charged for each coefficient. It falls when an " +
               "added predictor's |t| is below 1; the number to compare models by.")]
    public double AdjustedRSquared
    {
        get => _adjustedRSquared;
        set => SetProperty(ref _adjustedRSquared, value);
    }

    [StatistleProperty(Label = "Residual standard error (σ̂)", Decimals = 4, Role = VariableRole.Output,
        Help = "√(SS_E/(n − p)): the typical miss of the model, in y's units.")]
    public double ResidualSe
    {
        get => _residualSe;
        set => SetProperty(ref _residualSe, value);
    }

    [StatistleProperty(Label = "SS error", Decimals = 4, Role = VariableRole.Calculated,
        Help = "SS_E = Σ(yᵢ − ŷᵢ)², the sum of squared residuals the fit leaves. Two models of the same y are compared by it " +
               "in the partial F-test.")]
    public double SsError
    {
        get => _ssError;
        set => SetProperty(ref _ssError, value);
    }

    [StatistleProperty(Label = "ANOVA F", Decimals = 4, Role = VariableRole.Output,
        Help = "MS_R/MS_E: the test that at least one coefficient is not zero — that the model " +
               "explains anything at all.")]
    public double FStatistic
    {
        get => _fStatistic;
        set => SetProperty(ref _fStatistic, value);
    }

    [StatistleProperty(Label = "ANOVA p-value", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "The p-value of the overall F-test.")]
    public double FP
    {
        get => _fP;
        set => SetProperty(ref _fP, value);
    }

    [StatistleProperty(Label = "Regression degrees of freedom", Decimals = 0, Role = VariableRole.Calculated,
        Help = "k, the number of predictors in the fitted model (the numerator of F).")]
    public double DfRegression
    {
        get => _dfRegression;
        set => SetProperty(ref _dfRegression, value);
    }

    [StatistleProperty(Label = "Error degrees of freedom", Decimals = 0, Role = VariableRole.Calculated,
        Help = "n − k − 1: the observations left after the coefficients are estimated (the denominator of F).")]
    public double DfError
    {
        get => _dfError;
        set => SetProperty(ref _dfError, value);
    }

    [StatistleProperty(Label = "Terms tested (q)", Decimals = 0, Role = VariableRole.Calculated,
        Help = "How many terms the partial F-test drops: the numerator degrees of freedom of the partial F.")]
    public double PartialQ
    {
        get => _partialQ;
        set => SetProperty(ref _partialQ, value);
    }

    [StatistleProperty(Label = "Partial F", Decimals = 4, Role = VariableRole.Output,
        Help = "((SS_E of the model without the terms − SS_E of the full model)/q) / MS_E of the full model, on q and " +
               "n − k − 1 degrees of freedom: how much the terms tested reduce the error, per term, against the noise.")]
    public double PartialF
    {
        get => _partialF;
        set => SetProperty(ref _partialF, value);
    }

    [StatistleProperty(Label = "p-value of the partial F", Decimals = 4, Unit = ValueKind.Probability, Role = VariableRole.Output,
        Help = "Small: the terms tested together add real information; keep them. Large: the simpler model without them " +
               "does as well.")]
    public double PartialP
    {
        get => _partialP;
        set => SetProperty(ref _partialP, value);
    }

    [StatistleProperty(Label = "Stationary point", Role = VariableRole.Output,
        Help = "For a second-order model (every variable, its square and every product of two), the settings where the " +
               "fitted surface is flat: x_s = −½B⁻¹b, b the linear coefficients and B the matrix of the second-order ones.")]
    public string StationaryPoint
    {
        get => _stationaryPoint;
        set => SetProperty(ref _stationaryPoint, value);
    }

    [StatistleProperty(Label = "Stationary point, first variable", Decimals = 4, Role = VariableRole.Output,
        Help = "The first variable's value at the stationary point, in its own units.")]
    public double StationaryX1
    {
        get => _stationaryX1;
        set => SetProperty(ref _stationaryX1, value);
    }

    [StatistleProperty(Label = "Stationary point, second variable", Decimals = 4, Role = VariableRole.Output,
        Help = "The second variable's value at the stationary point (blank for one variable).")]
    public double StationaryX2
    {
        get => _stationaryX2;
        set => SetProperty(ref _stationaryX2, value);
    }

    [StatistleProperty(Label = "Predicted response at the stationary point", Decimals = 4, Role = VariableRole.Output,
        Help = "ŷ_s = b₀ + ½x_sᵀb: the fitted surface's value there — the best yield, if it is a maximum.")]
    public double StationaryResponse
    {
        get => _stationaryResponse;
        set => SetProperty(ref _stationaryResponse, value);
    }

    [StatistleProperty(Label = "Nature of the stationary point", Role = VariableRole.Output,
        Help = "From the eigenvalues of B: all negative, a maximum; all positive, a minimum; mixed signs, a saddle (a " +
               "maximum one way, a minimum another). It also says when the point lies outside the region the data cover, " +
               "where the surface is a guess.")]
    public string StationaryNature
    {
        get => _stationaryNature;
        set => SetProperty(ref _stationaryNature, value);
    }

    [StatistleProperty(Label = "Largest VIF", Decimals = 4, Role = VariableRole.Output,
        Help = "The largest variance inflation factor, 1/(1 − Rⱼ²) where Rⱼ² is from regressing " +
               "predictor j on the others. 1 means no overlap; above 5 to 10, multicollinearity " +
               "inflates the standard errors and the coefficients wobble.")]
    public double MaxVif
    {
        get => _maxVif;
        set => SetProperty(ref _maxVif, value);
    }

    [StatistleProperty(Label = "Predictor with the largest VIF", Role = VariableRole.Calculated,
        Help = "Which predictor overlaps the others most.")]
    public string MaxVifPredictor
    {
        get => _maxVifPredictor;
        set => SetProperty(ref _maxVifPredictor, value);
    }

    [StatistleProperty(Label = "Durbin–Watson", Decimals = 4, Role = VariableRole.Calculated,
        Help = "Independence of the residuals in row order: near 2 is good.")]
    public double DurbinWatson
    {
        get => _durbinWatson;
        set => SetProperty(ref _durbinWatson, value);
    }

    [StatistleProperty(Label = "Shapiro–Wilk W of residuals", Decimals = 4, Role = VariableRole.Calculated,
        Help = "Normality of the residuals; read with the Q–Q plot.")]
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

    [StatistleProperty(Label = "Largest Cook's distance", Decimals = 4, Role = VariableRole.Calculated,
        Help = "The influence of the single most influential row on the fit; above about 1 deserves a look.")]
    public double MaxCooksD
    {
        get => _maxCooksD;
        set => SetProperty(ref _maxCooksD, value);
    }

    [StatistleProperty(Label = "Most influential observation", Role = VariableRole.Calculated,
        Help = "The row with the largest Cook's distance.")]
    public string Influential
    {
        get => _influential;
        set => SetProperty(ref _influential, value);
    }

    [StatistleProperty(Label = "Largest leverage", Decimals = 4, Role = VariableRole.Calculated,
        Help = "The largest hat-matrix diagonal; leverages average p/n, above 2p/n is high.")]
    public double MaxLeverage
    {
        get => _maxLeverage;
        set => SetProperty(ref _maxLeverage, value);
    }

    [StatistleProperty(Label = "In-sample RMSE", Decimals = 4, Role = VariableRole.Calculated,
        Help = "√(SS_E/n): the root-mean-square error on the rows the model was fitted to — " +
               "optimistic, since the fit has seen them.")]
    public double InSampleRmse
    {
        get => _inSampleRmse;
        set => SetProperty(ref _inSampleRmse, value);
    }

    [StatistleProperty(Label = "Cross-validated RMSE", Decimals = 4, Role = VariableRole.Output,
        Help = "The root-mean-square error on held-out rows over the k folds: the model's " +
               "expected error on new data. Much above the in-sample RMSE means overfitting.")]
    public double CvRmse
    {
        get => _cvRmse;
        set => SetProperty(ref _cvRmse, value);
    }

    [StatistleProperty(Label = "Hold-out test rows", Decimals = 0, Unit = ValueKind.Count, Role = VariableRole.Calculated,
        Help = "How many rows were set aside as the test set: the hold-out share of n, rounded.")]
    public double HoldOutCount
    {
        get => _holdOutCount;
        set => SetProperty(ref _holdOutCount, value);
    }

    [StatistleProperty(Label = "Rows in the test set", Role = VariableRole.Calculated,
        Help = "The row numbers (1 = the first row) the seed drew for the test set.")]
    public string HoldOutRowList
    {
        get => _holdOutRowList;
        set => SetProperty(ref _holdOutRowList, value);
    }

    [StatistleProperty(Label = "Hold-out test RMSE", Decimals = 4, Role = VariableRole.Output,
        Help = "The root-mean-square error on the test rows of the model fitted to the other " +
               "rows: √(Σ(y − ŷ)²/n_test). Compare it with the in-sample RMSE (optimistic) and the " +
               "cross-validated RMSE (an average over k splits, so steadier than one split).")]
    public double HoldOutRmse
    {
        get => _holdOutRmse;
        set => SetProperty(ref _holdOutRmse, value);
    }

    [StatistleProperty(Label = "Selection", Role = VariableRole.Calculated,
        Help = "What the selection procedure did, step by step.")]
    public string SelectionNote
    {
        get => _selectionNote;
        set => SetProperty(ref _selectionNote, value);
    }

    // ── Calculation ───────────────────────────────────────────────────────────

    public override void Recalculate()
    {
        Problem = null;
        Model = null;
        Columns = [];
        ResponseColumn = null;
        Count = 0;
        HoldOutTestRows = [];
        PredictorsUsed = Equation = CoefficientTable = MaxVifPredictor = Influential = SelectionNote = HoldOutRowList = string.Empty;
        HoldOutCount = HoldOutRmse = double.NaN;
        ChosenEstimate = ChosenSe = ChosenT = ChosenP = double.NaN;
        Terms = new Dictionary<DataColumn, IReadOnlyDictionary<DataColumn, int>>();
        TestedTerms = [];
        SurfaceVariables = [];
        HasSquaredTerm = false;
        SsError = PartialF = PartialP = PartialQ = StationaryX1 = StationaryX2 = StationaryResponse = double.NaN;
        StationaryPoint = StationaryNature = string.Empty;
        RSquared = AdjustedRSquared = ResidualSe = FStatistic = FP = DfRegression = DfError = MaxVif = double.NaN;
        DurbinWatson = ShapiroW = ShapiroP = MaxCooksD = MaxLeverage = InSampleRmse = CvRmse = double.NaN;

        DataTable? table = TableChosen();

        if (table is null)
        {
            Problem = DataSources.ChooseOrAdd(this, "Choose the data table.");
            return;
        }

        DataColumn? y = table.Columns.Column(Response);

        if (y is null)
        {
            Problem = "Choose the response column.";
            return;
        }

        List<DataColumn> predictors = [];

        if (string.IsNullOrWhiteSpace(Predictors))
        {
            predictors.AddRange(table.Columns.Columns.Where(c => !ReferenceEquals(c, y)));
        }
        else
        {
            foreach (string name in Predictors.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                string? termProblem = null;
                DataColumn? column = table.Columns.Column(name) ?? BuiltTerm(table, name, out termProblem);

                if (column is null)
                {
                    Problem = termProblem ?? $"The table has no column named '{name}'. Its columns are: {string.Join(", ", table.Columns.Names)}.";
                    return;
                }

                if (predictors.Any(c => KeyOf(c) == KeyOf(column)))
                {
                    Problem = $"'{name}' is listed twice (perhaps in another order or spelling).";
                    return;
                }

                if (ReferenceEquals(column, y))
                {
                    Problem = $"'{name}' is the response; it cannot also be a predictor.";
                    return;
                }

                predictors.Add(column);
            }
        }

        if (predictors.Count == 0)
        {
            Problem = "Name at least one predictor column.";
            return;
        }

        int n = y.Count;

        if (predictors.Any(c => c.Count != n))
        {
            Problem = "The response and every predictor must have the same number of rows.";
            return;
        }

        if (n < predictors.Count + 2)
        {
            Problem = $"At least {predictors.Count + 2} rows are needed for {predictors.Count} predictor(s).";
            return;
        }

        if (double.IsNaN(Confidence) || Confidence <= 0 || Confidence >= 1)
        {
            Problem = "Enter a confidence level between 0 and 1.";
            return;
        }

        ResponseColumn = y;
        List<DataColumn> chosen;

        try
        {
            chosen = MethodScope.ActiveMethods(this).OfType<ISelectionMethod>().First().Choose(predictors, y, Confidence, out string note);
            SelectionNote = note;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Problem = ex.Message;
            return;
        }

        if (chosen.Count == 0)
        {
            Problem = "Selection kept no predictor: none is significant at 0.05. Fit them all to see why.";
            return;
        }

        Model = LinearModel.Fit([.. chosen.Select(c => c.Name)], [.. chosen.Select(c => (IReadOnlyList<double>)c.Values)], y.Values, Confidence);

        if (Model is null)
        {
            Problem = "The predictors are collinear (one is a combination of the others) or have no spread; drop one.";
            return;
        }

        Columns = [.. chosen, y];
        LinearModel m = Model;
        Count = m.N;
        PredictorsUsed = string.Join(", ", chosen.Select(c => c.Name));
        StringBuilder equation = new($"{y.Name} = {m.Intercept:G6}");
        StringBuilder rows = new("term: estimate, se, t, p, CI lower, CI upper, VIF");

        foreach (Coefficient c in m.Coefficients)
        {
            if (c.Name != "(Intercept)")
            {
                equation.Append($" {(c.Estimate < 0 ? "−" : "+")} {Math.Abs(c.Estimate):G6}·{c.Name}");
            }

            rows.Append('\n').Append($"{c.Name}: {c.Estimate:G6}, {c.StandardError:G4}, {c.T:F3}, {c.PValue:F4}, {c.Lower:G6}, {c.Upper:G6}, {(double.IsNaN(c.Vif) ? "—" : c.Vif.ToString("F3", CultureInfo.CurrentCulture))}");
        }

        Equation = equation.ToString();
        CoefficientTable = rows.ToString();

        if (ChosenIndex() is int chosenIndex)
        {
            Coefficient read = m.Coefficients[chosenIndex];
            ChosenEstimate = read.Estimate;
            ChosenSe = read.StandardError;
            ChosenT = read.T;
            ChosenP = read.PValue;
        }
        else if (CoefficientOf.Trim() is { Length: > 0 } wanted && !wanted.Equals("Intercept", StringComparison.OrdinalIgnoreCase) && wanted != "(Intercept)"
                 && !predictors.Any(c => Names(c, wanted)) && table.Columns.Column(wanted) is null)
        {
            // A name that is no column and no term listed: say so, rather than leave the coefficient's numbers blank in silence.
            Problem = $"'{wanted}' in Coefficient to read is not a term of the model ({string.Join(", ", predictors.Select(c => c.Name))}) or a column of the table. Type it as in Predictor columns.";
        }

        RSquared = m.RSquared;
        SsError = m.SumSquaresError;
        AdjustedRSquared = m.AdjustedRSquared;
        ResidualSe = m.ResidualStandardError;
        FStatistic = m.F;
        FP = m.FPValue;
        DfRegression = m.DegreesOfFreedomRegression;
        DfError = m.DegreesOfFreedomError;
        Coefficient worstVif = m.Coefficients.Skip(1).OrderByDescending(c => c.Vif).First();
        MaxVif = worstVif.Vif;
        MaxVifPredictor = worstVif.Name;
        DurbinWatson = m.DurbinWatson;
        AssumptionCheck normality = Nonparametric.ShapiroWilk(m.Residuals);
        ShapiroW = normality.Statistic;
        ShapiroP = normality.PValue;
        int worst = Array.IndexOf(m.CooksDistance, m.CooksDistance.Max());
        MaxCooksD = m.CooksDistance[worst];
        Influential = $"row {worst + 1} ({y.Name} = {y.Values[worst]:G6})";
        MaxLeverage = m.Leverage.Max();

        if (TermsToTest.Trim().Length > 0 && PartialTest(chosen, y, m) is { } partialProblem)
        {
            Problem = partialProblem;
        }

        StationaryOf(chosen, m);

        int folds = double.IsNaN(Folds) ? 0 : (int)Math.Round(Folds);
        (InSampleRmse, CvRmse) = LinearModel.CrossValidate([.. chosen.Select(c => (IReadOnlyList<double>)c.Values)], y.Values, folds);

        if (HoldOutShare > 0 && !double.IsNaN(HoldOutSeed) && HoldOutSeed >= 0)
        {
            int[] test = LinearModel.HoldOutRows(y.Values.Count, HoldOutShare, chosen.Count + 1, (ulong)Math.Round(HoldOutSeed));

            if (test.Length > 0)
            {
                HoldOutCount = test.Length;
                HoldOutRowList = string.Join(", ", test.Select(i => (i + 1).ToString(CultureInfo.InvariantCulture)));
                HoldOutRmse = LinearModel.HoldOutRmse([.. chosen.Select(c => (IReadOnlyList<double>)c.Values)], y.Values, test);
                HoldOutTestRows = test;
            }
        }
    }

    /// <summary>
    /// The terms built from columns (Module 15): each derived predictor with the columns it multiplies and their powers.
    /// A plain column is not in it.
    /// </summary>
    [StatistleIgnore]
    public IReadOnlyDictionary<DataColumn, IReadOnlyDictionary<DataColumn, int>> Terms { get; private set; } = new Dictionary<DataColumn, IReadOnlyDictionary<DataColumn, int>>();

    /// <summary>The terms the partial F-test drops, as fitted (empty without one).</summary>
    [StatistleIgnore]
    public IReadOnlyList<DataColumn> TestedTerms { get; private set; } = [];

    /// <summary>Whether the model has a squared term, so the stationary point's rows are shown (found, or why not).</summary>
    [StatistleIgnore]
    public bool HasSquaredTerm { get; private set; }

    /// <summary>The second-order model's variables, in order, when the model is one (for the code).</summary>
    [StatistleIgnore]
    public IReadOnlyList<DataColumn> SurfaceVariables { get; private set; } = [];

    /// <summary>
    /// A typed term as (column name, power) parts: products written *, × or : (Feed*Coolant, Feed:Coolant), powers written
    /// ^2, **2, ² or ³ (Speed^2, Speed**2, Speed²), spaces anywhere. Null with a reason when it is malformed.
    /// </summary>
    public static List<(string Name, int Power)>? ParseTerm(string text, out string? problem)
    {
        problem = null;
        string[] parts = text.Split(['*', '×', ':'], StringSplitOptions.TrimEntries);

        // "x**2" splits as "x", "", "2": put the power back on its column.
        List<string> joined = [];
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length == 0 && i > 0 && i + 1 < parts.Length && text.Contains("**", StringComparison.Ordinal) && int.TryParse(parts[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
            {
                joined[^1] += "^" + parts[i + 1];
                i++;
                continue;
            }

            joined.Add(parts[i]);
        }

        List<(string Name, int Power)> result = [];
        foreach (string raw in joined)
        {
            if (raw.Length == 0)
            {
                problem = $"'{text}' has nothing on one side of a * (or :). Name a column on each side, as in Feed*Coolant.";
                return null;
            }

            string part = raw.Replace("²", "^2", StringComparison.Ordinal).Replace("³", "^3", StringComparison.Ordinal);
            string name = part;
            int power = 1;
            int caret = part.LastIndexOf('^');

            if (caret >= 0)
            {
                name = part[..caret].Trim();
                string exponent = part[(caret + 1)..].Trim();
                if (name.Length == 0 || !int.TryParse(exponent, NumberStyles.Integer, CultureInfo.InvariantCulture, out power) || power < 1 || power > 6)
                {
                    problem = name.Length == 0
                        ? $"'{text}': a power needs its column before it, as in Speed^2."
                        : $"'{text}': '{exponent}' is not a power this program builds. Write ^2 to ^6 (Speed^2 for Speed squared).";
                    return null;
                }
            }

            result.Add((name, power));
        }

        return result;
    }

    /// <summary>A term's parts merged and ordered (Coolant*Feed and Feed:Coolant are the same term), for comparing two spellings.</summary>
    private static string TermKey(IEnumerable<(string Name, int Power)> parts) =>
        string.Join("*", parts.GroupBy(p => p.Name.ToUpperInvariant()).Select(g => $"{g.Key}^{g.Sum(p => p.Power)}").Order(StringComparer.Ordinal));

    /// <summary>The key of a fitted predictor: a built term by its powers, a plain column as itself to the first power.</summary>
    private string KeyOf(DataColumn column) =>
        Terms.TryGetValue(column, out var powers) ? TermKey(powers.Select(kv => (kv.Key.Name, kv.Value))) : TermKey([(column.Name, 1)]);

    /// <summary>Whether a typed term names this predictor, in any spelling and order the term parser reads.</summary>
    private bool Names(DataColumn column, string text) =>
        column.Name.Equals(text.Trim(), StringComparison.OrdinalIgnoreCase)
        || ParseTerm(text, out _) is { } parts && TermKey(parts) == KeyOf(column);

    /// <summary>
    /// A term built from columns: "x^2" (a power from 2 to 6) or "x*z" (a product, of powers too: "x^2*z"). Null with a
    /// reason when the text names no column or builds nothing.
    /// </summary>
    private DataColumn? BuiltTerm(DataTable table, string text, out string? problem)
    {
        problem = null;
        bool looksBuilt = text.IndexOfAny(['*', '×', ':', '^', '²', '³']) >= 0;

        if (!looksBuilt)
        {
            return null;
        }

        if (ParseTerm(text, out problem) is not { } parts)
        {
            return null;
        }

        Dictionary<DataColumn, int> powers = [];

        foreach ((string name, int power) in parts)
        {
            DataColumn? column = table.Columns.Column(name);
            if (column is null)
            {
                problem = $"'{text}' uses '{name}', which is not a column of the table. Its columns are: {string.Join(", ", table.Columns.Names)}.";
                return null;
            }

            powers[column] = powers.GetValueOrDefault(column) + power;
        }

        if (powers.Count == 1 && powers.Values.Single() == 1)
        {
            return powers.Keys.Single();   // "Speed^1": the column itself
        }

        int n = powers.Keys.Min(c => c.Count);
        if (powers.Keys.Any(c => c.Count != n))
        {
            problem = $"'{text}': its columns have different numbers of rows.";
            return null;
        }

        // Its name as the model shows it: "Speed^2", "Feed*Coolant", in the order typed.
        string termName = string.Join("*", powers.Select(kv => kv.Value == 1 ? kv.Key.Name : $"{kv.Key.Name}^{kv.Value}"));
        var term = new DataColumn(termName, Enumerable.Range(0, n).Select(i => powers.Aggregate(1.0, (product, kv) => product * Math.Pow(kv.Key.Values[i], kv.Value))));
        Terms = new Dictionary<DataColumn, IReadOnlyDictionary<DataColumn, int>>(Terms) { [term] = powers };
        return term;
    }

    /// <summary>The partial F-test of the terms named in <see cref="TermsToTest"/>; a reason when one is not in the model.</summary>
    private string? PartialTest(List<DataColumn> chosen, DataColumn y, LinearModel full)
    {
        List<DataColumn> tested = [];

        foreach (string name in TermsToTest.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            DataColumn? term = chosen.FirstOrDefault(c => Names(c, name));

            if (term is null)
            {
                return $"'{name}' in Terms to test together is not a term of the fitted model ({PredictorsUsed}).";
            }

            if (!tested.Contains(term))
            {
                tested.Add(term);
            }
        }

        List<DataColumn> kept = [.. chosen.Where(c => !tested.Contains(c))];
        double sseReduced;

        if (kept.Count == 0)
        {
            sseReduced = full.SumSquaresTotal;
        }
        else
        {
            LinearModel? reduced = LinearModel.Fit([.. kept.Select(c => c.Name)], [.. kept.Select(c => (IReadOnlyList<double>)c.Values)], y.Values, Confidence);
            if (reduced is null)
            {
                return "The model without the terms tested cannot be fitted.";
            }

            sseReduced = reduced.SumSquaresError;
        }

        int q = tested.Count;
        TestedTerms = tested;
        PartialQ = q;

        if (full.DegreesOfFreedomError > 0 && full.MeanSquareError > 0)
        {
            PartialF = (sseReduced - full.SumSquaresError) / q / full.MeanSquareError;
            PartialP = 1 - MathNet.Numerics.Distributions.FisherSnedecor.CDF(q, full.DegreesOfFreedomError, Math.Max(0, PartialF));
        }

        return null;
    }

    /// <summary>
    /// When the model is a full second-order one in its variables (each variable, its square and every product of two;
    /// one variable and its square counts), the stationary point x_s = −½B⁻¹b, the response there, and its nature from
    /// B's eigenvalues (Montgomery and Runger, Ch. 14, response surface methods).
    /// </summary>
    private void StationaryOf(List<DataColumn> chosen, LinearModel m)
    {
        List<(IReadOnlyDictionary<DataColumn, int> Powers, double Coefficient)> terms = [];

        for (int j = 0; j < chosen.Count; j++)
        {
            DataColumn c = chosen[j];
            IReadOnlyDictionary<DataColumn, int> powers = Terms.TryGetValue(c, out var built) ? built : new Dictionary<DataColumn, int> { [c] = 1 };
            terms.Add((powers, m.Coefficients[j + 1].Estimate));
        }

        List<DataColumn> variables = [.. terms.Where(t => t.Powers.Count == 1 && t.Powers.Values.Single() == 1).Select(t => t.Powers.Keys.Single())];
        int k = variables.Count;
        HasSquaredTerm = terms.Any(t => t.Powers.Count == 1 && t.Powers.Values.Single() == 2);

        // What a full second-order model in these variables still lacks (empty when it is one).
        List<string> missing = [];
        foreach (DataColumn v in terms.SelectMany(t => t.Powers.Keys).Distinct().Where(v => !variables.Contains(v)))
        {
            missing.Add(v.Name);
        }

        for (int i = 0; i < k; i++)
        {
            if (!terms.Any(t => t.Powers.Count == 1 && t.Powers.TryGetValue(variables[i], out int p) && p == 2))
            {
                missing.Add($"{variables[i].Name}^2");
            }

            for (int j = i + 1; j < k; j++)
            {
                if (!terms.Any(t => t.Powers.Count == 2 && t.Powers.ContainsKey(variables[i]) && t.Powers.ContainsKey(variables[j])))
                {
                    missing.Add($"{variables[i].Name}*{variables[j].Name}");
                }
            }
        }

        bool extra = terms.Any(t => t.Powers.Values.Sum() > 2);

        if (k == 0 || missing.Count > 0 || extra)
        {
            if (HasSquaredTerm)
            {
                StationaryNature = "Not found: a second-order model needs each variable, its square and every product of two, and nothing of higher order" +
                                   (missing.Count > 0 ? $" (missing: {string.Join(", ", missing)})" : " (it has a term of third order or higher)");
            }

            return;
        }

        double[] b = new double[k];
        var bigB = MathNet.Numerics.LinearAlgebra.Matrix<double>.Build.Dense(k, k);

        foreach ((IReadOnlyDictionary<DataColumn, int> powers, double coefficient) in terms)
        {
            if (powers.Count == 1 && powers.Values.Single() == 1)
            {
                b[variables.IndexOf(powers.Keys.Single())] = coefficient;
            }
            else if (powers.Count == 1)
            {
                int i = variables.IndexOf(powers.Keys.Single());
                bigB[i, i] = coefficient;
            }
            else
            {
                int i = variables.IndexOf(powers.Keys.First()), j = variables.IndexOf(powers.Keys.Last());
                bigB[i, j] = bigB[j, i] = coefficient / 2;
            }
        }

        SurfaceVariables = variables;
        var evd = bigB.Evd(MathNet.Numerics.LinearAlgebra.Symmetricity.Symmetric);
        double[] eigen = [.. evd.EigenValues.Select(z => z.Real).Order()];
        double scale = eigen.Max(Math.Abs);

        if (scale <= 0 || eigen.Any(e => Math.Abs(e) < 1e-10 * scale))
        {
            StationaryNature = "None: the surface is a ridge (an eigenvalue of B is zero), with no single stationary point";
            return;
        }

        var xs = bigB.Solve(MathNet.Numerics.LinearAlgebra.Vector<double>.Build.Dense(b)) * -0.5;
        StationaryPoint = string.Join(", ", variables.Select((v, i) => $"{v.Name} = {xs[i].ToString("G5", CultureInfo.CurrentCulture)}"));
        StationaryX1 = xs[0];
        StationaryX2 = k > 1 ? xs[1] : double.NaN;
        StationaryResponse = m.Intercept + 0.5 * Enumerable.Range(0, k).Sum(i => xs[i] * b[i]);
        string kind = eigen.All(e => e < 0) ? "A maximum" : eigen.All(e => e > 0) ? "A minimum" : "A saddle point (a maximum in one direction, a minimum in another)";
        bool inside = Enumerable.Range(0, k).All(i => xs[i] >= variables[i].Values.Min() && xs[i] <= variables[i].Values.Max());
        StationaryNature = $"{kind}; eigenvalues of B {string.Join(", ", eigen.Select(e => e.ToString("G4", CultureInfo.CurrentCulture)))}" +
                           (inside ? "; inside the range of the data" : "; outside the range of the data, so the surface there is an extrapolation");
    }


    /// <summary>The 0-based rows of the last hold-out test set (empty without one), for the code.</summary>
    [StatistleIgnore]
    public IReadOnlyList<int> HoldOutTestRows { get; private set; } = [];

    /// <summary>Where the coefficient named in <see cref="CoefficientOf"/> is in the fitted model (0 = the intercept); null when it is not there.</summary>
    private int? ChosenIndex()
    {
        string name = CoefficientOf.Trim();

        if (Model is null || name.Length == 0)
        {
            return null;
        }

        if (name.Equals("Intercept", StringComparison.OrdinalIgnoreCase))
        {
            name = "(Intercept)";
        }

        for (int j = 0; j < Model.Coefficients.Count; j++)
        {
            if (string.Equals(Model.Coefficients[j].Name, name, StringComparison.OrdinalIgnoreCase)
                || j > 0 && j - 1 < Columns.Count - 1 && Names(Columns[j - 1], name))
            {
                return j;
            }
        }

        return null;
    }

    /// <summary>The stored table id: a reference "id␟column" (as a task's "@Table/" writes) keeps only the table.</summary>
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
        propertyName is nameof(Table) or nameof(Response) or nameof(Predictors) ? TableChosen() : null;

    public IReadOnlyList<PlotSpec> Figures(UnitSelection? units)
    {
        if (Model is null || ResponseColumn is null)
        {
            return [];
        }

        return
        [
            RegressionFigures.ObservedVersusPredicted($"{Name} — observed against predicted {ResponseColumn.Name}", Model, ResponseColumn.Values),
            RegressionFigures.ResidualsVersusFitted($"{Name} — residuals against fitted values", Model),
            RegressionFigures.NormalQq($"{Name} — normal Q–Q plot of residuals", Model),
        ];
    }

    /// <summary>A predictor's variable name in the code: a column's identifier, or for a built term speed_sq, speed_x_coolant.</summary>
    private string CodeName(DataColumn column) =>
        Terms.TryGetValue(column, out var powers)
            ? string.Join("_x_", powers.Select(kv => CodeText.Identifier(kv.Key.Name) + kv.Value switch { 1 => "", 2 => "_sq", 3 => "_cu", _ => $"_pow{kv.Value}" }))
            : CodeText.Identifier(column.Name);

    public string Code(CodeLanguage language)
    {
        var s = new ScriptBuilder(language);

        if (Model is null || ResponseColumn is null)
        {
            return string.Empty;
        }

        IReadOnlyList<DataColumn> predictors = [.. Columns.Take(Columns.Count - 1)];
        string[] names = [.. predictors.Select(CodeName)];
        string yName = CodeText.Identifier(ResponseColumn.Name, "y");
        s.Imports(scipyStats: true, pandas: true, statsmodels: true);
        s.Either("from statsmodels.stats.stattools import durbin_watson\nfrom statsmodels.stats.outliers_influence import variance_inflation_factor", "# Base R plus the formulas; car::vif and car::durbinWatsonTest give the same diagnostics");
        s.Line();
        s.Comment($"The data: {ResponseColumn.Name} on {string.Join(", ", predictors.Select(c => c.Name))}");

        // The columns themselves, then any term built from them (Module 15): a square, a product.
        List<DataColumn> written = [];
        foreach (DataColumn column in predictors)
        {
            IEnumerable<DataColumn> bases = Terms.TryGetValue(column, out var powers) ? powers.Keys : [column];
            foreach (DataColumn b in bases.Where(b => !written.Contains(b)))
            {
                s.Vector(CodeText.Identifier(b.Name), b.Values);
                written.Add(b);
            }
        }

        foreach (DataColumn column in predictors.Where(Terms.ContainsKey))
        {
            IReadOnlyDictionary<DataColumn, int> powers = Terms[column];
            string Py(KeyValuePair<DataColumn, int> kv) => CodeText.Identifier(kv.Key.Name) + (kv.Value == 1 ? "" : $" ** {kv.Value}");
            string R(KeyValuePair<DataColumn, int> kv) => CodeText.Identifier(kv.Key.Name) + (kv.Value == 1 ? "" : $"^{kv.Value}");
            s.Either($"{CodeName(column)} = {string.Join(" * ", powers.Select(Py))}   # the term {column.Name}",
                     $"{CodeName(column)} <- {string.Join(" * ", powers.Select(R))}   # the term {column.Name}");
        }

        s.Vector(yName, ResponseColumn.Values);
        s.Assign("alpha", Math.Round(1 - Confidence, 10));

        if (Selection != VariableSelection.AllEntered)
        {
            s.Comment($"Predictors chosen by {(Selection == VariableSelection.Forward ? "forward selection" : "backward elimination")} at α = 0.05: {PredictorsUsed}");
        }

        s.Either($"X = pd.DataFrame({{{string.Join(", ", names.Select(n => $"'{n}': {n}"))}}})", $"data <- data.frame({string.Join(", ", names)}, {yName})");
        s.Either($"fit = sm.OLS({yName}, sm.add_constant(X)).fit()", $"fit <- lm({yName} ~ {string.Join(" + ", names)}, data = data)");
        s.Either("n, p = int(fit.nobs), len(fit.params)", $"n <- length({yName}); p <- length(coef(fit))");
        s.Line();
        s.PrintRaw("Observations (n)", "n", "n");
        s.PrintText("Predictors in the model", PredictorsUsed);
        s.PrintText("Equation", Equation);
        s.Either("print(\"Coefficients:\"); print(fit.summary2(alpha=alpha).tables[1])", "cat(\"Coefficients:\\n\"); print(cbind(summary(fit)$coefficients, confint(fit, level = 1 - alpha)))");

        if (ChosenIndex() is int j)
        {
            string name = Model.Coefficients[j].Name;
            s.Comment($"The line of the coefficient table for {name}");
            s.Print("Chosen coefficient (b)", $"fit.params.iloc[{j}]", $"coef(summary(fit))[{j + 1}, 1]", 4);
            s.Print("Standard error of b", $"fit.bse.iloc[{j}]", $"coef(summary(fit))[{j + 1}, 2]", 4);
            s.Print("t statistic of b", $"fit.tvalues.iloc[{j}]", $"coef(summary(fit))[{j + 1}, 3]", 4);
            s.Print("p-value of b", $"fit.pvalues.iloc[{j}]", $"coef(summary(fit))[{j + 1}, 4]", 4);
        }

        s.Print("R²", "fit.rsquared", "summary(fit)$r.squared", 4);
        s.Print("Adjusted R²", "fit.rsquared_adj", "summary(fit)$adj.r.squared", 4);
        s.Print("Residual standard error (σ̂)", "np.sqrt(fit.mse_resid)", "summary(fit)$sigma", 4);
        s.Print("ANOVA F", "fit.fvalue", "summary(fit)$fstatistic[[1]]", 4);
        s.Print("ANOVA p-value", "fit.f_pvalue", "pf(summary(fit)$fstatistic[[1]], summary(fit)$fstatistic[[2]], summary(fit)$fstatistic[[3]], lower.tail = FALSE)", 4);
        s.PrintRaw("Regression degrees of freedom", "int(fit.df_model)", "p - 1");
        s.PrintRaw("Error degrees of freedom", "int(fit.df_resid)", "n - p");
        s.Print("SS error", "fit.ssr", "sum(residuals(fit)^2)", 4);

        if (TestedTerms.Count > 0 && !double.IsNaN(PartialF))
        {
            string[] dropped = [.. TestedTerms.Select(CodeName)];
            string[] kept = [.. names.Where(n => !dropped.Contains(n))];
            s.Line();
            s.Comment($"Partial F-test: the model without {string.Join(", ", TestedTerms.Select(c => c.Name))} against the full model");
            s.Either(kept.Length == 0 ? $"reduced = sm.OLS({yName}, np.ones(len({yName}))).fit()" : $"reduced = sm.OLS({yName}, sm.add_constant(X[[{string.Join(", ", kept.Select(k => $"'{k}'"))}]])).fit()",
                     $"reduced <- lm({yName} ~ {(kept.Length == 0 ? "1" : string.Join(" + ", kept))}, data = data)");
            s.Either("f_partial, p_partial, q = fit.compare_f_test(reduced)", "cmp <- anova(reduced, fit); f_partial <- cmp$F[2]; p_partial <- cmp$`Pr(>F)`[2]; q <- cmp$Df[2]");
            s.PrintRaw("Terms tested (q)", "int(q)", "q");
            s.Print("Partial F", "f_partial", "f_partial", 4);
            s.Print("p-value of the partial F", "p_partial", "p_partial", 4);
        }

        if (HasSquaredTerm && (SurfaceVariables.Count == 0 || double.IsNaN(StationaryX1)))
        {
            s.PrintText("Stationary point", StationaryPoint);
            s.PrintText("Nature of the stationary point", StationaryNature);
        }

        if (SurfaceVariables.Count > 0 && !double.IsNaN(StationaryX1))
        {
            int k = SurfaceVariables.Count;
            string Coef(DataColumn term, bool py) => py ? $"fit.params['{CodeName(term)}']" : $"coef(fit)[[\"{CodeName(term)}\"]]";
            DataColumn Linear(DataColumn v) => predictors.First(c => ReferenceEquals(c, v));
            DataColumn Square(DataColumn v) => predictors.First(c => Terms.TryGetValue(c, out var pw) && pw.Count == 1 && pw.ContainsKey(v));
            DataColumn Cross(DataColumn u, DataColumn v) => predictors.First(c => Terms.TryGetValue(c, out var pw) && pw.Count == 2 && pw.ContainsKey(u) && pw.ContainsKey(v));
            string Matrix(bool py)
            {
                List<string> rows = [];
                for (int i = 0; i < k; i++)
                {
                    List<string> cells = [];
                    for (int j = 0; j < k; j++)
                    {
                        cells.Add(i == j ? Coef(Square(SurfaceVariables[i]), py) : $"{Coef(Cross(SurfaceVariables[i], SurfaceVariables[j]), py)} / 2");
                    }

                    rows.Add(py ? "[" + string.Join(", ", cells) + "]" : string.Join(", ", cells));
                }

                return py ? "np.array([" + string.Join(", ", rows) + "])" : $"matrix(c({string.Join(", ", rows)}), {k}, {k}, byrow = TRUE)";
            }

            s.Line();
            s.Comment("The second-order surface: b the linear coefficients, B the second-order ones; stationary point x_s = -B^-1 b / 2");
            s.Either("b = np.array([" + string.Join(", ", SurfaceVariables.Select(v => Coef(Linear(v), true))) + "])",
                     "b <- c(" + string.Join(", ", SurfaceVariables.Select(v => Coef(Linear(v), false))) + ")");
            s.Either("B = " + Matrix(true), "B <- " + Matrix(false));
            s.Either("xs = -0.5 * np.linalg.solve(B, b)", "xs <- -0.5 * solve(B, b)");
            s.Print("Stationary point, first variable", "xs[0]", "xs[1]", 4);
            if (k > 1)
            {
                s.Print("Stationary point, second variable", "xs[1]", "xs[2]", 4);
            }

            s.PrintText("Stationary point", StationaryPoint);
            s.Print("Predicted response at the stationary point", "fit.params['const'] + 0.5 * xs @ b", "coef(fit)[[1]] + 0.5 * sum(xs * b)", 4);
            s.Either("print(\"Eigenvalues of B:\", np.linalg.eigvalsh(B))", "cat(\"Eigenvalues of B:\", eigen(B, symmetric = TRUE)$values, \"\\n\")");
            s.PrintText("Nature of the stationary point", StationaryNature);
        }
        s.Line();
        s.Comment("Variance inflation factors (1 for a single predictor)");

        if (names.Length > 1)
        {
            s.Either("Xc = sm.add_constant(X); vif = [variance_inflation_factor(Xc.values, j) for j in range(1, Xc.shape[1])]",
                     $"vif <- sapply(seq_along(coef(fit))[-1], function(j) {{ Xj <- model.matrix(fit)[, -1]; r2 <- summary(lm(Xj[, j - 1] ~ Xj[, -(j - 1)]))$r.squared; 1 / (1 - r2) }})");
        }
        else
        {
            s.Either("vif = [1.0]", "vif <- c(1)");
        }

        s.Print("Largest VIF", "max(vif)", "max(vif)", 4);
        s.Either("print(\"Predictor with the largest VIF: \" + X.columns[int(np.argmax(vif))])", $"cat(\"Predictor with the largest VIF:\", names(coef(fit))[-1][which.max(vif)], \"\\n\")");
        s.Line();
        s.Comment("Diagnostics (Module 13)");
        s.Either("resid = fit.resid", "resid <- residuals(fit)");
        s.Print("Durbin–Watson", "durbin_watson(resid)", "sum(diff(resid)^2) / sum(resid^2)", 4);
        s.Either("w, p_w = stats.shapiro(resid)", "sw <- shapiro.test(resid); w <- sw$statistic; p_w <- sw$p.value");
        s.Print("Shapiro–Wilk W of residuals", "w", "w", 4);
        s.Print("Shapiro–Wilk p of residuals", "p_w", "p_w", 4);
        s.Either("influence = fit.get_influence()", "cd <- cooks.distance(fit); h <- hatvalues(fit)");
        s.Print("Largest Cook's distance", "influence.cooks_distance[0].max()", "max(cd)", 4);
        s.Either("print(\"Most influential observation: row \" + str(int(np.argmax(influence.cooks_distance[0])) + 1))", "cat(\"Most influential observation: row\", which.max(cd), \"\\n\")");
        s.Print("Largest leverage", "influence.hat_matrix_diag.max()", "max(h)", 4);
        s.Print("In-sample RMSE", "np.sqrt(fit.ssr / n)", "sqrt(sum(resid^2) / n)", 4);
        s.PrintText("Selection", SelectionNote);

        if (!double.IsNaN(CvRmse))
        {
            int k = (int)Math.Round(Folds);
            s.Line();
            s.Comment($"{k}-fold cross-validation with contiguous folds (scikit-learn's KFold(shuffle=False))");
            s.Assign("k", k);
            s.Either("Xc = sm.add_constant(X).values; yv = np.asarray(" + yName + ", dtype=float); sq = 0.0",
                     $"Xc <- cbind(1, as.matrix(data[, seq_len(ncol(data) - 1)])); yv <- {yName}; sq <- 0");
            s.Either("for f in range(k):", "for (f in 0:(k - 1)) {");
            s.Either("    start, end = f * n // k, (f + 1) * n // k", "  start <- floor(f * n / k) + 1; end <- floor((f + 1) * n / k)");
            s.Either("    test = np.arange(start, end); train = np.setdiff1d(np.arange(n), test)", "  test <- start:end; train <- setdiff(seq_len(n), test)");
            s.Either("    beta = np.linalg.lstsq(Xc[train], yv[train], rcond=None)[0]", "  beta <- qr.solve(Xc[train, , drop = FALSE], yv[train])");
            s.Either("    sq += np.sum((yv[test] - Xc[test] @ beta) ** 2)", "  sq <- sq + sum((yv[test] - Xc[test, , drop = FALSE] %*% beta)^2)");
            s.Either(string.Empty, "}");
            s.Print("Cross-validated RMSE", "np.sqrt(sq / n)", "sqrt(sq / n)", 4);
        }

        if (HoldOutTestRows.Count > 0)
        {
            s.Line();
            s.Comment($"Hold-out: {HoldOutTestRows.Count} test rows drawn by the program's seeded shuffle (seed {HoldOutSeed:F0}); numpy and R would draw others from the same seed, so the rows are listed");
            s.Either("Xc = sm.add_constant(X).values; yv = np.asarray(" + yName + ", dtype=float)",
                     $"Xc <- cbind(1, as.matrix(data[, seq_len(ncol(data) - 1)])); yv <- {yName}");
            s.Either($"test = np.array([{string.Join(", ", HoldOutTestRows)}]); train = np.setdiff1d(np.arange(n), test)",
                     $"test <- c({string.Join(", ", HoldOutTestRows.Select(i => i + 1))}); train <- setdiff(seq_len(n), test)");
            s.PrintRaw("Hold-out test rows", "len(test)", "length(test)");
            s.PrintText("Rows in the test set", HoldOutRowList);
            s.Either("beta = np.linalg.lstsq(Xc[train], yv[train], rcond=None)[0]", "beta <- qr.solve(Xc[train, , drop = FALSE], yv[train])");
            s.Print("Hold-out test RMSE", "np.sqrt(np.mean((yv[test] - Xc[test] @ beta) ** 2))", "sqrt(mean((yv[test] - Xc[test, , drop = FALSE] %*% beta)^2))", 4);
        }

        s.Line();
        s.Either("print(fit.summary())", "print(summary(fit))");
        return s.ToString();
    }
}

/// <summary>A selection procedure is a method: it says which predictors the model keeps.</summary>
public interface ISelectionMethod : ICalculationMethod
{
    List<DataColumn> Choose(IReadOnlyList<DataColumn> candidates, DataColumn response, double confidence, out string note);
}

public abstract class SelectionMethod : CalculationMethod<MultipleRegression>, ISelectionMethod
{
    public abstract VariableSelection Selects { get; }

    public override bool IsApplicableTo(MultipleRegression subject) => subject is not null && subject.Selection == Selects;

    public override string Citation =>
        "EGN3443 Modules 12–13; Montgomery, D. C. and Runger, G. C., Applied Statistics and Probability for " +
        "Engineers, 7th ed., 2018, Chapter 12 (multiple linear regression; §12-6 aspects of multiple regression " +
        "modeling: multicollinearity and variable selection).";

    public override IReadOnlyList<string> Inputs =>
        [nameof(MultipleRegression.Table), nameof(MultipleRegression.Response), nameof(MultipleRegression.Predictors), nameof(MultipleRegression.Confidence), nameof(MultipleRegression.CoefficientOf), nameof(MultipleRegression.Folds),
         nameof(MultipleRegression.HoldOutShare), nameof(MultipleRegression.HoldOutSeed)];

    public override IReadOnlyList<string> Outputs =>
    [
        nameof(MultipleRegression.Count), nameof(MultipleRegression.PredictorsUsed), nameof(MultipleRegression.Equation), nameof(MultipleRegression.CoefficientTable),
        nameof(MultipleRegression.ChosenEstimate), nameof(MultipleRegression.ChosenSe), nameof(MultipleRegression.ChosenT), nameof(MultipleRegression.ChosenP),
        nameof(MultipleRegression.RSquared), nameof(MultipleRegression.AdjustedRSquared), nameof(MultipleRegression.ResidualSe),
        nameof(MultipleRegression.FStatistic), nameof(MultipleRegression.FP), nameof(MultipleRegression.DfRegression), nameof(MultipleRegression.DfError),
        nameof(MultipleRegression.SsError), nameof(MultipleRegression.MaxVif), nameof(MultipleRegression.MaxVifPredictor), nameof(MultipleRegression.DurbinWatson),
        nameof(MultipleRegression.ShapiroW), nameof(MultipleRegression.ShapiroP), nameof(MultipleRegression.MaxCooksD), nameof(MultipleRegression.Influential),
        nameof(MultipleRegression.MaxLeverage), nameof(MultipleRegression.InSampleRmse), nameof(MultipleRegression.CvRmse),
        nameof(MultipleRegression.HoldOutCount), nameof(MultipleRegression.HoldOutRowList), nameof(MultipleRegression.HoldOutRmse), nameof(MultipleRegression.SelectionNote),
    ];

    public override void Apply(MultipleRegression subject) => subject.Recalculate();

    public abstract List<DataColumn> Choose(IReadOnlyList<DataColumn> candidates, DataColumn response, double confidence, out string note);

    protected static LinearModel? FitOf(IReadOnlyList<DataColumn> predictors, DataColumn response, double confidence) =>
        LinearModel.Fit([.. predictors.Select(c => c.Name)], [.. predictors.Select(c => (IReadOnlyList<double>)c.Values)], response.Values, confidence);
}

public sealed class AllPredictors : SelectionMethod
{
    public override VariableSelection Selects => VariableSelection.AllEntered;

    public override string Name => "Multiple linear regression";

    public override string Description => "β̂ = (XᵀX)⁻¹Xᵀy on every predictor listed; coefficient tests on n − p degrees of freedom; VIFs; residual diagnostics; k-fold cross-validation.";

    public override List<DataColumn> Choose(IReadOnlyList<DataColumn> candidates, DataColumn response, double confidence, out string note)
    {
        note = "All the predictors listed were fitted.";
        return [.. candidates];
    }
}

public sealed class ForwardSelection : SelectionMethod
{
    public override VariableSelection Selects => VariableSelection.Forward;

    public override string Name => "Forward selection";

    public override string Description => "Starting from no predictors, add the one with the smallest p-value while that p < 0.05.";

    public override List<DataColumn> Choose(IReadOnlyList<DataColumn> candidates, DataColumn response, double confidence, out string note)
    {
        List<DataColumn> chosen = [];
        List<string> steps = [];

        while (true)
        {
            DataColumn? best = null;
            double bestP = double.PositiveInfinity;

            foreach (DataColumn candidate in candidates.Where(c => !chosen.Contains(c)))
            {
                LinearModel? trial = FitOf([.. chosen, candidate], response, confidence);
                double p = trial?.Coefficients[^1].PValue ?? double.PositiveInfinity;

                if (p < bestP)
                {
                    bestP = p;
                    best = candidate;
                }
            }

            if (best is null || bestP >= 0.05)
            {
                steps.Add(best is null ? "no candidate left" : $"stopped: adding {best.Name} would give p = {bestP:F4}");
                break;
            }

            chosen.Add(best);
            steps.Add($"added {best.Name} (p = {bestP:F4})");
        }

        note = string.Join("; ", steps);
        return chosen;
    }
}

public sealed class BackwardElimination : SelectionMethod
{
    public override VariableSelection Selects => VariableSelection.Backward;

    public override string Name => "Backward elimination";

    public override string Description => "Starting from all the predictors, drop the one with the largest p-value while that p ≥ 0.05.";

    public override List<DataColumn> Choose(IReadOnlyList<DataColumn> candidates, DataColumn response, double confidence, out string note)
    {
        List<DataColumn> chosen = [.. candidates];
        List<string> steps = [];

        while (chosen.Count > 0)
        {
            LinearModel? model = FitOf(chosen, response, confidence);

            if (model is null)
            {
                throw new ArgumentOutOfRangeException(nameof(candidates), "The predictors are collinear; drop one before selecting.");
            }

            Coefficient worst = model.Coefficients.Skip(1).OrderByDescending(c => c.PValue).First();

            if (worst.PValue < 0.05)
            {
                steps.Add($"stopped: every remaining p < 0.05 (largest {worst.Name}, p = {worst.PValue:F4})");
                break;
            }

            chosen.Remove(chosen.First(c => c.Name == worst.Name));
            steps.Add($"dropped {worst.Name} (p = {worst.PValue:F4})");
        }

        note = string.Join("; ", steps);
        return chosen;
    }
}

/// <summary>The partial (extra-sum-of-squares) F-test of a group of terms, when terms to test are named.</summary>
public sealed class PartialFTest : CalculationMethod<MultipleRegression>
{
    public override string Name => "Partial F-test (extra sum of squares)";

    public override string Description =>
        "F = ((SS_E(reduced) − SS_E(full))/q) / MS_E(full) on q and n − p degrees of freedom, the reduced model being the " +
        "full one without the q terms tested.";

    public override string Citation =>
        "Montgomery, D. C. and Runger, G. C., Applied Statistics and Probability for Engineers, 7th ed., 2018, Chapter 12 " +
        "(tests on subsets of coefficients: the extra sum of squares method).";

    public override IReadOnlyList<string> Inputs => [];

    public override IReadOnlyList<string> Outputs =>
        [nameof(MultipleRegression.PartialQ), nameof(MultipleRegression.PartialF), nameof(MultipleRegression.PartialP)];

    public override bool IsApplicableTo(MultipleRegression subject) => subject is not null && subject.TermsToTest.Trim().Length > 0;

    public override void Apply(MultipleRegression subject) => subject.Recalculate();
}

/// <summary>The stationary point of a second-order response surface, when the model is one.</summary>
public sealed class SecondOrderSurface : CalculationMethod<MultipleRegression>
{
    public override string Name => "Stationary point of a second-order surface";

    public override string Description =>
        "ŷ = b₀ + xᵀb + xᵀBx with B holding the squares' coefficients on its diagonal and half of each product's off it; " +
        "x_s = −½B⁻¹b, ŷ_s = b₀ + ½x_sᵀb; the eigenvalues of B say a maximum (all negative), a minimum (all positive) or " +
        "a saddle (mixed signs).";

    public override string Citation =>
        "Montgomery, D. C. and Runger, G. C., Applied Statistics and Probability for Engineers, 7th ed., 2018, Chapter 14 " +
        "(response surface methods and designs); Montgomery, D. C., Design and Analysis of Experiments, 9th ed., 2017, " +
        "Chapter 11 (the canonical analysis of a second-order model).";

    public override IReadOnlyList<string> Inputs => [];

    public override IReadOnlyList<string> Outputs =>
    [
        nameof(MultipleRegression.StationaryPoint), nameof(MultipleRegression.StationaryX1), nameof(MultipleRegression.StationaryX2),
        nameof(MultipleRegression.StationaryResponse), nameof(MultipleRegression.StationaryNature),
    ];

    public override bool IsApplicableTo(MultipleRegression subject) => subject is not null && (subject.SurfaceVariables.Count > 0 || subject.HasSquaredTerm);

    public override void Apply(MultipleRegression subject) => subject.Recalculate();
}
