---
title: Bayesian inference
---

# Bayesian inference

**Rule:** posterior ∝ prior × likelihood; divide by the total (sum or integral over the parameter) so that it adds to 1.

**Conjugate updates:**

| Unknown | Data model | Prior | Posterior | Posterior mean |
|---|---|---|---|---|
| Proportion p | k successes in n, binomial | Beta(a, b) | Beta(a + k, b + n − k) | (a + k)/(a + b + n) |
| Rate λ | k events in time t, Poisson | Gamma(a, b), b the rate | Gamma(a + k, b + t) | (a + k)/(b + t) |
| Mean μ, σ known | n values with mean x̄, normal | Normal(m₀, s₀) | Normal(m₁, s₁) | m₁ below |

For the normal mean: w₀ = 1/s₀², w = n/σ², m₁ = (w₀m₀ + w·x̄)/(w₀ + w), s₁ = 1/√(w₀ + w).

**Standard deviations:** Beta(a, b): √(ab/((a + b)²(a + b + 1))). Gamma(a, b): √a/b.

**Weight of the prior:** Beta(a, b) acts like a + b trials, Gamma(a, b) like a time b, and Normal(m₀, s₀) like σ²/s₀² readings.

**Credible interval (95 %, equal tails):** the 0.025 and 0.975 quantiles of the posterior. It holds the parameter with probability 0.95, given the model, the prior and the data. A confidence interval is a statement about the method in repeated samples.

**Conditions:** the data model is right (independent trials with one p; a constant rate; independent normal readings with a known σ), and the prior comes from information other than these data. Report the prior and its source, and the result under another reasonable prior.

## Python and R

| | Python | R |
|---|---|---|
| Beta quantile, probability below x | `stats.beta.ppf(q, a, b)`, `stats.beta.cdf(x, a, b)` | `qbeta(q, a, b)`, `pbeta(x, a, b)` |
| Gamma, shape a and rate b | `stats.gamma.ppf(q, a, scale=1/b)` | `qgamma(q, shape = a, rate = b)` |
| Normal | `stats.norm.ppf(q, m1, s1)` | `qnorm(q, m1, s1)` |

## Read more

- Gelman, A., Carlin, J. B., Stern, H. S., Dunson, D. B., Vehtari, A. and Rubin, D. B., *Bayesian Data Analysis*, 3rd ed., Chapman & Hall/CRC, 2013, Chapter 2 (one-parameter models).
- Montgomery and Runger, *Applied Statistics and Probability for Engineers*, 7th ed., Chapter 7 (point estimation, with a section on Bayesian estimation of parameters).
