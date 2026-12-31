---
id: st.m17.reliability
title: System reliability
minutes: 60
objectives: [st.m17.o3]
builds-on: st.m17.control-charts
example: st.m17.reliability.eg
quiz: quizzes/m17-reliability.json
reference: [system-reliability]
terms: [System reliability, Redundancy, k-out-of-n system, Mean time between failures, Common-cause failure]
---

# System reliability

A pump works for a month with probability 0.90. A station needs a controller, enough pumps and an open valve, all at once. What is the chance that the **station** works for the month? This item builds the answer from the parts.

**The numbers here are for teaching.** They are not data on real equipment, and the page is not a guide for designing safety systems. That work follows the standards of its field.

## Reliability of a part and of a system

The **reliability** R(t) of a part is the probability that it works without failure up to time t, under stated conditions. The chance that it has failed is F(t) = 1 − R(t). **System reliability** is the same probability for the whole system. A reliability always belongs to a time: "0.90" means nothing until you add "for one month".

A **reliability block diagram** shows what the system needs. It is about logic and not about pipes or wires. If the system works when there is an unbroken path of working blocks from left to right, the diagram is right.

All the formulas below assume that the parts fail **independently**. The last section asks what happens when they do not.

## Series, parallel and k out of n

**Series: every part must work.** The reliabilities multiply:

R = R₁ × R₂ × … × Rₙ.

A series system is never more reliable than its weakest part. Ten parts of 0.99 give 0.99¹⁰ = 0.904.

**Parallel: one working part is enough.** The system fails only if all fail, so the failure probabilities multiply:

R = 1 − (1 − R₁)(1 − R₂) … (1 − Rₙ).

This is **redundancy**: more parts than the task needs. Two valves of 0.95 give 1 − 0.05² = 0.9975.

**k out of n: at least k of n equal parts must work.** The number working is binomial (item 4.3), so

R = Σ C(n, j)·pʲ·(1 − p)ⁿ⁻ʲ, summed over j = k, …, n,

where p is the reliability of one part and C(n, j) counts the ways to choose j of n. A **k-out-of-n system** with k = n is a series system; with k = 1 it is a parallel one. Two of three pumps with p = 0.90: 3 × 0.90² × 0.10 + 0.90³ = 0.243 + 0.729 = **0.972**.

**Mixed systems: work from the inside out.** Replace each group by one block with the group's reliability, until one block is left. The station has a controller (0.98), then two-of-three pumps (0.972), then two parallel valves (0.9975), in series:

R = 0.98 × 0.972 × 0.9975 = **0.950**.

[[illustration: m17-station-blocks; says A block diagram read from left to right. One controller block, 0.98, leads to three pump blocks, 0.90 each, stacked and labeled 2 of 3 needed, and then to two valve blocks, 0.95 each, stacked and labeled 1 of 2 needed.; credit Drawn by Claude in Python]]

The controller, the only block without a spare, now limits the station: even perfect pumps and valves could not lift it above 0.98.

## Time enters: the exponential life

For a part with a constant failure rate λ (failures per hour), the life is exponential (item 5.4) and

R(t) = e^(−λt).

Its mean life is 1/λ. For a part that is repaired and put back, this is the **mean time between failures**, MTBF. For a part that is replaced, it is the mean time to failure, MTTF.

**The MTBF is not a life you can count on.** At t = MTBF, R = e⁻¹ = **0.37**: about 63 % of such parts have failed by then. A pump with an MTBF of 10 000 h has R(1000) = e^(−0.1) = 0.905.

For exponential parts in **series**, the rates add: λ = λ₁ + λ₂ + …, and the system's life is exponential too. Parts with MTBFs of 10 000 h and 40 000 h make a series system with λ = 0.0001 + 0.000025 = 0.000125 per hour, an MTBF of **8000 h**.

For **parallel** parts the rates do not add, and the system's life is not exponential. Two equal parts, both running from the start and not repaired, have a mean time to failure of 1.5/λ, not 2/λ: the second part alone brings only half of a mean life more.

