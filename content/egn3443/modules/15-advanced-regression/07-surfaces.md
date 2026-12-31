---
id: st.m15.surfaces
title: Response surfaces
minutes: 50
objectives: [st.m15.o5]
builds-on: st.m15.fractional
example: st.m15.surface.eg
exercise: st.m15.surface.ex
reference: [response-surfaces]
terms: [Response surface, Stationary point, Central composite design]
---

# Response surfaces

A factorial design tells you which factors matter and which way to move them. Once the important factors are known and the process is near its best, the question changes: **where exactly is the best**? Two levels per factor only see straight lines between them, and a peak needs curvature. **Response surface methodology** (RSM) fits a curved model in the important factors and finds its optimum (Montgomery and Runger, Chapter 14; Montgomery, *Design and Analysis of Experiments*, Chapter 11).

## The second-order model

In two factors, coded x₁ and x₂, the **second-order model** is

ŷ = b₀ + b₁x₁ + b₂x₂ + b₁₁x₁² + b₂₂x₂² + b₁₂x₁x₂.

It is a multiple regression (item 15.2: linear in the b's) with five terms: the two factors, their squares and their product. In the Workbench, Predictor columns *x1, x2, x1^2, x2^2, x1\*x2*. Its surface can be a hill (a maximum), a bowl (a minimum), or a saddle.

The factors are usually **coded**: x = (setting − center)/half-range, so the design runs from about −1.4 to +1.4. Coding puts every factor on the same scale, makes the coefficients comparable, and keeps the squared terms from being nearly collinear with the linear ones (item 15.2).

## The central composite design

The second-order model needs at least three levels of each factor. The usual design is the **central composite design (CCD)**:

- a **2^k factorial** at ±1 (the corners), for the linear and interaction terms;
- **2k axial runs** at ±α on each axis, the others at 0, for the squared terms (α = √2 = 1.414 for two factors makes the design rotatable: equally precise in every direction from the center);
- several **center runs** at 0, for the curvature and a measure of pure error.

For two factors: 4 + 4 + 5 = 13 runs.

## The stationary point

Write the linear coefficients as a vector and the second-order ones as a symmetric matrix:

b = (b₁, b₂),  B = [ b₁₁  b₁₂/2 ; b₁₂/2  b₂₂ ].

Note the **half** on the product's coefficient. The surface is flat (every slope zero) at the **stationary point**

x_s = −½ B⁻¹ b   (when B has an inverse),

where the predicted response is ŷ_s = b₀ + ½ x_sᵀ b. What kind of point it is depends on the **eigenvalues** of B: all negative, a **maximum**; all positive, a **minimum**; mixed signs, a **saddle**, a maximum one way and a minimum another (Montgomery, *Design and Analysis of Experiments*, §11.3, the canonical analysis). If an eigenvalue is 0, B has no inverse, and the surface has either no stationary point or a whole line of them (a ridge). In one variable this is item 15.2's −b₁/(2b₂). A stationary point far outside the design region is an extrapolation: the surface there is a guess, and the next step is to run a new design near it.

## The Example: reaction yield around 180 °C and 45 minutes

A central composite design around the best conditions found so far, 180 °C and 45 min, with x1 = (Temperature − 180)/10 and x2 = (Time − 45)/10.

[[data: st.m15.surface.eg]]

[[results: st.m15.surface.eg]]

The fitted surface is

ŷ = 79.98 + 1.952x1 − 1.318x2 − 2.572x1² − 1.996x2² + 0.950x1x2,

with adjusted R² = 0.9852 and σ̂ = 0.38 %. The partial F for the three second-order terms together is **162.8** (p < 0.0001): the surface is curved, and a plane would not do.

By hand: b = (1.952, −1.318) and B = [−2.572, 0.475; 0.475, −1.996]. Solving gives x_s = (**0.333, −0.251**). The eigenvalues of B are −2.84 and −1.73, both negative: a **maximum**, inside the design. The predicted yield there is ŷ_s = 79.98 + ½(0.333 × 1.952 + (−0.251) × (−1.318)) = **80.47 %**.

With five center runs there is also a check of the model's form: the **lack-of-fit test** compares the residual scatter with the center runs' own (pure error). Here the pure-error SS is 0.528 on 4 degrees of freedom and the lack of fit 0.463 on 3, so F = 1.17 (p = 0.43): no sign that a second-order surface is too simple (Montgomery and Runger, Chapter 14).

In the real settings: Temperature = 180 + 10 × 0.333 = **183.3 °C**, Time = 45 + 10 × (−0.251) = **42.5 min**. A small change from the current conditions, worth a confirmation run.

[[figure: st.m15.surface.eg 1]]

[[see-example: 1]]

## Before the second-order model: the path of steepest ascent

When the current conditions are far from the optimum, a curved model wastes runs. RSM starts with a first-order model (a 2^k factorial, often with center points) and moves along the **path of steepest ascent**, in the direction of the coefficients (b₁, b₂), in steps, until the response stops improving. Only near the top is the second-order model fitted. Center points tell when that is: if the mean at the center differs from the mean of the factorial corners, the surface is curved there.

## In Python and R

```python
import numpy as np, pandas as pd
import statsmodels.formula.api as smf
r = 1.414
d = pd.DataFrame({'x1': [-1, 1, -1, 1, -r, r, 0, 0, 0, 0, 0, 0, 0],
                  'x2': [-1, -1, 1, 1, 0, 0, -r, r, 0, 0, 0, 0, 0],
                  'y': [75.5, 77.8, 71.3, 77.4, 72.2, 77.3, 78.0, 73.8, 79.5, 80.3, 80.1, 80.3, 79.7]})
fit = smf.ols('y ~ x1 + x2 + I(x1**2) + I(x2**2) + x1:x2', d).fit()
p = fit.params
b = np.array([p['x1'], p['x2']])
B = np.array([[p['I(x1 ** 2)'], p['x1:x2'] / 2], [p['x1:x2'] / 2, p['I(x2 ** 2)']]])
xs = -0.5 * np.linalg.solve(B, b)
print(xs, p['Intercept'] + 0.5 * xs @ b, np.linalg.eigvalsh(B))   # (0.333, -0.251), 80.47, both < 0
```

```r
r <- 1.414
x1 <- c(-1, 1, -1, 1, -r, r, 0, 0, 0, 0, 0, 0, 0)
x2 <- c(-1, -1, 1, 1, 0, 0, -r, r, 0, 0, 0, 0, 0)
y <- c(75.5, 77.8, 71.3, 77.4, 72.2, 77.3, 78.0, 73.8, 79.5, 80.3, 80.1, 80.3, 79.7)
fit <- lm(y ~ x1 + x2 + I(x1^2) + I(x2^2) + x1:x2)
p <- coef(fit)
b <- p[c("x1", "x2")]
B <- matrix(c(p["I(x1^2)"], p["x1:x2"] / 2, p["x1:x2"] / 2, p["I(x2^2)"]), 2)
xs <- -0.5 * solve(B, b); xs                       # 0.333, -0.251
eigen(B)$values                                    # both negative: a maximum
```

The program's own code for the Example, with every result printed:

[[code: st.m15.surface.eg]]

## Common mistakes

- **Forgetting the ½ on the product term** when building B.
- **Calling every stationary point an optimum.** Check the eigenvalues: it may be a minimum or a saddle.
- **Trusting a stationary point outside the design region.** Move the design there and run again.
- **Fitting the second-order model to a two-level design.** The squares need a third level. Center runs alone show only that the surface curves: they give the sum of the two squared terms, not each one. The axial runs separate them.

## What to do next

On the **Exercise** tab, find the best settings for a hydrogenation from a central composite design.

[[example: Reaction yield: first order or second order]]

The thirteen runs of the Learn page, fitted with the full second-order model: the maximum at x1 = **0.333**, x2 = **−0.251**, a predicted yield of **80.47 %**.

1. **Fit only the plane**: clear Terms to test together first (its terms are about to leave the model), then set Predictor columns to *x1, x2*. Adjusted R² falls from 0.985 to **0.26**, and no stationary point is given: a plane has no peak. The center runs (79.5 to 80.3 %) sit far above the plane's prediction, the sign of curvature.
2. **Leave out the interaction**: *x1, x2, x1^2, x2^2*. The Workbench computes a stationary point only for the full second-order model, so it says which term is missing.
3. **Put the full model back** (*x1, x2, x1^2, x2^2, x1\*x2*). Set Terms to test together to *x1\*x2*: partial F = **25.5**, so the product term belongs. Then set it to *x1^2, x2^2, x1\*x2*: partial F = **162.8**, the curvature is real.

[[try: st.m15.surface.try Predictors TermsToTest | Equation AdjustedRSquared PartialF StationaryPoint StationaryResponse StationaryNature figure=1]]
