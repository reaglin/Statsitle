---
title: Maximum likelihood
---

# Maximum likelihood

**Likelihood:** L(θ) = Π f(xᵢ; θ) for independent data. **Log-likelihood:** ℓ(θ) = Σ ln f(xᵢ; θ). The estimate θ̂ is where ℓ is largest. The estimate of g(θ) is g(θ̂).

| Model | Estimate | Standard error (large samples) |
|---|---|---|
| Exponential, rate λ | λ̂ = 1/x̄ | λ̂/√n |
| Poisson, mean λ | λ̂ = x̄ | √(λ̂/n) |
| Binomial, proportion p | p̂ = k/n | √(p̂(1 − p̂)/n) |
| Normal | μ̂ = x̄, σ̂ = √(Σ(xᵢ − x̄)²/n) | σ̂/√n for μ̂, σ̂/√(2n) for σ̂ |
| Weibull | by a search | from the second derivatives |

**σ̂ and s:** σ̂ = s·√((n − 1)/n). The mean of σ̂² over many samples is σ²(n − 1)/n.

**Observed information:** I = −ℓ″(θ̂) and SE = 1/√I. With several parameters, I is the matrix of −(second derivatives), and the standard errors are the square roots of the diagonal of its inverse. Approximate 95 % interval: θ̂ ± 1.96·SE.

**Right censoring:** a unit still running at time c gives R(c; θ) = P(X > c). ℓ(θ) = Σ ln f(xᵢ; θ) over the failures + Σ ln R(cⱼ; θ) over the running units. For the exponential: λ̂ = r/T, with r failures and T the total time on test of *all* units, and SE = λ̂/√r. Below a detection limit d, use P(X < d) in place of R(c).

**Conditions:** independent data; the right model; censoring that has nothing to do with how close a unit is to failing; for the standard errors, enough failures and a peak away from the edge of the possible values.

## In the Workbench

**Continuous distribution** fits the uniform, normal, exponential, lognormal and Weibull to complete data: **Parameters from** set to *Fitted to a data column (maximum likelihood)*. It has no censoring.

## Python and R

| | Python | R |
|---|---|---|
| Complete data | `stats.weibull_min.fit(x, floc=0)`, `stats.norm.fit(x)` | `MASS::fitdistr(x, "weibull")` |
| Any model | `optimize.minimize(nll, start)` on minus the log-likelihood | `optim(start, nll, hessian = TRUE)` |
| Right-censored | `stats.weibull_min.fit(stats.CensoredData(failed, right=running), floc=0)` | `survival::survreg(survival::Surv(time, failed) ~ 1)`: scale η = e^intercept, shape β = 1/scale |

MASS and survival are packages that normally come with R.

## Read more

- Montgomery and Runger, *Applied Statistics and Probability for Engineers*, 7th ed., Chapter 7 (method of maximum likelihood).
- Lawless, J. F., *Statistical Models and Methods for Lifetime Data*, 2nd ed., Wiley, 2003 (censored data, the exponential and the Weibull).
- NIST/SEMATECH *e-Handbook of Statistical Methods*, Chapter 8 (reliability; maximum likelihood for censored life data): https://www.itl.nist.gov/div898/handbook/
