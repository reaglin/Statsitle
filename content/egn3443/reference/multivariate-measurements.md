---
title: Several measurements together
---

# Several measurements together

n items (rows), p variables (columns); x̄ the mean vector, S the covariance matrix, R the correlation matrix.

| Quantity | Formula |
|---|---|
| Sample covariance | s_xy = Σ(xᵢ − x̄)(yᵢ − ȳ)/(n − 1) |
| Correlation | r = s_xy/(s_x·s_y) |
| Variance of a sum | Var(aX + bY) = a²Var(X) + b²Var(Y) + 2ab·Cov(X, Y) |
| Mahalanobis distance, squared | D² = (x − μ)ᵀΣ⁻¹(x − μ) |
| The same for two z-scores | D² = (z₁² − 2ρz₁z₂ + z₂²)/(1 − ρ²) |
| Limit, μ and Σ known (multivariate normal) | the χ² quantile on p degrees of freedom; p = 2: 5.99 (95 %), 11.83 (99.73 %) |
| Limit, a new item against n reference items | p(n + 1)(n − 1)/(n(n − p)) × the F quantile on p and n − p |
| Principal components | eigenvectors (weights) and eigenvalues (variances) of R, or of S without standardizing; share of the first = λ₁/(sum of the eigenvalues), which is λ₁/p for R |

**Conditions:** covariance and correlation measure straight-line relationships. The limits for D² assume a multivariate normal population and, for the second one, reference items that do not include the new one.

## Python and R

| | Python | R |
|---|---|---|
| Mean vector | `X.mean(axis=0)` | `colMeans(X)` |
| Covariance matrix | `np.cov(X.T)` (rows of its input are variables) | `cov(X)` |
| Correlation matrix | `np.corrcoef(X.T)` | `cor(X)` |
| D² | `d @ np.linalg.solve(S, d)` | `mahalanobis(x, center, S)` |
| Limit | `stats.chi2.ppf(0.9973, p)` | `qchisq(0.9973, p)` |
| Components | `np.linalg.eigh(R)` (smallest first) | `eigen(R)` (largest first), `prcomp(X, scale. = TRUE)` |

## Read more

- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapter 5 (joint distributions, covariance, linear functions of random variables).
- Johnson, R. A. and Wichern, D. W., *Applied Multivariate Statistical Analysis*, 6th ed., Pearson, 2007, Chapters 2–5 and 8.
- NIST/SEMATECH *e-Handbook of Statistical Methods*, §6.5 (tutorials: elements of multivariate analysis): https://www.itl.nist.gov/div898/handbook/pmc/section5/pmc5.htm
