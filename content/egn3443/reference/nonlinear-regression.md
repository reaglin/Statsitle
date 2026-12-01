---
title: Nonlinear regression
---

# Nonlinear regression

**Model:** y = f(x; θ) + ε, with the parameters θ entering f nonlinearly (not as multipliers of known columns).

| Model | f(x; θ) | Parameters |
|---|---|---|
| Exponential | a·e^(b·x) | a level at x = 0; b rate (growth > 0, decay < 0) |
| Rise to a limit | a·(1 − e^(−b·x)) | a limit; b rate (63 % of a at x = 1/b) |
| Decay to a floor | c + a·e^(−b·x) | c floor; a starting excess; b rate |
| Power | a·x^b | a scale; b exponent (x > 0) |
| Saturation (Michaelis–Menten) | a·x/(b + x) | a limit; b the x at a/2 |
| Logistic | a/(1 + e^(−b·(x − c))) | a ceiling; b steepness; c mid-point |

**Nonlinear least squares:** minimise SS_E(θ) = Σ(yᵢ − f(xᵢ; θ))² by a search from a start. Levenberg–Marquardt step: (JᵀJ + λ·diag(JᵀJ))δ = Jᵀr, J the n × p matrix ∂f/∂θ, r the residuals.

**Inference (large-sample):** σ̂² = SS_E/(n − p); SE(θⱼ) = √(σ̂²[(JᵀJ)⁻¹]ⱼⱼ) at the fit; t = θⱼ/SE on n − p degrees of freedom; interval θⱼ ± t(α/2, n − p)·SE.

**Starts:** from a linearized form (ln y on x for the exponential, ln y on ln x for the power curve, 1/y on 1/x for the saturation curve) or read from a plot. Fit from two starts: the same answer is a good sign.

**Checks:** the fitted curve over the data; residuals against x with no pattern; σ̂ to compare models of the same y. R² = 1 − SS_E/SS_T is a description only.

## In the Workbench

**Nonlinear regression**: the (x, y) pairs or two columns, the Model, optional starts, Predict at x₀.

## Python and R

| | Python | R |
|---|---|---|
| Fit | `est, cov = scipy.optimize.curve_fit(f, x, y, p0=start)` | `fit <- nls(y ~ a * (1 - exp(-b * x)), start = list(a = …, b = …))` |
| Standard errors | `np.sqrt(np.diag(cov))` | `summary(fit)$coefficients`, `sqrt(diag(vcov(fit)))` |
| Prediction | `f(x0, *est)` | `predict(fit, data.frame(x = x0))` |

## Read more

- Bates, D. M. and Watts, D. G., *Nonlinear Regression Analysis and Its Applications*, Wiley, 1988, Chapters 1–3.
- NIST/SEMATECH *e-Handbook of Statistical Methods*, §4.1.4.2 (nonlinear least squares regression): https://www.itl.nist.gov/div898/handbook/pmd/section1/pmd142.htm
- NIST Statistical Reference Datasets, nonlinear regression (certified values the program is tested against): https://www.itl.nist.gov/div898/strd/nls/nls_main.shtml
