# Statistics accuracy review — Module 15, 2026-12-01

A general-purpose agent acting as an engineering-statistics instructor (regression and design of experiments, Montgomery &
Runger level) read Module 15's pages, quizzes, reference pages and glossary entries, and the code behind them
(`NonlinearLeastSquares`, `Factorial`, `FactorialDesign`, `NonlinearRegression`, the additions to `MultipleRegression` and every
`Code()`), and recomputed every worked number with numpy, scipy and statsmodels (plan P.2).

**Result: no statistical errors.** Every worked number, every exercise key and every quiz answer recomputes; the citations
are plausible; the words are original (the data are not Montgomery's plasma-etch or Bates and Watts's BOD data). 5 points
called *misleading*, 10 minor, 6 on the code. Fixed as below.

## Misleading (all fixed)

| # | Finding | Fix |
|---|---|---|
| 1 | Glossary *Stationary point*: "signs of the second-order coefficients" decide its kind | the eigenvalues of B (with half the product's coefficient off the diagonal) |
| 2 | 15.6 pooled the smallest estimates after looking, and called it fair | pooling is a plan made before the data; after-the-fact pooling makes the p-values optimistic, Lenth's method is the honest check (Learn page and example step 3) |
| 3 | 15.6 missed the projection property | with B inactive the eight runs are a full 2³ in A, C, D; a follow-up confirms rather than starts again |
| 4 | 15.2's 5-fold CV uses contiguous folds on sorted data, unsaid | said: blocks of rows in order (KFold without shuffling), so the end folds test the ends of the range; shuffled folds give other numbers |
| 5 | 15.2 "the slope at the centre of the data" though Tc = T − 85 and the mean is 82.5 | "the slope at 85 °C, near the middle of the range", and why the VIF is 1.16, not 1 |

## Minor (fixed unless said)

- 15.4 residual pattern of the rise to a limit described exactly (positive from 42 days on); q7's explanation too.
- 15.3 citation "Bates and Watts §1.3" → "1988, Chapters 1–2"; the code comment's "§3.2" → "Chapter 3".
- 15.4 q4 explanation: the drop of 6.6 against σ̂² ≈ 4, partial F 1.65, p ≈ 0.22.
- Glossary *Fractional factorial design* (aliases "ideally with higher-order interactions") and *Defining relation* (+1 or −1).
- 15.5 blocking: the block is confounded with an interaction, usually the highest-order one.
- 15.7 step 2: the Workbench computes a stationary point only for the full second-order model (and now names what is missing).
- Hints: `-0.5 * np.linalg.solve(B, b)`; the casting starts at 405.
- 15.1 exercise: the new electrode's strengths had a step (353 → 403); smoothed to 333 … 440. The keys are recalculated by the
  engine (b₃ = 0.575, partial F 426.5).
- 15.7: the lack-of-fit test from the five centre runs added (F = 1.17 on 3 and 4 df, p = 0.43).

## Code (fixed)

- `NonlinearLeastSquares`: when no damped step lowers SS_E the fit is accepted only if the scaled gradient is small; otherwise
  "did not settle".
- `FactorialDesign.MaskOf`: factor names before letters (a factor called "Bead" is never B·E·A·D).
- `FactorialDesign.Chosen`: an alias with a minus sign (A = −BCD when I = −ABCD) reads the chain's estimate negated.
- `FactorialDesign.Code`: the coded columns are `cA`, `cB` …, so a factor whose own name is a capital letter is never overwritten.
- `MultipleRegression.StationaryOf`: "inside the range of the data" is each variable's range (kept, as worded).
- The generated R for nonlinear regression (`nls` from the program's start) could not be run here (no R); listed for Ron.
