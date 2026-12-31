# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

> **Becoming Statistics+ (Ron, 2026-11-11).** The Statistics+ name goes on this Store product, and the program
> becomes a learning program like PLC+. It follows EGN3443 topic by topic, and each topic has Learn / Example /
> Exercise / Reference tabs. The calculator stays as the Workbench. Learners and reports come from PLC+'s
> `Learning.Core`, which becomes a shared package. Read `docs/LEARNING-PATH.md`, `docs/PLAN.md` (section
> *Statistics+*) and `docs/DEVELOPMENT-PLAN.md` phases 7–16. The code names stay Statistle.
>
> **Built 2026-11-11 (phases 7–11 to the pilot):** the name and 2.0.0; `src/Statistle.Learning` (tasks, `StatsTaskRunner`:
> answers calculated by the analysis, `StatsContent` + validator); `src/Statistle.App/Learning/` (Who is learning?,
> `CoursePage`, `TaskWorkspace`, Markdown and quiz views, ported from PLC+); the Course | Workbench strip; the Learner
> menu and idle lock; `content/egn3443` with the **Module 2 pilot** (`docs/CONTENT-FORMAT.md`). Ron approved the pilot
> 2026-11-11 (plan 11.1 ✅). **The same day, phase 11:** Start here (module 0) and Modules 1, 3 and 4 written; the
> **Simulation** analysis (seeded xoshiro256**, so a task's answers never change), control limits and the number of
> outliers in Descriptive statistics; recognized mistakes, `wrong`, `lookAgain`, figures in questions.
> **Phase 12 the same day:** Modules 5–9 written; **Chi-square tests** (new analysis), **Weibull** and a **fit to a
> data column** (Continuous distribution); every analysis's generated R is now run in R by the tests (it found the
> 'two-sided' and pstats bugs). **Phase 13 the same day:** Modules 10–14 written (two-sample II, regression,
> multiple regression, validating regression, ANOVA); the **hold-out split** in Multiple regression (plan 10.10),
> **Coefficient to read** (one coefficient as numbers), ANOVA figures that name their groups; `docs/OUTCOMES.md` from
> `tools/make-outcomes.py`. Ron's answers the same day: Module 9 uses the course's variance rule, **Welch's ANOVA**
> in One-way ANOVA (plan 10.17), course-site slips kept in `docs/COURSE-SITE-NOTES.md`, pushed to GitHub (`reaglin/Statsitle`).
> **Phase 14 the same day:** Hand in a progress report (signed PDF with each passed exercise's results and figure, the
> `STAT1|` result line, File ▸ Check reports and class codes) on **Learning Core 1.2.0** (`Eaglin.Learning.Reports.Pdf`); the
> instructors' page softwareplus.ai/statistle/help/reports.html. **Phase 15 (2026-11-12):** the full UX sweep (1 Critical, 7 Major,
> 31 Minor, all fixed: `docs/ux-reviews/2026-11-12-pre-release.md`), the Store listing and submission notes for 2.0, the privacy page
> for learners and reports (live), Store screenshots from `StoreShots` (`STATISTLE_STORE_SHOTS=<folder> dotnet test tests/Statistle.App.Tests --filter StoreShots`),
> the site page drafted as `statistle/index-next.html`. ⚠️ Ron's hand-test round 2.0 (parts P–W), then WACK and submit. A sample report: `STATISTLE_REPORT_SAMPLES=<folder> dotnet test tests/Statistle.App.Tests --filter Write_a_sample_report`. Figures of every task as PNGs: `STATISTLE_FIGURE_SHOTS=<folder> dotnet test tests/Statistle.App.Tests --filter FigureShots`.
> **Phase 17 (2026-11-17), the PlusBook pattern:** examples to try go on the Example tab, each with a figure (Learning Core plan
> 3.22). `[[example: Title]]` sections after a Learn page, `[[see-example: N]]` buttons on it, and `[[try: task Setting=low..high | Results]]`
> (`TrySpec`, `TryAnalysis`) that recalculates the analysis as the learner changes it; 89 examples on 83 items. `docs/CONTENT-FORMAT.md`
> *Examples to try*; `docs/TRY-SETTINGS.md`; check an example's numbers with `STATISTLE_PRINT_TASK=<id> STATISTLE_PRINT_CHANGES="…" dotnet test tests/Statistle.Learning.Tests --filter Print_a_task`.
> Pictures of the Course for checking by eye: `STATISTLE_COURSE_SHOTS=<folder> dotnet test tests/Statistle.App.Tests --filter CourseShots`.
> **The window's room (2026-11-23, plan W.0–W.6, F.1):** on **Learning Core 1.10.2** (`Eaglin.Learning.Wpf` too; the core's
> `ExamplePages` replaces this repo's copy). PlusBook Tools first in the path (My progress, Hand in a report, the Workbench); PlusBook
> Learning's green block under the lavender tree, folding down; a light blue help panel in the Course that hides to the right (F1),
> both kept per learner; the start screen in four coloured sections, three folded; "In development"; Help ▸ Send feedback
> (`App.SetUpLearning` sets the site folder and version). One part, so no part rows. Tests in `WindowRoomTests.cs`. ⚠️ Ron's hand-test
> round 2026-11-23 (parts Y–Z of `docs/MANUAL-TESTING.md`).
> **Up to the other PlusBooks (2026-11-23, plan phase N; Ron: "Bring the Statistics up to the standard of the other PlusBooks"):**
> My notes (`NotesPanel`, `NoteWindow`, ✎ marks in `MarkdownView`; no Ask the AI: Statistics+ has no AI), the Glossary
> (`content/egn3443/glossary.md`, `GlossaryPanel`, dotted-underline key terms), Course Links, the Workbench's help as a light blue
> column that hides to the right; **the book in three parts** (`content/egn3443/parts/`, `StatsContent.PartPages`): Part I ·
> Fundamental Statistics for Engineers (Modules 1–14), Parts II · Advanced Statistics (15–18) and III · Additional Applications of
> Statistics (19–24). ⚠️ Ron's hand-test round 2026-11-23b (parts AA–AF).
> **Part III written (2026-11-23, plan P.6–P.7; Ron: Q19 keep the fields, add Sports):** Modules 19 Biology and Medicine, 20 Business
> and Economics (the pilot), 21 Environmental and Earth Sciences, 22 Social Sciences and Psychology, 23 Data Science and Computing,
> 24 Sports: six items and a check each, applications that point back to Part I; data illustrative unless cited
> (`docs/METHODS-AND-SOURCES.md`, Part III). No new analysis. Print a module's results while writing:
> `STATISTLE_PRINT_TASKS=st.m24. STATISTLE_PRINT_FILE=<file> dotnet test tests/Statistle.Learning.Tests --filter Print_tasks_when_asked`.
> Part II (15–18) complete since 2026-12-31 (Modules 16–18 written for 4.0.0; their programs run in the lessons, not on the Workbench: Ron). Ron passed rounds 2026-11-23, 23b and 23c (*"Excellent work, tests well."*).
> **Release 2.1.0 prepared (2026-11-23, plan phase R; the first as Statistics+, 2.0.0 never submitted):** `artifacts\Statistle_2.1.0.0_x64_bundle.msixupload`
> (78.1 MB, family name `DeanEaglin.statistle_xs303fgqvwdg8`), 10 screenshots in `resources/images/store/screenshots-2.1/`, listing and
> notes in `resources/`. WACK PASS 23/24; submitted 2026-11-23; **live on the Microsoft Store 2026-11-24** (tagged `v2.1.0`).
> **The readiness round (2026-12-01; plan section "The readiness round", RR.1–RR.7, E.1), version 2.2.0:** Learning Core 1.10.2 → 1.40.0;
> **W.8** the path hides to the left (◂ Hide menu, the Menu (F2) strip, F2 anywhere, a new **Go** menu), **W.10** Send feedback about this
> page on the My notes tab (`Learning/PageFeedback.cs`), **W.11** Fold the parts, **W.12** the **Print** tab (Ctrl+6; `Learning/CoursePrint.cs` on the
> core's `PrintPanel`), **W.13** the courses each module's outcomes meet (`tools/outcome_guides.py`, run `python tools/make-outcomes.py`;
> EGN3443 and STA2023 guides in `docs/sources/guides/`, STA3032 requested), **W.14** `ScreenFit` (help steps aside below 1420 px). W.8–W.10
> had been marked built in the plan without being in the code (corrected); W.9 does not apply (no AI). Tests in `ReadinessTests.cs`;
> `docs/REVIEW-LIST.md` is what waits for Ron. Part II began with **Module 15 as its pilot** (D7).
> ⚠️ Ron: hand-test round 2026-12-01 (parts BA–BF), then the Store package.
> **Module 15 written (2026-12-01, plan P.2–P.2d; Part II's pilot, D7):** Advanced Regression and Experimental Design, eight items
> (interactions and the partial F-test, polynomial, nonlinear, checking and comparing models, two-level factorials with Lenth's method,
> fractional factorials, response surfaces, the check); 16–18 followed on 2026-12-31. New in the core: **Nonlinear regression**
> (`Methods/Regression/NonlinearLeastSquares.cs`, Levenberg–Marquardt, tested against NIST StRD certified values) and **Two-level
> factorial design** (`Methods/Inference/Factorial.cs`, against statsmodels and Montgomery's published effects); in **Multiple
> regression** built terms (`x^2`, `x*z`, `x:z`, `x²`), Terms to test together (partial F) and the stationary point; tests in
> `tests/Statistle.Tests/Module15Tests.cs`, every new configuration in the Python cross-check (put a Python with numpy, scipy and statsmodels
> first on the PATH). Examples to try can change a line of text (`TryInputKind.Text`). Learning Core **1.40.1** (code prints as written;
> `CoursePrint.KeepCode` gone, E.1 closed). **STA3032**'s guide (published 2026-12-01) is the outcome map's third column. Reviews in
> `docs/ux-reviews/2026-12-01-module-15.md` and `docs/STATISTICS-REVIEW-MODULE-15.md`. ⚠️ Ron: hand-test round 2026-12-01b (parts CA–CF).
> **2.2.0 prepared for the Store (2026-12-01, plan phase S, `../PLUSBOOK-2.0-PACKAGE.md`):** `artifacts\Statistle_2.2.0.0_x64_bundle.msixupload`
> (78.3 MB, family name `DeanEaglin.statistle_xs303fgqvwdg8` checked), Learning Core 1.40.1, 816 tests green, twelve screenshots in
> `resources/images/store/screenshots-2.2/` (`StoreShots` adds Module 15 and the Print tab), the listing and notes for 2.2.0 in `resources/`,
> softwareplus.ai/statistle says 2.2. Whole book free, no add-ons. The generated R is still not run (REVIEW-LIST 4a). ⚠️ Ron: WACK and
> upload; then Claude the rest of the submission.
> **3.5.0 on Learning Core 3.6.1 (2026-12-16, portfolio `docs/COLLEGE-35-PLAN.md`; plan W.21, W.22, C.35, L.1):** the Course takes the 3.5
> parts in its own page (`Learning/CoursePage.Flow.cs`): tabs Learn, Example, Laboratory, Exercise, Review · Reference, Resources · My notes,
> Feedback, Print in three colored groups; Next/Previous through an item's tabs to the next item; Ctrl+1–9 by name, Ctrl+Shift+F Feedback;
> instructors' contributions (bundled `content/egn3443/contributions.json`, live from softwareplus.ai/statistle) on their tabs and in strips
> under the Example and the Exercise; Contribute… on the Feedback tab. Modules marked `ready`; strict gate 0. Tests `FlowTests`; test
> windows all off-screen (`Left/Top = -32000`, Manual). ⚠️ Ron: hand-test round 3.5.0 (`docs/MANUAL-TESTING.md`).
> **3.6.0 prepared for the Store (2026-12-18, plan phase T; Ron: book major.minor = Learning Core's):** Learning Core 3.6.3, version 3.6.0
> (3.5.0 never packaged); 827 tests green, strict gate 0; `artifacts\store\Statistle_3.6.0.0_x64_bundle.msixupload` (94.2 MB, family name
> `DeanEaglin.statistle_xs303fgqvwdg8` checked, packaged content 3.6.0); screenshots in `resources/images/store/screenshots-3.6/`; What's new
> covers everything since 2.2.0. Build the package with `./packaging/make-msixupload.ps1 -IdentityName 'DeanEaglin.statistle' -Publisher
> 'CN=E88392BA-A722-4B3A-8372-04403A55AA63' -OutputDirectory artifacts\store`. ⚠️ Ron: hand-test round 3.6.0, check 2.2.0 in Partner Center,
> WACK and upload; the privacy page's contributions section still to add and deploy (plan T.6).
> **3.6.1 on Learning Core 3.6.6 (2026-12-22; 3.6.0 in certification):** Learning Core 3.6.3 → 3.6.6, version 3.6.1; the Astra/Neon round
> of 2026-12-19 included. Statistics+ keeps its own `MarkdownView`/`QuizView`, so it keeps its own picture code and the hand-written AI note
> (LearningCore `docs/MIGRATING-TO-NEXT-CORE.md`, Exceptions); the core checks `[[illustration: …]]`, quiz tags too. Strict gate 0, fair
> quizzes, 0 warnings, 830 tests. ⚠️ Ron: hand-test round 3.6.1 (`manual-test\Statistle.exe`); the msixupload waits for his review (plan
> "3.6.1 on Learning Core 3.6.6"; U.3 asks whether to move to the core's view).
> **4.0.0 on Learning Core 4.0.4 (2026-12-31, branch `core-4`; replaces 3.6.1):** the core's lesson, quiz and Glossary in the Course; Next and
> Previous go through everything (`CoursePage.Stops.cs`); Exercise before Laboratory; **every module has the v4 writing** (Ron approved Module 1's,
> 2026-12-31). The whole book has had the accuracy audit (plan X.11–X.12). `Centre` in a task's `result` is the calculator's name for a value: never
> respell it. Package and submission: `resources/STORE-SUBMISSION.md`.

**Statistle** — a Windows 10/11 desktop app that calculates the statistics of Ron's course
EGN3443 *Probability and Statistics for Engineers* (`github.com/reaglin/egn3443`), explains
every input and result for the student, and writes the **Python and R** that reproduce the data
and the analysis. WPF on .NET 10, free on the Microsoft Store. Started 2026-09-08 from a copy of
SMADA's core (`..\SMADA10`).

**Status: phases 0–5 built (except 5.4, the Store), 2026-09-08** — every rail item has an Instructions tab (`Core/Instructions/GuideCatalog.cs` holds the hand-written guide per item; the rest of the page is generated from the metadata, and `InstructionsTests` fails for an analysis without a guide). Descriptive statistics, the Code tab, the Module
3–6 analyses (Probability rules, Discrete distribution, Continuous distribution, Sampling
distribution), the Module 7–10 analyses (Confidence interval, Sample size, One-sample test,
Two-sample test — with Shapiro–Wilk, Levene, Mann–Whitney and Wilcoxon written in Core to
match scipy) the Module 11–13 regressions (Simple linear regression with transformations,
Multiple regression with forward/backward selection and k-fold CV, both over one OLS engine
`Methods/Regression/LinearModel.cs` on MathNet), and the Module 14 ANOVAs (One-way with Tukey
HSD, Bartlett, Levene, Kruskal–Wallis and power; Two-way for balanced designs) over
`Methods/Inference/Anova.cs` and a `StudentizedRange` written to match R's ptukey. 325 tests
green; the Python cross-check runs 68 configurations (needs numpy, scipy ≥ 1.11, statsmodels).
No GitHub remote yet.

**Store submission prepared 2026-09-09** (task 5.4): identity `DeanEaglin.statistle`, version 1.0.0, a live privacy page, the full listing copy, and a PFN-verified `.msixupload`. Everything Partner Center asks for is in `resources/` — start with `resources/STORE-SUBMISSION.md`. `packaging/` gained `make-store-assets.ps1` (all icons, tiles and listing images from `resources/images/Statistle_logo2048x2048.jpg`), `make-msixupload.ps1` and `run-wack.ps1`, all ported from SMADA. WACK passes (23/24; the one FAIL is the optional "Blocked executables", which SMADA also passed overall with). Left to do: capture the screenshots and submit.

### Read these first

| File | What it is |
|---|---|
| `docs/DEVELOPMENT-PLAN.md` | **The work breakdown** — numbered tasks per phase in course order, with acceptance criteria. Start here. |
| `docs/PLAN.md` | The strategy — what the student does, the module-to-analysis map, settled decisions, architecture. |
| `docs/METHODS-AND-SOURCES.md` | The register: every statistic, its formula, its source, the Python and R that reproduce it, the case that holds it. An analysis is not done until its rows are complete. |

## Solution structure

```
Statistle.sln
├── src/Statistle.Core/     net10.0. Never references a UI assembly (ArchitectureTests).
│   Persistence/   StatistleObject (reflection XML + change notification), StatistlePropertyAttribute
│                  (Label, ReportLabel, Decimals, Unit=ValueKind, Role, Min, Max, Help…), [StatistleHelp],
│                  DataSeries, ColumnTable (the data table's columns as text; ITextPersisted), TableImport,
│                  EnumLabel, IHasChoices, ILinksTo, IReportsProblem, LoadDiagnostics
│   Domain/        DataTable (the one artifact; also an ICodeSource) + DataSources (column pick-lists)
│   Document/      StatistleDocument (.statistle zip: project.xml, tables/, analyses/), StatistlePaths
│   Methods/       ICalculationMethod, MethodCatalog, MethodScope, IChoosesMethod;
│                  Descriptive/SummaryStatistics (Module 2); Distributions/DiscreteModels,
│                  ContinuousModels (over MathNet.Numerics); Inference/Inference.cs (Intervals,
│                  HypothesisTests, power) and Nonparametric.cs (rank tests, Shapiro–Wilk AS R94,
│                  Levene) — verified against M&R examples and scipy; Statistics/ (Regression)
│   Code/          CodeLanguage, ICodeSource, CodeText (identifiers, numbers, vectors, prints, imports),
│                  ScriptBuilder (one script in either language: Assign/Print/Either)
│   Analyses/      Analysis (base), AnalysisCatalog, DescriptiveStatistics, ProbabilityRules,
│                  DiscreteDistribution, ContinuousDistribution, SamplingDistribution,
│                  ConfidenceInterval, SampleSize, OneSampleTest, TwoSampleTest, SimpleRegression
│                  — each family/kind is a method class declaring its parameters; a DataSource
│                  (summary entered / data columns) method Generates + locks the summaries
│   Plotting/      IPlotSurface (PlotSpec, Line/Marker/Bar/Polygon series), IHasFigures,
│                  DescriptiveFigures (histogram + normal curve, box plot), DistributionFigures
│                  (PMF/CDF, density with shaded area, population vs sampling curves),
│                  InferenceFigures (interval bar, reference distribution with rejection region
│                  and observed statistic, two box plots), RegressionFigure
│   Reporting/     Report (+ Appendices), text/HTML/PDF writers, CsvExport
│   Units/         ValueKind (None, Percent, Probability, Count) — no conversions, labels only
├── src/Statistle.App/      net10.0-windows, WPF. Rail | tree | Properties / Report / Plots / Code
│   MainWindow     generic editor with the help panel (75/25), ResultsBeside two-column layout
│   ViewModels/    WorkspaceViewModel (incl. the Code tab: IsPython/IsR, CodeText, Copy, Save as),
│                  PropertyRow, RelayCommand, RowTemplateSelector, converters
│   Plotting/      ScottPlotSurface (all ScottPlot types), FigurePanel, ScottPlotFigureRenderer
│   Reporting/     ReportDocumentBuilder (flow document, code appendices in Consolas)
│   Views/         ImportDialog
├── tests/Statistle.Tests/  xUnit: framework, DataTable/ColumnTable, SummaryStatistics (Excel's
│                  documented SKEW/KURT example, R fivenum/quantile), StatisticsEngine (invariants),
│                  CodeGeneration (labels match, table variables, report appendices, Python cross-check
│                  when numpy+scipy are present), Harness/ (Invariants, Snapshot, WorkedCases)
├── samples/       demo-statistics.statistle — built by `Core/Document/SampleProjects.cs` (written here by
│                  `Statistle.exe --write-samples samples`; installed into Documents\Statistle on first run)
├── packaging/     AppxManifest.xml, pack.ps1, Assets (placeholder tiles) — the MSIX for the Store;
│                  make-tester-package.ps1 (zip) and make-installer.ps1 + installer/Statistle.iss
│                  (Inno Setup, per-user) for local testers; tester/README.txt goes in both
└── manual-test/   Statistle.exe, the hand-test build (gitignored)
```

## Build, test, run

```powershell
dotnet build Statistle.sln
dotnet test Statistle.sln
dotnet run --project src/Statistle.App
./packaging/pack.ps1                       # signed dev MSIX in artifacts/
./packaging/make-tester-package.ps1        # artifacts/Statistle-<version>-win-x64.zip for testers
./packaging/make-installer.ps1             # artifacts/Statistle-<version>-setup.exe (Inno Setup 6 required)
```

Hand-test build (framework-dependent; the machine has the .NET 10 runtime):

```powershell
dotnet publish src/Statistle.App/Statistle.App.csproj -c Release -r win-x64 `
    --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o manual-test
Move-Item manual-test/Statistle.App.exe manual-test/Statistle.exe -Force
```

The Python cross-check test (`CodeGenerationTests`) runs the generated script with `python`
if `import numpy, scipy` succeeds, and does nothing otherwise. The system Python here has
neither; a scratch venv was used to run it by hand.

## The ideas that carry the design

1. **Declare it on the property, never in a form.** `[StatistleProperty(Label, ReportLabel,
   Decimals, Unit, Role, Min, Max, Help)]` gives a property its editor row, its help-panel text,
   persistence, a report line and CSV. `[StatistleHelp]` on the class is the item's overview.
   Every property and class must have help — `LabelAndHelpTests` fails otherwise. Write it for
   an engineering student: what it is, when to use it, typical values, the Python/R that gives it.
2. **An analysis is a class; a method is a class.** Derive from `Analysis` and it is in the rail
   (`AnalysisCatalog`, by reflection). `CalculationMethod<T>` declares `Inputs`/`Outputs`
   (`nameof`), a `Citation`, `IsApplicableTo`; `MethodScope` shows only the fields in force;
   `MethodContract.Verify` checks the declarations. The report cites the active methods.
3. **One data artifact.** `DataTable` = named, ragged columns (`ColumnTable`). An analysis
   picks a column by a stored reference `"{tableId}␟{column}"` (`DataSources`), copies it into
   its own `DataSeries` (locked, with an Edit… link) via a method that `Generates` the series.
4. **The code is generated from the class that computed the numbers.** `ICodeSource.Code(language)`
   on the analysis prints every result under the **property's Label**, in the app's order, using
   the course's libraries (numpy, scipy.stats; base R without packages). `CodeGenerationTests`
   asserts every output label appears in both scripts; the Python cross-check asserts the
   printed numbers match the app to the displayed decimals. Explicit about conventions:
   `ddof=1`, `bias=False`, quantile type 7, `fivenum`.
5. **Blank is NaN.** A statistic that needs more values than it has is NaN, shown as "—", never
   0 and never an exception. `IReportsProblem.Problem` explains anything that stops a
   calculation.
6. **Verified, not compared.** Invariants (`Harness/Invariants`), worked cases from the course's
   sample problems and Montgomery & Runger, snapshots reviewed once, plus the Python cross-check.
   Published values beat re-derived ones: Excel's SKEW/KURT example, R's `fivenum`/`quantile`.

## Conventions

- `Directory.Build.props`: one version property (`StatistleVersion`), nullable, implicit usings,
  **TreatWarningsAsErrors** (xUnit analyzers included — use `Assert.Single(list, predicate)`).
- Third-party packages must be MIT/BSD/Apache: ScottPlot, PDFsharp, MathNet.Numerics (MIT;
  distributions now, linear algebra for multiple regression later). Parameterisations follow
  the course and R (rate for the exponential, meanlog/sdlog); the generated Python states
  scipy's (scale = 1/λ, s = σ with scale = e^μ) in a comment.
- Result labels must not contain ": " — the Python cross-check parses "Label: value".
- Core never references a UI assembly; all ScottPlot types stay in `ScottPlotSurface.cs`.
- Editor conventions from SMADA: aligned three-column grid, series one value per line, tables
  header + rows, red box on a bad paste keeps the old data, ranges under labels, click-to-select.
- UI capture for checking a build: never a full-screen grab or real input — see the memory note
  on PrintWindow + UI Automation (`winapi.ps1` pattern from the SMADA sessions).
- Hand-test at the end of every phase; samples under `samples\`, written by `--write-samples`.

## Sibling repos worth knowing

- `..\SMADA10` — the origin of the core, shell, harness and packaging scripts; its `CLAUDE.md`
  describes the same architecture in hydrology terms. Fixes to the shared framework should be
  considered for both, by hand — the copies are not linked.
- `..\EasyPeasyRetirement` — the other SMADA-core copy (finance), with `MoneyFormat` where this
  repo has `ValueKind`.