A constant rate fits failures that do not depend on age. A part that wears out has a rising rate: use the Weibull (item 5.6), R(t) = e^(−(t/η)^β) with β > 1. The block formulas stay the same. Only the R(t) of the parts changes.

## When independence fails

Two pumps share a power supply. Two valves come from the same bad batch, or are wrongly set by the same person. Then one event disables both. This is a **common-cause failure**, and redundancy does not protect against it.

A simple model, the **beta factor**, says that a fraction β of a part's failure probability q comes from causes that disable all the redundant parts together. For two parallel parts,

P(both fail) ≈ ((1 − β)·q)² + β·q.

For the two valves, q = 0.05. Independent: 0.05² = 0.0025. With β = 0.10: (0.045)² + 0.005 = 0.0020 + 0.0050 = **0.0070**, nearly three times as much. The common cause now dominates, and a third valve of the same kind would help little. Different designs, separate supplies and separate maintenance attack β itself.

[[see-example: 1]]

## In Python and R

Block formulas are done in Python or R (item 0.2 shows where to run a program). This one repeats the station worked by hand:

```python
import math
from scipy import stats

def series(*r):
    return math.prod(r)

def parallel(*r):
    return 1 - math.prod(1 - ri for ri in r)

def k_of_n(k, n, p):
    return stats.binom.sf(k - 1, n, p)         # P(at least k work)

pumps = k_of_n(2, 3, 0.90)
valves = parallel(0.95, 0.95)
print("Pumps:", round(pumps, 4), " valves:", round(valves, 4))
print("Station:", round(series(0.98, pumps, valves), 4))
print("R(1000 h) of one pump:", round(math.exp(-1000 / 10_000), 4))
print("Series MTBF:", round(1 / (1 / 10_000 + 1 / 40_000), 1), "h")

q, beta = 0.05, 0.10
print("Both valves fail, independent:", round(q**2, 4))
both = ((1 - beta) * q)**2 + beta * q
print("Both valves fail, beta = 0.10:", round(both, 4))
```

```text
Pumps: 0.972  valves: 0.9975
Station: 0.9502
R(1000 h) of one pump: 0.9048
Series MTBF: 8000.0 h
Both valves fail, independent: 0.0025
Both valves fail, beta = 0.10: 0.007
```

```r
parallel <- function(...) 1 - prod(1 - c(...))
k_of_n <- function(k, n, p) pbinom(k - 1, n, p, lower.tail = FALSE)
pumps <- k_of_n(2, 3, 0.90); valves <- parallel(0.95, 0.95)
prod(0.98, pumps, valves)                   # station, 0.9502
exp(-1000 / 10000)                          # one pump at 1000 h
1 / (1 / 10000 + 1 / 40000)                 # series MTBF, 8000 h
q <- 0.05; beta <- 0.10
((1 - beta) * q)^2 + beta * q               # common cause, 0.0070
```

The k − 1 matters: `sf` in Python and `lower.tail = FALSE` in R give the probability of **more than** their first argument.

**In the Workbench**, *Discrete distribution* with the binomial gives a k-out-of-n group as **P(X ≥ k)**, and *Continuous distribution* gives R(t) of one exponential or Weibull part as **P(X > x)**.

## Common mistakes

- **Multiplying reliabilities for parallel parts.** Multiply the failure probabilities.
- **Reading the MTBF as a guaranteed life.** Only 37 % of exponential parts reach it.
- **Adding failure rates for redundant parts.** Rates add in series only.
- **Combining reliabilities for different times.** Put every part at the same t first.
- **Assuming independence because it is easy.** Ask what the redundant parts share.

## What to do next

On the **Exercise** tab, find the reliability of a cooling loop, the MTBF of a series system, and the effect of a common cause.

[[example: The station over time, with a simulation as a check]]

**The question.** The station's parts have constant failure rates, and nothing is repaired during the mission. The MTBFs (illustrative) are 50 000 h for the controller, 10 000 h for each of three pumps (two needed) and 20 000 h for each of two valves (one needed). How reliable is the station for 1000 h, and what is its mean time to failure?

**The program.** It writes the block formula as a function of t. Then it plays 200 000 stations with random lives as a check.

