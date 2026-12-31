---
id: st.m17.multivariate
title: Several measurements together
minutes: 60
objectives: [st.m17.o1]
example: st.m17.multivariate.eg
quiz: quizzes/m17-multivariate.json
reference: [multivariate-measurements]
terms: [Covariance, Covariance matrix, Bivariate normal distribution, Mahalanobis distance, Principal component]
---

# Several measurements together

A molded cover is weighed and its length is measured. Its mass is a little high, which is allowed. Its length is a little short, which is also allowed. Yet heavy covers from this mold are normally long ones, because more material has gone in. A cover that is heavy **and** short does not belong with the others, and two separate checks do not notice it. This item looks at measurements **together**.

## The mean vector and the covariance matrix

Measure p things on each of n items. One row of the table is one item, and one column is one variable. Three summaries describe the table:

- the **mean vector** x̄: the list of the p column means;
- the **covariance matrix** S: a square table with p rows and p columns. The variance of each variable is on the diagonal. The covariance of each pair is off the diagonal;
- the **correlation matrix** R: the same table for standardized variables, with 1 on the diagonal and each pair's correlation r elsewhere.

The sample **covariance** of two variables x and y is

s_xy = Σ(xᵢ − x̄)(yᵢ − ȳ) / (n − 1).

It is positive when high x goes with high y, and its unit is the product of the two units. Divide it by the two standard deviations and the units cancel: r = s_xy / (s_x·s_y), the correlation of Module 11. Both measure a straight-line relationship only.

**By hand.** Five parts have masses 48, 49, 50, 51 and 52 g and lengths 99.8, 99.8, 100.1, 100.0 and 100.3 mm. The means are 50 g and 100.0 mm.

| Mass deviation (g) | −2 | −1 | 0 | 1 | 2 |
|---|---|---|---|---|---|
| Length deviation (mm) | −0.2 | −0.2 | 0.1 | 0.0 | 0.3 |
| Product | 0.4 | 0.2 | 0.0 | 0.0 | 0.6 |

The products add to 1.2, so the covariance is 1.2/4 = **0.30 g·mm**. The variances are 10/4 = 2.5 g² and 0.18/4 = 0.045 mm². The correlation is 0.30/√(2.5 × 0.045) = **0.894**.

## The variance of a sum

Parts are stacked, and measurements are added. For two variables X and Y with constants a and b,

Var(aX + bY) = a²·Var(X) + b²·Var(Y) + 2ab·Cov(X, Y).

Two shims are stacked. Their thicknesses have standard deviations 0.03 mm and 0.04 mm.

- **Uncorrelated:** the variance of the total is 0.0009 + 0.0016 = 0.0025 mm², so its standard deviation is **0.050 mm**.
- **Correlation 0.5** (cut from the same sheet, so a thick one comes with a thick one): the covariance is 0.5 × 0.03 × 0.04 = 0.0006 mm². The variance is 0.0025 + 2 × 0.0006 = 0.0037 mm², and the standard deviation is **0.061 mm**.
- **The difference** of the same two shims has a = 1 and b = −1: 0.0025 − 0.0012 = 0.0013 mm², and a standard deviation of only **0.036 mm**.

A positive correlation widens a sum and narrows a difference. The formula needs no normal distribution, only variances that exist.

## The bivariate normal distribution

The usual model for two measurements is the **bivariate normal distribution**. It has five parameters: two means, two standard deviations and the correlation ρ. Its picture from above is a set of ellipses, one inside the other. With ρ = 0 and equal scales they are circles; as ρ approaches 1 or −1 they become thin and tilted.

Two facts to remember. Each measurement on its own is then normal, but two normal measurements do not have to make a bivariate normal pair. And ρ = 0 means the two are independent **when the pair is bivariate normal**; in general, uncorrelated does not mean independent.

## The distance that knows about correlation

How far is one item from the center? For one variable you use z = (x − μ)/σ. For several, the **Mahalanobis distance** D does the same job:

D² = (x − μ)ᵀ Σ⁻¹ (x − μ),

where x is the item's list of measurements, μ the mean vector, Σ⁻¹ the inverse of the covariance matrix, and ᵀ turns a column into a row. For two variables with z-scores z₁ and z₂ it is

D² = (z₁² − 2ρ·z₁·z₂ + z₂²) / (1 − ρ²).

**By hand**, with ρ = 0.8. Both parts below are well inside ±3 on each measurement:

- z = (1.8, 1.5), both high: D² = (3.24 − 4.32 + 2.25)/0.36 = **3.25**;
- z = (1.8, −1.5), one high and one low: D² = (3.24 + 4.32 + 2.25)/0.36 = **27.25**.

