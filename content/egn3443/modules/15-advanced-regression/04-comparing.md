---
id: st.m15.comparing
title: Checking and comparing models
minutes: 40
objectives: [st.m15.o3]
builds-on: st.m15.nonlinear
example: st.m15.comparing.eg
quiz: quizzes/m15-comparing.json
reference: [advanced-regression, nonlinear-regression]
terms: [Residual]
---

# Checking and comparing models

Items 15.1 to 15.3 gave many ways to fit the same data: more terms, a polynomial, a curve with a physical shape. Every fit returns numbers, and every fit gives some R². This item is about the two questions that decide which numbers to believe: is the model **adequate** (does it describe the data, with nothing systematic left over)? And of the adequate models, which is the **simplest**?

## Is it adequate? Read the residuals

Module 13 checked a straight line by its residuals; the same checks apply to every model in this module, and they come first.

- **Residuals against x (or against the fitted values)** should be a patternless band around zero. An **arch or a U** says the model's shape is wrong: a straight line through a curve, or a curve that levels off too early or too late. A **run** of residuals of one sign along x says the same.
- A **funnel** (the spread growing with the fitted value) says the error is not constant: a model on ln y may suit better, or the points need different weights.
- The **normal Q–Q plot** and the Shapiro–Wilk test check the normality that the t-tests and intervals rest on.
- A point with a large residual or a large influence (Cook's distance) deserves a look before it steers the fit.

An inadequate model's standard errors, p-values and predictions are not worth reading, however good its R².

## Which is simplest? Compare on the same footing

Only models of the **same response**, fitted to the **same data**, can be compared. Then:

| Tool | Use it for | Rule |
|---|---|---|
| Partial F-test (item 15.1) | **nested** models: one is the other with terms removed | keep the extra terms only if their partial F is significant |
| Adjusted R² | linear models with different numbers of terms | larger is better; it falls when a term adds too little |
| Residual standard error σ̂ | any two models of the same y, nested or not, linear or nonlinear | smaller is better, other things equal; it already charges for each parameter (n − p) |
| Cross-validated error (item 13.4) | any models | smaller is better; the honest measure of prediction on new data |

R² itself never compares models with different numbers of terms (it never falls when terms are added), and for a nonlinear model it is a description, not a test.

Among models that are adequate and about equally good, prefer the **simplest**, and the one whose form makes engineering sense: a curve that levels off where the physics says it must, parameters that have a meaning and a sign you can explain. This is the principle of **parsimony**.

## The Example: concrete strength gain

Cylinders of one concrete mix crushed at ages from 1 to 90 days. Strength rises fast and then levels off, and three curves of item 15.3 each have two parameters, so σ̂ compares them fairly:

| Model | σ̂ (MPa) | Residuals against age |
|---|---|---|
| Rise to a limit, a·(1 − e^(−b·x)) | 2.31 | positive at 1–3 days and from 42 days on, negative at 7–28 days: a pattern |
| Power, a·x^b | 3.63 | negative at both ends, positive in the middle: an arch |
| Saturation, a·x/(b + x) | **0.95** | no pattern |

The saturation curve is the adequate one. Its parameters: the strength the mix levels toward, a = **41.96 MPa**, and the age at which it has half of that, b = **4.72 days**. At 28 days it predicts **35.9 MPa**, 86 % of a.

[[results: st.m15.comparing.eg]]

[[figure: st.m15.comparing.eg 2]]

[[see-example: 1]]

## Extrapolation and the final check

Two models can fit the same data equally well and disagree beyond it. The rise to a limit and the saturation curve both level off, but at different rates, and their predictions for a year-old cylinder differ. No residual plot can choose between them where there are no data: only more data there, or knowledge of the material, can. State the range of x over which a model was checked, and predict inside it.

## In Python and R

```python
import numpy as np
from scipy.optimize import curve_fit
age = np.array([1, 3, 7, 14, 21, 28, 42, 56, 90])
mpa = np.array([8.7, 16.7, 23.5, 31.9, 34.4, 35.2, 38.5, 38.2, 40.3])
models = {'rise': (lambda x, a, b: a * (1 - np.exp(-b * x)), [40, 0.2]),
          'power': (lambda x, a, b: a * x**b, [10, 0.3]),
          'saturation': (lambda x, a, b: a * x / (b + x), [45, 5])}
for name, (f, p0) in models.items():
    est, _ = curve_fit(f, age, mpa, p0=p0)
    resid = mpa - f(age, *est)
    print(name, np.sqrt(np.sum(resid**2) / (len(age) - 2)))   # 2.31, 3.63, 0.95
```

```r
age <- c(1, 3, 7, 14, 21, 28, 42, 56, 90)
mpa <- c(8.7, 16.7, 23.5, 31.9, 34.4, 35.2, 38.5, 38.2, 40.3)
sat <- nls(mpa ~ a * age / (b + age), start = list(a = 45, b = 5))
summary(sat)$sigma                       # 0.948
plot(age, residuals(sat)); abline(h = 0) # no pattern
```

The program's own code for the Example, with every result printed:

[[code: st.m15.comparing.eg]]

## Common mistakes

- **Choosing the model with the highest R²**, especially between models with different numbers of terms, or nonlinear ones.
- **Comparing σ̂ or R² of a model for y with one for ln y.** They are on different scales; compare models of the same response.
- **Skipping the residual plot** because the numbers look good.
- **Adding terms until nothing is left in the residuals**, including the noise. Check the cross-validated error.

## What to do next

The **Exercise** tab has questions on reading residuals and choosing among models.

[[example: Concrete strength gain: which curve?]]

The concrete of the Learn page, fitted with the rise to a limit: σ̂ = **2.31 MPa**, and in the residuals against age a pattern (two positive at the start, four negative at 7–28 days, positive from 42 days on).

1. **Set the Model to Power.** σ̂ grows to **3.63 MPa** and the residuals arch: the power curve keeps rising where the concrete has levelled off.
2. **Set it to Saturation.** σ̂ falls to **0.95 MPa**, the residuals scatter with no pattern, and Shapiro–Wilk's p is 0.74. This is the model of the worked example.
3. **Set it to Logistic.** It has a third parameter, but σ̂ is **2.15 MPa**, more than twice the saturation curve's, and its SS_E is larger too (27.8 against 6.3 MPa²). The S-curve's shape does not suit strength that rises fastest at the start, and the extra parameter cannot hide it.
4. **Set it to Exponential.** σ̂ is **8.27 MPa**: a curve that bends upward cannot follow one that levels off.

[[try: st.m15.comparing.try Form | Equation ResidualSe RSquared ShapiroP figure=2]]
