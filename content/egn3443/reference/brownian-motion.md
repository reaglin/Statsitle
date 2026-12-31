---
title: Random walks and Brownian motion
---

# Random walks and Brownian motion

| Process | Mean at time t | Variance at time t |
|---|---|---|
| Random walk, n steps of ±a with probability ½ | 0 | na² |
| Wiener process W(t) | 0 | t |
| Wiener process with drift, X(t) = x₀ + μt + σW(t) | x₀ + μt | σ²t |

**The Wiener process:** W(0) = 0; changes over intervals that do not overlap are independent; W(t) − W(s) is normal with mean 0 and variance t − s; the path is continuous.

**From steps to the limit:** steps of ±√Δt every Δt have variance t at time t, whatever Δt is. As Δt goes to 0 the walk approaches W(t).

**Units:** μ is in units of X per unit of time. σ is in units of X per **square root** of time.

**Probabilities at one fixed time:** Z = (x − x₀ − μt)/(σ√t) is standard normal.

**Drift against noise:** the mean change μt is k standard deviations when √t = kσ/μ (for μ > 0).

## In the Workbench

**Continuous distribution**, Normal, with mean x₀ + μt and standard deviation σ√t. **Discrete distribution**, Binomial, counts the steps up of a short walk. Simulate paths in Python or R.

## Python and R

| | Python | R |
|---|---|---|
| Increments | `rng.normal(0, np.sqrt(dt), size=n)` | `rnorm(n, 0, sqrt(dt))` |
| A path | `dW.cumsum()` | `cumsum(dW)` |
| P(X(t) > x) | `stats.norm.sf(x, x0 + mu*t, sigma*np.sqrt(t))` | `pnorm(x, x0 + mu*t, sigma*sqrt(t), lower.tail = FALSE)` |

## Read more

- Ross, S. M., *Introduction to Probability Models*, Academic Press, Chapter 10 (Brownian motion and stationary processes).