For a multivariate normal population with known μ and Σ, D² has a chi-square distribution with p degrees of freedom. For p = 2, 95 % of items have D² below 5.99, and 99.73 % (the share inside ±3σ for one normal variable) have D² below **11.83**. The first part is ordinary. The second is not, although neither of its measurements is outside its own limits.

When the mean and the covariance are estimated from n items and a new item is judged, the right limit is larger: p(n + 1)(n − 1)/(n(n − p)) times the F quantile on p and n − p degrees of freedom. Use it when n is small.

[[see-example: 1]]

## The first principal component

With ten correlated measurements, are there really ten things that vary? The **first principal component** is the weighted sum of the variables (standardized first when their units differ) that has the largest possible variance, with the squares of the weights adding to 1. The second has the largest variance left among those uncorrelated with the first, and so on. For standardized variables, the weights are the eigenvectors of the correlation matrix, and the variances are its eigenvalues. Without standardizing, use the covariance matrix.

If one component carries most of the variance, one cause may drive most of the variation. The method finds a direction, not the cause: naming it takes knowledge of the process. The sign of a component is arbitrary, so two programs may give opposite signs.

## In Python and R

This analysis is done in Python or R, not in the Workbench. Item 0.2 shows where to run a program. This one repeats the two cases worked by hand:

```python
import numpy as np
from scipy import stats

mass = np.array([48, 49, 50, 51, 52])
length = np.array([99.8, 99.8, 100.1, 100.0, 100.3])
S = np.cov(mass, length)                       # divides by n - 1
print("Covariance matrix:")
print(S.round(4))
print("Correlation:", np.corrcoef(mass, length)[0, 1].round(3))

# Two z-scores with correlation 0.8
R = np.array([[1, 0.8], [0.8, 1]])
for z in ([1.8, 1.5], [1.8, -1.5]):
    D2 = z @ np.linalg.solve(R, z)     # solve() replaces the inverse
    print("z =", z, " D^2 =", round(D2, 2))
print("99.73 % limit:", stats.chi2.ppf(0.9973, 2).round(2))
```

```text
Covariance matrix:
[[2.5   0.3  ]
 [0.3   0.045]]
Correlation: 0.894
z = [1.8, 1.5]  D^2 = 3.25
z = [1.8, -1.5]  D^2 = 27.25
99.73 % limit: 11.83
```

The matrix has the two variances on the diagonal, 2.5 and 0.045, and the covariance 0.30 twice, because the covariance of mass with length is the covariance of length with mass.

```r
mass <- c(48, 49, 50, 51, 52)
length_mm <- c(99.8, 99.8, 100.1, 100.0, 100.3)
X <- cbind(mass, length_mm)
cov(X)                                  # covariance matrix
cor(X)                                  # correlation matrix
R <- matrix(c(1, 0.8, 0.8, 1), 2)
mahalanobis(c(1.8, 1.5), c(0, 0), R)    # D^2, not D: 3.25
mahalanobis(c(1.8, -1.5), c(0, 0), R)   # 27.25
qchisq(0.9973, 2)                       # 11.83
```

**In the Workbench**, two present analyses help. *Descriptive statistics* gives each variable's mean and standard deviation, and *Simple regression* draws the scatter plot of a pair and gives its **Correlation (r)**.

## Common mistakes

- **Judging each measurement alone** when they are correlated.
- **Adding variances and forgetting the covariance.** The error can go either way.
- **Comparing covariances of different pairs.** Their size depends on the units; compare correlations.
- **Forgetting the square.** R's `mahalanobis` returns D², and the chi-square limit is for D².
- **Including the suspect item in the reference data.** It pulls the mean and widens the ellipse toward itself.

## What to do next

On the **Exercise** tab, eight bearings have a vibration and a temperature reading. Copy these two lines into Python or R (in R, write `c(` in place of `[` and `)` in place of `]`), then answer the questions.

```python
vibration = [2.1, 2.4, 2.6, 2.9, 3.1, 3.3, 3.6, 4.0]     # mm/s
temperature = [48, 50, 49, 53, 54, 53, 58, 59]           # degrees C
```

[[example: A cover inside both limits, and still unusual]]

**The question.** Twenty-four good covers were weighed (g) and measured (length and width, mm); the data are illustrative. A new cover weighs 53.1 g and is 119.86 mm long. Is it like the others?

[[data: st.m17.multivariate.eg]]

**The program.** The good covers set the mean vector and the covariance matrix. The new cover is then judged against them.

