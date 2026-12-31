---
id: st.m15.nonlinear
title: Nonlinear regression
minutes: 55
objectives: [st.m15.o2]
builds-on: st.m15.polynomial
example: st.m15.nonlinear.eg
exercise: st.m15.nonlinear.ex
reference: [nonlinear-regression]
terms: [Least squares, Standard error, Nonlinear regression]
---

# Nonlinear regression

Some curves come from the physics or chemistry of the process, and their parameters mean something. Oxygen demand in a water sample rises toward a limit, the **ultimate BOD**, at a **rate** set by the bacteria. A hot part cools toward the **room temperature**. Strength gain levels off at a final strength. For such curves the engineer wants the limit, the rate or the half-way point themselves, with their uncertainty, and a polynomial does not give them.

## What makes a model nonlinear

A model is **nonlinear** when its parameters do not enter it as plain multipliers of known columns. In

y = a·(1 − e^(−b·x)),

the parameter b sits inside the exponential, and no choice of columns turns the model into b₀ + b₁x₁ + …. (A polynomial is linear in its b's; this is not.) Common engineering forms, all in the Workbench's **Nonlinear regression**:

| Model | Equation | Where it is used |
|---|---|---|
| Exponential | y = a·e^(b·x) | growth (b > 0), decay (b < 0) |
| Rise to a limit | y = a·(1 − e^(−b·x)) | BOD, a charging capacitor, first-order uptake |
| Decay to a floor | y = c + a·e^(−b·x) | cooling (Newton's law), settling, drawdown recovery |
| Power | y = a·x^b | scaling laws, tool life, fatigue |
| Saturation | y = a·x/(b + x) | enzymes (Michaelis–Menten), adsorption, server load |
| Logistic | y = a/(1 + e^(−b·(x − c))) | adoption, growth with a ceiling |

## Fitting by least squares: a search

The criterion is the same as before: choose the parameters θ that make SS_E(θ) = Σ(yᵢ − f(xᵢ; θ))² as small as possible. But there is no formula for the minimum. The program **searches** for it: from a starting θ it linearizes the curve around the current values, solves a small least-squares problem for a step, and repeats until SS_E stops falling. The method is Levenberg–Marquardt (Marquardt, 1963), the one behind scipy's `curve_fit`; R's `nls` uses the closely related Gauss–Newton method (Bates and Watts, 1988, Chapter 2).

The search needs a **start**. The Workbench works one out from a straight-line fit to a linearized form of the model (ln y on x for an exponential, 1/y on 1/x for the saturation curve), or you type your own. A sensible start matters: from a poor one the search can wander or stop at the wrong place. Two habits catch that: plot the fitted curve over the data, and fit again from a different start to see that the answer is the same.

## Standard errors and intervals

At the minimum, the curve is close to its own linearization, and the standard errors come from it:

SE(θⱼ) = √( σ̂² [(JᵀJ)⁻¹]ⱼⱼ ),  σ̂² = SS_E/(n − p),

where J is the matrix of the curve's derivatives with respect to the parameters at the fit, and p the number of parameters. Each parameter has t = θⱼ/SE on n − p degrees of freedom and an interval θⱼ ± t·SE. These are **large-sample** (asymptotic) results: good when the curve is close to linear over the region the data pin down, rougher with few points or a parameter the data barely reach (Bates and Watts, 1988, §2.3). They are what `curve_fit` and `summary(nls)` report.

## The Example: biochemical oxygen demand

A river sample incubated for 1 to 14 days.

[[data: st.m15.nonlinear.eg]]

[[results: st.m15.nonlinear.eg]]

The fitted curve is

BOD = 29.11·(1 − e^(−0.2690·x)).

- The **ultimate BOD** a = **29.11 mg/L** (SE 0.12; 95 % interval 28.81 to 29.40): the oxygen the sample would use in the end.
- The **rate** b = **0.2690 per day** (SE 0.0028): 63 % of the ultimate demand (1 − e⁻¹) is used by x = 1/b = 3.7 days.
- The standard five-day BOD, the curve at x₀ = 5, is **21.52 mg/L**.
- σ̂ = 0.13 mg/L, and the residuals against x show no pattern.

[[figure: st.m15.nonlinear.eg 1]]

[[see-example: 1]]

## Why not linearize?

Before computers, curves were fitted by transforming them into lines: ln y = ln a + b·x for an exponential, for example, then a straight line through (x, ln y). That fit minimizes the squared errors **of ln y**, not of y, so it weights the points differently (small y's count more) and gives different parameters. If the scatter around the curve is about the same size everywhere, nonlinear least squares on y is the right fit, and the linearized one is only a good **start**. If the scatter grows in proportion to y, the log fit is the better one: the residual plot tells you which (Bates and Watts, 1988, Chapters 1–2).

## In Python and R

```python
import numpy as np
from scipy.optimize import curve_fit
day = np.array([1, 2, 3, 4, 5, 7, 10, 14])
bod = np.array([6.9, 12.1, 16.3, 19.2, 21.4, 24.6, 27.0, 28.6])
f = lambda x, a, b: a * (1 - np.exp(-b * x))
est, cov = curve_fit(f, day, bod, p0=[30, 0.3])   # a start read from the plot
print(est, np.sqrt(np.diag(cov)))   # a 29.105, b 0.26903; SE 0.1211, 0.002796
print(f(5, *est))                   # 21.52, the five-day BOD
```

```r
day <- c(1, 2, 3, 4, 5, 7, 10, 14)
bod <- c(6.9, 12.1, 16.3, 19.2, 21.4, 24.6, 27.0, 28.6)
fit <- nls(bod ~ a * (1 - exp(-b * day)), start = list(a = 30, b = 0.3))
summary(fit)                        # a 29.105 (0.1211), b 0.26903 (0.002796)
predict(fit, data.frame(day = 5))   # 21.52
```

The program's own code for the Example, with every result printed:

[[code: st.m15.nonlinear.eg]]

## Common mistakes

- **Starting the search far from the answer** and trusting what comes back. Plot the curve; try a second start.
- **Choosing a model by its R².** For a curve, R² is only a description. Compare σ̂ and look at the residual plot (item 15.4).
- **Reading the back-transformed log fit as the least-squares fit.** It is a different fit; use it to start the search.
- **Extrapolating the curve** beyond the data: the model's shape, not the data, decides what it says there.

## What to do next

On the **Exercise** tab, fit Newton's law of cooling to a casting and find the room temperature it cools toward.

[[example: BOD: the model and where the search starts]]

This is the Learn page's Example: BOD = 29.11·(1 − e^(−0.2690·x)), σ̂ = **0.13 mg/L**, the search started at a = 34.3, b = 0.151 from the linearized fit.

1. **Start somewhere else**: type 50 in Start for a and 1 in Start for b. The search takes other steps and settles on the same a = **29.105** and b = **0.2690**: the least-squares answer does not depend on the start, as long as the search reaches it.
2. **Try the wrong shape**: clear the two starts (leave them blank) and set the Model to *Exponential*. The curve y = a·e^(b·x) bends upward, the data bend down, and σ̂ jumps to **4.24 mg/L**; the residuals against x form an arch.
3. **Try the saturation curve**: σ̂ is **0.56 mg/L**, much better than the exponential but four times the rise to a limit's; its limit a = 37.5 mg/L is far above the data, because a saturation curve approaches its limit slowly. Two models that both "fit" can disagree about the parameter you care about.

[[try: st.m15.nonlinear.try Form StartA StartB | Equation A B ResidualSe Search figure=1]]
