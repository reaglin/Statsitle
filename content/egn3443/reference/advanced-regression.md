---
title: Interactions, indicators, polynomials and the partial F-test
---

# Interactions, indicators, polynomials and the partial F-test

**Indicator variable:** a 0/1 column for a two-category factor. A factor with c categories needs c − 1 indicators; the category with all 0's is the reference. In ŷ = b₀ + b₁x + b₂·I, b₂ is the difference between the categories at the same x.

**Interaction term:** the product of two columns. In ŷ = b₀ + b₁x₁ + b₂x₂ + b₃x₁x₂ the slope of x₁ is b₁ + b₃x₂. With an indicator I: the line for I = 0 is b₀ + b₁x, for I = 1 it is (b₀ + b₂) + (b₁ + b₃)x. Keep the parts of a product in the model (hierarchy).

**Polynomial:** ŷ = b₀ + b₁x + b₂x² (+ b₃x³ …), fitted by ordinary least squares (linear in the b's). The slope at x is b₁ + 2b₂x; the stationary point is x_s = −b₁/(2b₂), a maximum if b₂ < 0 and a minimum if b₂ > 0. Centering (x − x̄) removes most of the correlation between x and x² without changing the fit.

**Partial (extra-sum-of-squares) F-test** of q terms:

F = [(SS_E(reduced) − SS_E(full))/q] / MS_E(full), on q and n − p degrees of freedom,

p the number of coefficients of the full model. With q = 1 it equals t² of that term.

**Comparing models of the same y:** adequacy first (residual plots); then the partial F-test (nested models), adjusted R² (linear models), σ̂ = √(SS_E/(n − p)) (any models), the cross-validated error (any models). Prefer the simplest adequate model.

## In the Workbench

**Multiple regression**: Predictor columns *x, x^2, z, x\*z* builds the terms; **Terms to test together** runs the partial F-test; a full second-order model gives the stationary point.

## Python and R

| | Python (statsmodels) | R |
|---|---|---|
| Interaction and its parts | `smf.ols('y ~ x * z', d)` | `lm(y ~ x * z)` |
| The product alone | `x:z` | `x:z` |
| A squared term | `I(x**2)` | `I(x^2)` |
| Partial F-test | `full.compare_f_test(reduced)` | `anova(reduced, full)` |
| A polynomial's coefficients | `np.polyfit(x, y, 2)` | `lm(y ~ poly(x, 2, raw = TRUE))` |

## Read more

- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapter 12 (polynomial regression, indicator variables, tests on subsets of coefficients).
- NIST/SEMATECH *e-Handbook of Statistical Methods*, §4.4 (data analysis for process modeling): https://www.itl.nist.gov/div898/handbook/pmd/section4/pmd4.htm
- OpenIntro Statistics (free, CC BY-SA), Chapter 9, multiple regression: https://www.openintro.org/book/os/