```python
import numpy as np
from scipy import stats

mass = [52.5, 51.8, 52.3, 51.0, 52.6, 53.0, 52.4, 51.7,
        51.8, 52.1, 52.8, 52.2, 52.6, 52.7, 53.2, 52.0,
        52.1, 52.7, 52.2, 51.7, 51.5, 52.1, 51.9, 52.2]
length = [120.14, 119.90, 120.07, 119.88, 119.99, 120.17,
          120.09, 119.97, 119.96, 120.08, 120.10, 120.09,
          120.15, 120.01, 120.17, 120.04, 120.01, 120.08,
          120.04, 119.81, 119.90, 119.94, 119.97, 120.03]
width = [80.08, 79.94, 80.09, 79.84, 80.01, 80.06, 80.02, 79.94,
         79.88, 80.04, 80.08, 80.04, 80.12, 80.06, 80.07, 79.92,
         80.06, 80.00, 80.11, 79.91, 79.90, 79.94, 80.01, 80.04]
X = np.column_stack([mass, length, width])
print("Mean vector:", X.mean(axis=0).round(3))
print("Correlation matrix:")
print(np.corrcoef(X.T).round(3))

# The new cover against mass and length
new = np.array([53.1, 119.86])
mean, S = X[:, :2].mean(axis=0), np.cov(X[:, :2].T)
sd = np.sqrt(np.diag(S))
print("Lower limits (mean - 3s):", (mean - 3 * sd).round(2))
print("Upper limits (mean + 3s):", (mean + 3 * sd).round(2))
print("z-scores:", ((new - mean) / sd).round(2))
D2 = (new - mean) @ np.linalg.solve(S, new - mean)
n, p = len(X), 2
limit = (p * (n + 1) * (n - 1) / (n * (n - p))
         * stats.f.ppf(0.9973, p, n - p))
print("D^2:", D2.round(1))
print("Chi-square limit:", stats.chi2.ppf(0.9973, p).round(2))
print("Limit for n = 24:", limit.round(2))

# The first principal component of the three standardized
# measurements; eigh() puts the largest eigenvalue last
values, vectors = np.linalg.eigh(np.corrcoef(X.T))
print("First component's share:", (values[-1] / 3).round(3))
print("Its weights:", np.abs(vectors[:, -1]).round(2))
```

```text
Mean vector: [ 52.213 120.025  80.007]
Correlation matrix:
[[1.    0.813 0.766]
 [0.813 1.    0.783]
 [0.766 0.783 1.   ]]
Lower limits (mean - 3s): [ 50.7  119.74]
Upper limits (mean + 3s): [ 53.73 120.31]
z-scores: [ 1.76 -1.72]
D^2: 32.2
Chi-square limit: 11.83
Limit for n = 24: 17.06
First component's share: 0.858
Its weights: [0.58 0.58 0.57]
```

[[illustration: m17-covers-ellipse; says Mass across and length up for 24 covers, which lie along a tilted ellipse. A rectangle shows the separate three-standard-deviation limits. The new cover is inside the rectangle and well outside the ellipse, at lower right.; credit Drawn by Claude in Python]]

**The reading.**

- Each measurement is within its own limits: 53.1 g is between 50.70 and 53.73, and 119.86 mm is between 119.74 and 120.31. The z-scores are only 1.76 and −1.72.
- Together they are far out: D² = **32.2**, above the chi-square limit of 11.83 and above the limit of 17.06 that allows for estimating from 24 covers. Heavy covers in this set are long ones; this one is heavy and short. Something is different about it, and an engineer would look, for example, for a short shot at one end or for the wrong material.
- The first principal component carries **86 %** of the variance of the three standardized measurements, with nearly equal weights (`np.abs` removes the arbitrary sign; all three have the same sign). It is a "size" direction: when more material goes in, mass, length and width rise together.

**The same in R.** With `X <- cbind(mass, length, width)` from the same numbers and `new <- c(53.1, 119.86)`, `colMeans(X)`, `cor(X)`, `mahalanobis(new, colMeans(X[, 1:2]), cov(X[, 1:2]))` and `eigen(cor(X))` give them.

[[example: What one odd pair does to the correlation]]

Mass and length of the same 24 covers in the program's *Simple regression*. It starts at the good covers: the correlation is **0.813**.

1. **Make one cover heavy and short.** In the length column, change the fifteenth value, 120.17 (its mass is 53.2 g), to *119.86*. The correlation falls to **0.535**. One pair in 24 did that, and neither number is unusual on its own.
2. **Look at the plot.** The changed cover is far below the line at the right. The other covers have not moved.
3. **Put it back, and change the fourth value instead**, 119.88 (51.0 g), to *119.70*. This length is more than 3 standard deviations low, but the cover is light **and** short, so it follows the pattern: the correlation rises to **0.855**.

[[try: st.m17.covers.try "@Covers/Length (mm)" | Correlation Slope Count figure=1]]
