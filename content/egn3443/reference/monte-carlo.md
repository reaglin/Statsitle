---
title: Monte Carlo simulation
---

# Monte Carlo simulation

**Method:** draw every input from its distribution, work out the output, repeat N times independently, and summarize the N outputs.

| Quantity | Estimate | Standard error |
|---|---|---|
| Mean of the output | ȳ = Σyᵢ/N | s/√N |
| Probability of an event | p̂ = (draws with the event)/N | √(p̂(1 − p̂)/N) |

**Approximate 95 % interval:** estimate ± 1.96·SE (for a probability, with at least about 10 draws with the event and 10 without).

**Number of draws** for a margin E at 95 %: N = 1.96²·s²/E² for a mean, N = 1.96²·p(1 − p)/E² for a probability. For a small p, SE/p ≈ 1/√(number of draws with the event).

**Known answers to check against:**

- Sum of independent parts: the mean is the sum of the means, and the variance is the sum of the variances. For Y = X₁ − X₂ the means subtract and the variances still **add**.
- Normal strength S and load L, independent: P(L > S) = P(Z < −(μ_S − μ_L)/√(σ_S² + σ_L²)).
- A uniform variable on (a, b) has mean (a + b)/2 and standard deviation (b − a)/√12.

**Conditions:** the inputs' distributions and their dependence are right. The standard error covers the randomness of the draws only.

## In the Workbench

**Simulation** has coins, dice, cards, darts, sample means, interval coverage and many t-tests, each with its theory. A model of your own needs Python or R.

## Python and R

| | Python | R |
|---|---|---|
| Seed | `rng = np.random.default_rng(18)` | `set.seed(18)` |
| Normal, uniform, lognormal | `rng.normal(mu, sd, N)`, `rng.uniform(a, b, N)`, `rng.lognormal(mu_ln, sd_ln, N)` | `rnorm(N, mu, sd)`, `runif(N, a, b)`, `rlnorm(N, mu_ln, sd_ln)` |
| Probability and its SE | `p = event.mean(); (p*(1-p)/N)**0.5` | `p <- mean(event); sqrt(p * (1 - p) / N)` |

The two programs draw different random numbers from the same seed.

## Read more

- Montgomery and Runger, *Applied Statistics and Probability for Engineers*, 7th ed., Chapter 5 (linear functions of random variables: the means and variances used as checks).
- JCGM 101:2008, *Evaluation of measurement data: Supplement 1 to the "Guide to the expression of uncertainty in measurement": Propagation of distributions using a Monte Carlo method*: https://www.bipm.org/en/committees/jc/jcgm/publications
