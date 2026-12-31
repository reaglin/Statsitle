---
title: System reliability
---

# System reliability

For parts that fail independently, every reliability at the same time t:

| System | Reliability |
|---|---|
| Series: all must work | R₁R₂ … Rₙ |
| Parallel: one must work | 1 − (1 − R₁)(1 − R₂) … (1 − Rₙ) |
| k out of n equal parts | Σ C(n, j)pʲ(1 − p)ⁿ⁻ʲ, j = k … n |
| Mixed | replace each group by one block, from the inside out |

| Life of a part | R(t) | Mean life |
|---|---|---|
| Exponential, constant rate λ | e^(−λt) | 1/λ (MTBF if repaired, MTTF if replaced) |
| Weibull, shape β, scale η | e^(−(t/η)^β) | η·Γ(1 + 1/β) |

| Exponential parts, not repaired | |
|---|---|
| Series | λ = Σλᵢ; the system is exponential too |
| Two equal parts in parallel, both running | mean life 1.5/λ; not exponential |
| Two of three equal parts | mean life 5/(6λ), shorter than one part's 1/λ |
| Any system | mean life = the area under R(t) from 0 to ∞ |

**Common cause (beta factor), two parallel parts:** P(both fail) ≈ ((1 − β)q)² + βq, q the failure probability of one part, β the fraction of it from causes that disable both.

The numbers in the lessons are for teaching and are not design guidance.

## Python and R

| | Python | R |
|---|---|---|
| Series, parallel | `np.prod(r)`, `1 - np.prod(1 - r)` | `prod(r)`, `1 - prod(1 - r)` |
| At least k of n | `stats.binom.sf(k - 1, n, p)` | `pbinom(k - 1, n, p, lower.tail = FALSE)` |
| Mean life | `scipy.integrate.quad(R, 0, np.inf)[0]` | `integrate(R, 0, Inf)` |

## Read more

- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapter 2 (independence, circuits in series and parallel) and Chapter 4 (exponential and Weibull distributions).
- Rausand, M., Barros, A. and Høyland, A., *System Reliability Theory*, 3rd ed., Wiley, 2021.
- NIST/SEMATECH *e-Handbook of Statistical Methods*, Chapter 8 (assessing product reliability): https://www.itl.nist.gov/div898/handbook/apr/apr.htm
