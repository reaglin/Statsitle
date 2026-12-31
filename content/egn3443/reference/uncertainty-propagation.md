---
title: Uncertainty propagation
---

# Uncertainty propagation

y = f(x₁, …, x_k); u(xᵢ) the standard uncertainty of xᵢ; cᵢ = ∂f/∂xᵢ at the measured values.

| Case | Formula |
|---|---|
| Uncorrelated inputs, first order | u²(y) = Σ cᵢ²u²(xᵢ) |
| Correlated inputs | add 2·Σ cᵢcⱼ·r(xᵢ, xⱼ)·u(xᵢ)u(xⱼ) over the pairs i < j |
| Matrix form | u²(y) = c V cᵀ, V the covariance matrix of the inputs |
| y = a + b or a − b, uncorrelated | u² = u²(a) + u²(b) |
| y = k·x₁ᵃx₂ᵇ …, uncorrelated | (u(y)/y)² = a²(u(x₁)/x₁)² + b²(u(x₂)/x₂)² + … |
| Share of an input (uncorrelated) | cᵢ²u²(xᵢ)/u²(y) |
| Expanded uncertainty | U = 2u(y), about 95 % if y is about normal |

**Condition:** f is nearly straight over the range of each input's uncertainty. The formula is exact for the variance of a sum with constant coefficients. Check others by Monte Carlo: draw the inputs from their distributions, calculate y, and read the standard deviation and the percentiles.

## Python and R

| | Python | R |
|---|---|---|
| First order | `np.sqrt(c @ V @ c)` | `sqrt(t(c) %*% V %*% c)` |
| Independent draws, one row a trial | `rng.normal(x, u, (N, k))` | `sapply(1:k, function(i) rnorm(N, x[i], u[i]))` |
| Correlated draws | `rng.multivariate_normal(x, V, N)` | `matrix(rnorm(N * k), N) %*% chol(V)`, then add the means |
| Interval | `np.percentile(y, [2.5, 97.5])` | `quantile(y, c(0.025, 0.975))` |

## Read more

- JCGM 100:2008, *Evaluation of measurement data: Guide to the expression of uncertainty in measurement* (the GUM), and JCGM 101:2008, its supplement on the Monte Carlo method; both free from the BIPM: https://www.bipm.org/en/committees/jc/jcgm/publications
- Taylor, B. N. and Kuyatt, C. E., NIST Technical Note 1297, *Guidelines for Evaluating and Expressing the Uncertainty of NIST Measurement Results*, 1994.
- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapter 5 (functions of random variables).