```python
import numpy as np

def station(t):
    controller = np.exp(-t / 50_000)
    pump, valve = np.exp(-t / 10_000), np.exp(-t / 20_000)
    pumps = 3 * pump**2 * (1 - pump) + pump**3      # at least 2 of 3
    valves = 1 - (1 - valve)**2                     # at least 1 of 2
    return controller * pumps * valves

for hours in (1000, 5000, 10_000):
    print("R(", hours, "h ) =", station(hours).round(4))
t = np.linspace(0, 200_000, 200_001)                # hour by hour
print("Mean time to failure:", round(np.trapezoid(station(t), t)), "h")

# Check by simulation: draw the life of every part. The station
# stops at the first of: the controller's failure, the second
# pump failure, and the failure of the last valve.
rng = np.random.default_rng(17)
N = 200_000
controller = rng.exponential(50_000, N)
pumps = np.sort(rng.exponential(10_000, (N, 3)), axis=1)[:, 1]
valves = rng.exponential(20_000, (N, 2)).max(axis=1)
life = np.minimum(np.minimum(controller, pumps), valves)
print("Simulated R(1000 h):", (life > 1000).mean().round(4))
print("Simulated mean life:", round(life.mean()), "h")
```

```text
R( 1000 h ) = 0.953
R( 5000 h ) = 0.5657
R( 10000 h ) = 0.212
Mean time to failure: 6798 h
Simulated R(1000 h): 0.9524
Simulated mean life: 6783 h
```

[[figure: st.m17.reliability.eg 1]]

[[illustration: m17-station-curves; says Reliability against time from 0 to 20,000 hours. The two-of-three pump group starts flat above the curve of one pump and crosses below it near 6,900 hours. The whole station lies below the pump group everywhere.; credit Drawn by Claude in Python]]

**The reading.**

- For a mission of 1000 h the station's reliability is **0.953**. At 5000 h it is 0.57, and at 10 000 h only 0.21.
- The mean time to failure, the area under the curve R(t), is about **6800 h**. That is less than the 10 000 h of a single pump, although the pumps have a spare.
- The simulation agrees to 0.001 for R(1000) and to 15 h for the mean. It uses no formula for the system, so it is an independent check of the logic. R's random numbers differ from Python's, so an R simulation gives slightly different digits.
- Look where the curve of two-of-three pumps crosses the curve of one pump: at R = 0.5, or 6931 h. Redundancy of this kind helps **short** missions. For long ones, three pumps of which two must work are worse than one.

The bar chart above is the pump group at the end of one month in the Workbench: with p = 0.90, the bars at 2 and 3 add to 0.972.

**The same in R:**

```r
station <- function(t) {
  pump <- exp(-t / 10000); valve <- exp(-t / 20000)
  pumps <- 3 * pump^2 * (1 - pump) + pump^3
  exp(-t / 50000) * pumps * (1 - (1 - valve)^2)
}
station(c(1000, 5000, 10000))               # 0.953, 0.566, 0.212
integrate(station, 0, Inf)                  # mean life, about 6798 h
```

For the simulation, `rexp(200000, 1/10000)` draws the lives of 200 000 pumps.

[[example: How many pumps, and how many are needed?]]

The number of working pumps is binomial. It starts at the station's group: 3 pumps, p = 0.90, at least 2 needed. P(X ≥ k) is **0.972**.

1. **Need all three**: set k to *3*. The group is now in series, and its reliability is 0.90³ = **0.729**.
2. **Need only one**: set k to *1*. Now it is parallel: 1 − 0.10³ = **0.999**.
3. **Buy a spare**: set n to *4* and k to *2*. The reliability is **0.9963**. For the original need of two pumps, the fourth pump cuts the chance of failure from 0.028 to 0.0037.
4. **Poor pumps**: set n back to *3*, k to *2*, and p to *0.4*. The group gives only **0.352**, less than one pump alone. Below p = 0.5, two-of-three makes things worse.

[[try: st.m17.pumps.try Trials SuccessProbability=0.05..0.99 K | AtLeast Mean figure=1]]
