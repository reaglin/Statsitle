---
title: The bootstrap
---

# The bootstrap

**Method:** from a sample of n independent values, draw n values with replacement (a resample) and calculate the statistic. Repeat B times to get θ*₁, …, θ*_B.

| Result | Calculation |
|---|---|
| Bootstrap standard error | the standard deviation of the B values θ* |
| Percentile interval, 95 % | the 2.5th and 97.5th percentiles of the θ* |

**How many resamples:** B = 1000 or more for a standard error, and 10 000 for a 95 % interval.

**For the mean:** the bootstrap standard error approaches √((n − 1)/n)·s/√n as B grows, a little below s/√n.

**Chance that a resample holds the largest value**, when it occurs once in the sample: 1 − (1 − 1/n)ⁿ, close to 1 − 1/e = 0.63 for large n.

**Coverage in small samples** (exponential population, 95 % percentile interval for the mean, 4000 samples, 1000 resamples each, seed 18): n = 5: 78 %; n = 10: 85 %; n = 20: 89 %; n = 50: 93 %.

**Conditions:** the values are independent and from one population, the sample is a fair picture of it, and the statistic does not depend on the extremes. For a time series resample blocks; for paired data resample whole rows; for two independent samples resample each one separately.

## Python and R

| | Python | R |
|---|---|---|
| Resamples | `rng.choice(x, size=(B, n), replace=True)` | `sample(x, replace = TRUE)` inside `replicate(B, …)` |
| Standard error | `np.std(values, ddof=1)` | `sd(values)` |
| Percentile interval | `np.percentile(values, [2.5, 97.5])` | `quantile(values, c(0.025, 0.975))` |
| Ready-made | `stats.bootstrap((x,), np.median, method="percentile")` | `b <- boot::boot(x, function(d, i) median(d[i]), R = 10000)`, then `boot::boot.ci(b, type = "perc")` |

scipy's `bootstrap` uses another interval, BCa, unless you ask for the percentile one. BCa corrects for bias and skewness. In R, boot is a package that normally comes with R.

## Read more

- Efron, B., "Bootstrap methods: another look at the jackknife", *The Annals of Statistics* 7(1), 1979, 1–26.
- Efron, B. and Tibshirani, R. J., *An Introduction to the Bootstrap*, Chapman & Hall, 1993, Chapters 6 (standard errors) and 13 (percentile intervals).
