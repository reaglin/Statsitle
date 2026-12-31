---
title: Control charts and capability
---

# Control charts and capability

| Chart | Center line | Limits |
|---|---|---|
| X-bar (subgroups of n) | x̿ | x̿ ± A₂R̄ |
| R | R̄ | D₃R̄ and D₄R̄ |
| Individuals | x̄ | x̄ ± 2.66·MR̄ |
| Moving range | MR̄ | 0 and 3.267·MR̄ |
| p (n items each time) | p̄ | p̄ ± 3√(p̄(1 − p̄)/n), not below 0 or above 1 |
| c (defects in a unit of fixed size, Poisson) | c̄ | c̄ ± 3√c̄, not below 0 |

| n | A₂ | D₃ | D₄ | d₂ |
|---|---|---|---|---|
| 2 | 1.880 | 0 | 3.267 | 1.128 |
| 3 | 1.023 | 0 | 2.574 | 1.693 |
| 4 | 0.729 | 0 | 2.282 | 2.059 |
| 5 | 0.577 | 0 | 2.114 | 2.326 |
| 6 | 0.483 | 0 | 2.004 | 2.534 |
| 7 | 0.419 | 0.076 | 1.924 | 2.704 |
| 8 | 0.373 | 0.136 | 1.864 | 2.847 |
| 9 | 0.337 | 0.184 | 1.816 | 2.970 |
| 10 | 0.308 | 0.223 | 1.777 | 3.078 |

d₂ is the mean of the range of n standard normal values and d₃ its standard deviation; A₂ = 3/(d₂√n), D₃ = 1 − 3d₃/d₂ (0 if negative), D₄ = 1 + 3d₃/d₂. Tables differ by 1 in the last digit here and there.

**Spread:** σ̂ = R̄/d₂. **Capability** (stable process only): Cp = (USL − LSL)/(6σ̂); Cpk = min(USL − x̿, x̿ − LSL)/(3σ̂).

**Western Electric rules**, on one side of the center line: 1 point beyond 3σ; 2 of 3 beyond 2σ; 4 of 5 beyond 1σ; 8 in a row. σ is that of the plotted point.

**Conditions:** the constants assume a normal process and independent subgroups. The p chart needs independent items with one chance of a defect.

## Python and R

| | Python | R |
|---|---|---|
| Means of the rows | `x.mean(axis=1)` | `rowMeans(x)` |
| Ranges of the rows | `np.ptp(x, axis=1)` | `apply(x, 1, function(v) diff(range(v)))` |
| Moving ranges | `np.abs(np.diff(x))` | `abs(diff(x))` |

## Read more

- Montgomery, D. C., *Introduction to Statistical Quality Control*, 8th ed., Wiley, 2019, Chapters 5–8 and the table of factors in the appendix.
- Western Electric, *Statistical Quality Control Handbook*, 1956.
- Champ, C. W. and Woodall, W. H., "Exact results for Shewhart control charts with supplementary runs rules", *Technometrics* 29(4), 1987, 393–399.
- NIST/SEMATECH *e-Handbook of Statistical Methods*, §6.3 (control charts): https://www.itl.nist.gov/div898/handbook/pmc/section3/pmc3.htm
