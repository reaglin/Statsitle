---
id: st.m15.polynomial
title: Polynomial regression
minutes: 45
objectives: [st.m15.o2, st.m15.o3]
builds-on: st.m15.interactions
example: st.m15.polynomial.eg
exercise: st.m15.polynomial.ex
reference: [advanced-regression]
terms: [Cross-validation, Polynomial regression, Stationary point]
---

# Polynomial regression

Many responses rise and then fall, or fall and then rise. A reaction's yield climbs with temperature until side reactions take over. A vehicle's fuel use per kilometer is high at crawling speed (low gears) and at high speed (air drag), and lowest in between. A straight line cannot follow such a curve, and Module 13's transformations (logs, square roots) bend a line one way only. A **polynomial** in x can follow a peak or a valley:

ŷ = b₀ + b₁x + b₂x²   (quadratic), or ŷ = b₀ + b₁x + b₂x² + b₃x³   (cubic).

## Still linear regression

A polynomial is curved in x, but it is **linear in its coefficients**: x² is just another column, computed from x. So it is fitted by the same least squares as Module 12, with x and x² as two predictors, and everything from Modules 12 and 13 applies (the coefficient table, R², the F-test, the residual checks). That is the meaning of "linear" in linear regression: linear in the b's, not in x. In the Workbench, type the term *Temperature^2* in **Predictor columns**; Python's formula writes it `I(temp**2)` and R's `I(temp^2)`.

## Reading a quadratic

For ŷ = b₀ + b₁x + b₂x²:

- the **sign of b₂** says which way the curve bends: b₂ < 0 is a peak (a maximum), b₂ > 0 a valley (a minimum);
- the slope at x is b₁ + 2b₂x, so it changes with x. b₁ alone is the slope at x = 0, often far outside the data;
- the curve is flat where the slope is zero, at the **stationary point** x_s = −b₁/(2b₂), and the response there is ŷ(x_s).

Whether the curve is needed is a test of b₂. With one term the partial F of item 15.1 equals t² of b₂.

## The Example: yield against temperature

Ten batches of a reaction at temperatures from 60 to 105 °C.

[[data: st.m15.polynomial.eg]]

[[results: st.m15.polynomial.eg]]

The straight line Yield on Temperature has adjusted R² = 0.14 and a slope that is not significant (p = 0.15): read naively, temperature does not matter. The quadratic tells another story:

Yield = −167.04 + 6.0170·T − 0.034970·T²,

with adjusted R² = **0.9903** and σ̂ = 0.757 %. The partial F for T² is **704.1** (p < 0.0001): the curve is needed. Because b₂ < 0 the curve has a maximum, at

T_s = −b₁/(2b₂) = −6.0170 / (2 × (−0.034970)) = **86.0 °C**,

where the predicted yield is **91.8 %**. The Workbench gives both as the **Stationary point** and **Predicted response at the stationary point**, and says the point is a maximum inside the range of the data.

[[figure: st.m15.polynomial.eg 2]]

The residuals against fitted values show no pattern left. (With the straight line they form an arch, the sign of a curve the model has missed: try it on the Example tab.)

[[see-example: 1]]

## Centering: the same curve with a smaller VIF

T and T² over 60 to 105 °C are almost perfectly correlated, and the VIF of each is **171**. That does not harm the fitted curve or its predictions, but b₁ is then the slope at 0 °C, far outside the data, and its standard error is large (0.218). **Centering** cures this: fit on Tc = T − 85 and Tc² instead. The curve, R², σ̂ and predictions are identical; the VIFs fall to 1.16 (not quite 1, because the mean temperature is 82.5 °C, not 85); and b₁ becomes the slope at 85 °C, near the middle of the range, which is worth reading and has a standard error of only 0.018. The bend, b₂, and its standard error do not change (Montgomery and Runger, Chapter 12, polynomial regression models). The Example tab has the Tc column to try.

## How high a degree?

