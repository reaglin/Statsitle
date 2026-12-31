---
title: Systems driven by noise
---

# Systems driven by noise

**Stochastic differential equation:** dX = a(X) dt + b(X) dW. a(X) is the drift, b(X) the size of the noise, and dW the change of a Wiener process.

**Euler–Maruyama step:** X_new = X + a(X)Δt + b(X)√Δt Z, with a new standard normal Z at each step.

| Process | Equation | At time t, from x₀ |
|---|---|---|
| Wiener with drift | dX = μ dt + σ dW | normal, mean x₀ + μt, variance σ²t |
| Mean-reverting (Ornstein–Uhlenbeck), κ > 0 | dX = κ(θ − X) dt + σ dW | normal, mean θ + (x₀ − θ)e^(−κt), variance σ²(1 − e^(−2κt))/(2κ) |
| the same, long run | | normal, mean θ, standard deviation σ/√(2κ) |
| Geometric Brownian motion, x₀ > 0 | dX = μX dt + σX dW | lognormal: ln X has mean ln x₀ + (μ − σ²/2)t and variance σ²t |

**Geometric Brownian motion:** mean x₀e^(μt), median x₀e^((μ − σ²/2)t). The mean is above the median for t > 0 when σ > 0.

These formulas read the equation in the sense of Itô, which is also what the Euler–Maruyama step does.

**Checking a simulation:** halve Δt and compare; compare with an exact formula where there is one; the chance error of a mean over m paths is about s/√m.

## In the Workbench

**Continuous distribution** gives the exact probabilities at one time: Normal for the first two processes, Lognormal for the third. Simulate paths in Python or R.

## Python and R

| | Python | R |
|---|---|---|
| One step, many paths | `X = X + a(X)*dt + b(X)*np.sqrt(dt)*rng.normal(size=m)` | `X <- X + a(X)*dt + b(X)*sqrt(dt)*rnorm(m)` |
| Lognormal | `stats.lognorm(s=s, scale=np.exp(m))` | `plnorm(x, m, s)` |

## Read more

- Higham, D. J. (2001), "An algorithmic introduction to numerical simulation of stochastic differential equations", *SIAM Review* 43(3), 525–546.
- Kloeden, P. E. and Platen, E., *Numerical Solution of Stochastic Differential Equations*, Springer, 1992.
