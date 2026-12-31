---
title: The Poisson process
---

# The Poisson process

**Conditions:** counts in intervals that do not overlap are independent; the rate λ is constant; events come one at a time.

| Quantity | Formula |
|---|---|
| Count in any interval of length t | Poisson with mean λt: P(N = k) = e^(−λt)(λt)^k/k! |
| Mean and variance of the count | λt and λt |
| Time between events | exponential with rate λ, mean 1/λ; the gaps are independent |
| No event in time t | e^(−λt) = P(the next gap is longer than t) |
| No memory | P(T > s + t, given T > s) = P(T > t) |
| Merging independent streams | rate λ₁ + λ₂ |
| Thinning, each event kept with probability p, independently of the others and of the times | rate pλ; the events left out have rate (1 − p)λ and are independent of the kept ones |

**Signs that it does not fit:** a variance of the counts well above their mean (events in groups, or a rate that changes); a rate that rises with age (wear); events that cause others.

## In the Workbench

**Discrete distribution**, Poisson, with λ set to the mean count λt of your interval. **Continuous distribution**, Exponential, with the rate λ. Simulate the stream in Python or R.

## Python and R

| | Python | R |
|---|---|---|
| Counts | `stats.poisson.pmf(k, lam * t)`, `.cdf`, `.sf` | `dpois(k, lam * t)`, `ppois` |
| Gaps | `rng.exponential(1 / lam, size=n)` (the mean) | `rexp(n, rate = lam)` (the rate) |
| Event times | `gaps.cumsum()` | `cumsum(gaps)` |
| Thinning | `times[rng.random(len(times)) < p]` | `times[runif(length(times)) < p]` |

## Read more

- Ross, S. M., *Introduction to Probability Models*, Academic Press, Chapter 5 (the exponential distribution and the Poisson process).
- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapters 3 and 4 (the Poisson and exponential distributions).