When the n points all have different x values, some polynomial of degree n − 1 or less passes through every one of them. It follows the noise as well as the curve, so it usually predicts new data badly. Choose the lowest degree that leaves no pattern in the residuals, and check by:

- the **partial F** (or t) of the highest term: here a cubic term has p = 0.71, so there is no evidence that it is needed;
- **adjusted R²**: 0.9903 for the quadratic, 0.9890 for the cubic;
- **cross-validation** (item 13.4): with 5 folds the quadratic's prediction error is 0.90 % and the cubic's 1.75 %. The extra term fits the noise and predicts worse. (The Workbench's folds are blocks of rows in order, as scikit-learn's KFold without shuffling. These rows are sorted by temperature, so the first and last folds test the ends of the range, a stern test of a polynomial; shuffled folds give other numbers.)

Polynomials are also poor at the edges and worse beyond them: a quadratic that peaks at 86 °C predicts the yield falling without end above 105 °C. Use them inside the range of the data.

## In Python and R

```python
import numpy as np, pandas as pd
import statsmodels.formula.api as smf
d = pd.DataFrame({'temp': [60, 65, 70, 75, 80, 85, 90, 95, 100, 105],
                  'y': [68.0, 76.3, 83.5, 86.2, 91.0, 92.5, 91.4, 88.3, 84.5, 79.7]})
fit = smf.ols('y ~ temp + I(temp**2)', d).fit()
b0, b1, b2 = fit.params
print(fit.params)            # -167.04, 6.01703, -0.0349697
print(-b1 / (2 * b2))        # 86.03 °C
print(np.polyfit(d.temp, d.y, 2))   # the same coefficients, highest power first
```

```r
temp <- c(60, 65, 70, 75, 80, 85, 90, 95, 100, 105)
y <- c(68.0, 76.3, 83.5, 86.2, 91.0, 92.5, 91.4, 88.3, 84.5, 79.7)
fit <- lm(y ~ temp + I(temp^2))
b <- coef(fit)
-b[2] / (2 * b[3])           # 86.03
anova(lm(y ~ temp), fit)     # partial F for the squared term: 704.1
```

The program's own code for the Example, with every result printed:

[[code: st.m15.polynomial.eg]]

## Common mistakes

- **Calling a quadratic "nonlinear regression".** It is linear in its coefficients and fitted by ordinary least squares; item 15.3's models are not.
- **Reading b₁ as "the effect of x"** in a quadratic. It is the slope at x = 0; the slope changes along the curve.
- **Raising the degree until R² is nearly 1.** R² never falls when you add a power, even a useless one; check the highest term's test, adjusted R² and the cross-validated error.
- **Predicting beyond the data** with a polynomial.

## What to do next

On the **Exercise** tab, find the speed at which a delivery van uses the least fuel.

[[example: Reactor yield: straight line, quadratic or cubic]]

This is the Learn page's Example: ten batches, Yield = −167.04 + 6.0170·T − 0.034970·T², adjusted R² = **0.9903**, the maximum at **86.0 °C**, and a 5-fold cross-validated RMSE of **0.90 %**.

1. **Fit the straight line**: set Predictor columns to *Temperature*. Adjusted R² drops to **0.1404**, the cross-validated RMSE rises to **12.52 %**, and the residuals form an arch: negative at both ends, positive in the middle. No stationary point is given (a line has none).
2. **Fit the cubic**: *Temperature, Temperature^2, Temperature^3*. Adjusted R² is **0.9890**, a little lower than the quadratic's, and the cross-validated RMSE is **1.75 %**, about twice the quadratic's: the third term fits noise.
3. **Center it**: *Tc, Tc^2*. Every fitted value, R² and σ̂ are as for *Temperature, Temperature^2*, but the largest VIF falls from 171 to **1.16**, and the stationary point is Tc = **1.03**, that is T = 85 + 1.03 = 86.0 °C.

[[try: st.m15.polynomial.try Predictors | Equation AdjustedRSquared CvRmse MaxVif StationaryPoint figure=2]]
