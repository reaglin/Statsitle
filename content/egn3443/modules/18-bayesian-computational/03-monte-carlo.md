---
id: st.m18.monte-carlo
title: Monte Carlo simulation
minutes: 55
objectives: [st.m18.o3]
builds-on: st.m18.likelihood
quiz: quizzes/m18-monte-carlo.json
reference: [monte-carlo]
terms: [Monte Carlo simulation, Random seed, Tolerance stack, Standard error, Lognormal distribution]
---

# Monte Carlo simulation

Three spacers must fit in a slot. Each dimension varies a little from part to part. What share of assemblies will not go together? If every dimension is normal, a formula answers. If one of them is not, or if the parts combine in a complicated way, there may be no formula. **Monte Carlo simulation** answers both: let the computer build many assemblies from random dimensions, and count. Item 3.3 estimated π this way. This page uses it for design, and asks how good the answer is.

## The method

1. **Model**: write the output as a function of the inputs, for example clearance = slot − (spacer 1 + spacer 2 + spacer 3).
2. **Inputs**: give each input a distribution, from data or from the drawing, and say which inputs depend on each other.
3. **Draw** one value of every input and work out the output. Repeat N times.
4. **Summarize** the N outputs: the share that fail, the mean, a percentile.
5. **Report** the standard error with the answer.

The computer's random numbers come from a formula that starts from a **random seed**. The same seed gives the same draws, so a result can be checked by someone else.

## How good is the answer?

A Monte Carlo answer is a sample statistic, so it has a standard error (Module 6). Take N independent draws.

- **A mean** ȳ of the outputs: SE = s/√N, with s the standard deviation of the outputs.
- **A probability** p̂, the share of draws in which the event happened: SE = √(p̂(1 − p̂)/N).

The answer is usually (about 95 % of the time) within 2 standard errors of the value that endless draws would give. The error falls as **1/√N**: 100 times the draws give one tenth of the error.

**Choosing N.** Turn the formula around. To know p within ±E with 95 % confidence, use

N = 1.96² · p(1 − p)/E²,

with a rough p from a first short run.

## A case by hand

A first run of 1000 draws has 10 failures: p̂ = 0.010, and SE = √(0.010 × 0.990/1000) = **0.0031**. The answer "about 1 %" could be 0.4 % or 1.6 %. To know p within ±0.001:

N = 1.96² × 0.010 × 0.990/0.001² = **38 032** draws. Use 40 000 or more.

Small probabilities need many draws, because only the failures carry the information. A useful rule is that the relative error SE/p̂ is about 1/√(number of failures): 100 failures give about 10 %.

## The example: a tolerance stack

A **tolerance stack** adds up the variation of parts that sit side by side. Three spacers have thickness 10.00 mm with standard deviation 0.03 mm. The slot is 30.15 mm wide with standard deviation 0.04 mm. All are normal and independent. An assembly fails when its clearance is below zero.

**The known answer first.** Clearance has mean 30.15 − 30.00 = 0.15 mm and variance 3 × 0.03² + 0.04² = 0.0043, so its standard deviation is 0.0656 mm (variances of independent parts add). It is normal, so P(clearance < 0) = P(Z < −0.15/0.0656) = P(Z < −2.29) = **0.0111**.

## In Python and R

The Workbench's **Simulation** runs a fixed list of experiments (coins, dice, cards, darts, sample means and intervals). A model of your own needs Python or R (item 0.2).

```python
import numpy as np
from scipy import stats
rng = np.random.default_rng(18)                      # the seed
N = 1_000_000
def report(name, clearance):
    p = (clearance < 0).mean()
    print(f"{name}: {p:.5f}, SE {(p * (1 - p) / N)**0.5:.5f}")
slot = rng.normal(30.15, 0.04, N)
stack = rng.normal(10, 0.03, (N, 3)).sum(axis=1)     # three spacers for each assembly
report("normal spacers", slot - stack)
print("formula", round(stats.norm.cdf(-0.15 / 0.0043**0.5), 5))
flat = rng.uniform(9.95, 10.05, (N, 3)).sum(axis=1)  # spacers anywhere within +/- 0.05 mm
report("uniform spacers", slot - flat)
print("normal formula with their sd", round(stats.norm.cdf(-0.15 / (3 * 0.1**2 / 12 + 0.04**2)**0.5), 5))
```

```text
normal spacers: 0.01121, SE 0.00011
formula 0.01108
uniform spacers: 0.00852, SE 0.00009
normal formula with their sd 0.00957
```

```r
set.seed(18); N <- 1e6
slot <- rnorm(N, 30.15, 0.04)
stack <- rnorm(N, 10, 0.03) + rnorm(N, 10, 0.03) + rnorm(N, 10, 0.03)
p <- mean(slot - stack < 0); c(p, sqrt(p * (1 - p) / N))   # about 0.0111, SE 0.0001
flat <- runif(N, 9.95, 10.05) + runif(N, 9.95, 10.05) + runif(N, 9.95, 10.05)
mean(slot - flat < 0)                                      # about 0.0085
```

**Check, then trust.** The first model has a formula, and the simulation agrees with it within 2 standard errors (0.01121 against 0.01108, SE 0.00011). So the program is probably right. Then change one line for the case with no simple formula: spacers spread evenly between 9.95 and 10.05 mm. About 0.85 % fail. The normal formula with the same standard deviations says 0.96 %, about ten standard errors away.

R draws other random numbers, so its last digits differ. Two correct programs should agree within about 3 standard errors.

[[illustration: m18-monte-carlo-error; says The running estimate of the failure probability against the number of draws on a logarithmic scale. It wanders widely below 1000 draws and settles on the line at 0.0111, mostly inside a band of two standard errors that narrows as the draws grow.; credit Drawn by Claude in Python]]

## What more draws cannot fix

The standard error covers only the randomness of the draws. It says nothing about a wrong model: a distribution chosen by guess, or inputs treated as independent when they move together. If one tool cuts all three spacers and wears, the three thicknesses rise together and the clearance varies more. A million draws of a wrong model give a precise wrong answer. Change the doubtful inputs and see how much the answer moves.

## Common mistakes

- **Reporting the answer without its standard error**, or with six digits when only two are known.
- **Too few draws for a rare event.** With 0 failures in 1000 draws, p could still be 0.3 %.
- **Drawing once and using the value for every trial.** Each trial needs its own draw of every input.
- **Putting the mean inputs into the function** and calling the result the mean output. For a curved function the two differ (Exercise, question 6).
- **No check against a case with a known answer.**

## What to do next

[[see-example: 1]]

On the **Exercise** tab, find standard errors by hand and run two simulations of your own.

[[example: Strength against load]]

A bracket fails when its load is higher than its strength. The strength is normal with mean 400 MPa and standard deviation 25 MPa. The load is **lognormal** (item 21.1): its median is 280 MPa, and the standard deviation of its logarithm is 0.12, so it has a long right tail (illustrative values). The curve is the load's distribution. The shaded part is the share of loads below 400 MPa, the mean strength:

[[figure: st.m18.load.eg 1]]

The two are independent. No simple formula gives P(load > strength), so simulate.

```python
import numpy as np
from scipy import stats
rng = np.random.default_rng(18)
N = 1_000_000
strength = rng.normal(400, 25, N)
load = rng.lognormal(np.log(280), 0.12, N)
fails = load > strength
p = fails.mean()
print("failures", int(fails.sum()), f" p {p:.5f}  SE {(p * (1 - p) / N)**0.5:.5f}")
z = (400 - load.mean()) / np.hypot(25, load.std())
print("if the load were normal", round(stats.norm.sf(z), 5))
```

```text
failures 4645  p 0.00464  SE 0.00007
if the load were normal 0.00259
```

```r
set.seed(18); N <- 1e6
strength <- rnorm(N, 400, 25); load <- rlnorm(N, log(280), 0.12)
p <- mean(load > strength)
c(p, sqrt(p * (1 - p) / N))                                   # about 0.0046, SE 0.00007
pnorm(-(400 - mean(load)) / sqrt(25^2 + var(load)))           # about 0.0026
```

[[illustration: m18-load-strength; says Two histograms on one stress axis. The load rises to a peak near 275 MPa and has a long right tail. The strength is centered on 400 MPa. The tails overlap between about 330 and 420 MPa.; credit Drawn by Claude in Python]]

1. **Read the answer.** About **0.46 %** of brackets fail, with a standard error of 0.007 %. Four or five brackets in a thousand.
2. **See what the tail does.** A normal load with the same mean and standard deviation gives **0.26 %**, a little more than half. The long right tail of the load makes the difference, and it is easy to miss in a formula.
3. **Change the design.** In your own copy, raise the mean strength to 420 MPa and run it again. Then compare the gain with the cost of the stronger steel.

[[example: The error falls slowly]]

The darts of item 3.3 have a known answer, π, so you can watch the error. It starts with **400 darts** and seed 18: the estimate of π is **3.1900**, off by 0.05.

1. **Read the expected error.** The estimate is 4p̂, so its SE is 4·√(0.785 × 0.215/N). For 400 darts this is 0.082.
2. **Change the trials to 40 000**, a hundred times as many. The SE falls to one tenth, 0.0082. The estimate is now **3.1454**, off by 0.004.
3. **Move the seed** with 400 darts. The answers change from run to run by about the size of the standard error.

[[try: st.m18.darts.try Trials Seed=1..40 | Occurrences ExperimentalProbability Difference PiEstimate figure=1]]
