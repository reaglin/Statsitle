---
id: st.m16.noise
title: Systems driven by noise
minutes: 60
objectives: [st.m16.o4]
builds-on: st.m16.brownian
example: st.m16.noise.eg
quiz: quizzes/m16-noise.json
reference: [noise-driven-systems]
terms: [Median, Lognormal distribution, Stochastic differential equation, Euler–Maruyama method, Geometric Brownian motion, Mean-reverting process]
---

# Systems driven by noise

An oven's controller pulls the temperature back toward 180 °C, while drafts and an uneven supply push it about. A culture of bacteria grows at a rate that changes from hour to hour. Both follow a rule with two parts: what the system does **on average** in the next moment, and what **chance** adds. This page shows how to write such a rule, and how to run it on a computer.

## An equation with noise in it

You may have met an equation such as dX/dt = 0.5(180 − X), which says how fast X changes at each value of X. Written for a short time Δt, it is: change in X ≈ 0.5(180 − X) × Δt. Now add noise:

change in X = a(X) × Δt + b(X) × ΔW.

- **a(X)** is the **drift**: the mean change per unit of time when the system is at X.
- **b(X)** is the size of the noise at X.
- **ΔW** is the change of a Wiener process in the time Δt (item 16.3): normal, with mean 0 and standard deviation **√Δt**, independent of everything before it.

For very short steps this is written **dX = a(X) dt + b(X) dW**, a **stochastic differential equation**. The Wiener process with drift is the simplest case: a = μ and b = σ, both constant.

Why not divide by dt and write dW/dt, a "rate of noise"? Because there is none. ΔW is about √Δt in size, so ΔW/Δt is about 1/√Δt, which grows without limit as Δt goes to 0. The path has no slope. The mathematics that gives the equation an exact meaning is called **stochastic calculus**. You do not need it to simulate the system.

## The Euler–Maruyama method

The equation is already a recipe. Start at X₀, choose a small Δt, and repeat:

**X_new = X + a(X) Δt + b(X) √Δt Z**, with Z a new standard normal number at each step.

This is the **Euler–Maruyama method**. Without noise it is Euler's method for an ordinary differential equation.

**By hand: the oven.** Let a(X) = 0.5(180 − X) per minute and b = 2 °C per √minute. Start at 170 °C with Δt = 0.25 minute, so √Δt = 0.5. Suppose that the three random numbers are 0.8, −1.2 and 0.4.

| Step | X before | Drift part: 0.5(180 − X) × 0.25 | Noise part: 2 × 0.5 × Z | X after |
|---|---|---|---|---|
| 1 | 170.00 | 1.25 | 0.80 | **172.05** |
| 2 | 172.05 | 0.99 | −1.20 | **171.84** |
| 3 | 171.84 | 1.02 | 0.40 | **173.26** |

The drift part becomes smaller as the oven comes closer to 180 °C. The noise part does not.

The method is an approximation, because it holds a(X) and b(X) constant during each step. Check it as you check any numerical method: halve Δt, run it again, and see whether the answer you need changes by more than the chance error of the simulation.

## A process that returns to a level

The oven is a **mean-reverting process** (the Ornstein–Uhlenbeck process):

dX = κ(θ − X) dt + σ dW.

θ is the level it returns to, κ (kappa, above 0) says how fast, and σ is the size of the noise. Unlike a Wiener process, its spread does **not** grow without limit. From a start at x₀:

- mean at time t = θ + (x₀ − θ)e^(−κt)
- variance at time t = σ²(1 − e^(−2κt))/(2κ)
- in the long run, normal with mean θ and standard deviation **σ/√(2κ)**

For the oven the long-run standard deviation is 2/√(2 × 0.5) = **2 °C**. So the temperature is between about 176 and 184 °C for 95 % of the time. A stronger pull (a larger κ) gives a narrower band.

[[illustration: m16-oven-paths; says Twelve simulated oven temperatures over 12 minutes. They start at 170 degrees Celsius, rise together, and then wander about 180 degrees inside a band from about 176 to 184 that no longer widens. The mean curve levels off at 180.; credit Drawn by Claude in Python]]

*The pull and the noise come into balance: after about 6 minutes the band keeps its width.*

## Growth with noise, and why the mean misleads

For bacteria, a price or a demand, both the growth and the noise are in proportion to the size of X:

dX = μX dt + σX dW.

This is **geometric Brownian motion**. The noise **multiplies** X, and multiplying is not like adding.

**By hand.** Each hour a culture either grows by 50 % or shrinks by 40 %, with probability ½ each. The mean factor is (1.5 + 0.6)/2 = **1.05**, so the mean over many cultures grows by 5 % an hour. But a typical culture has about as many good hours as bad ones, and one of each gives 1.5 × 0.6 = **0.90**. The typical culture **shrinks** by about 5 % an hour. Both are true. A few cultures with many good hours become very large, and they carry the mean.

In the continuous model the same thing happens. ln X(t) is a Wiener process with drift μ − σ²/2, so X(t) is **lognormal**, and

- mean of X(t) = x₀e^(μt)
- **median** of X(t) = x₀e^((μ − σ²/2)t)

The median stands for the typical path: at any one time, half of the paths are above it and half below. The term σ²/2 is the cost of the noise. If μ is above 0 but smaller than σ²/2, the mean grows while the typical path falls.

[[see-example: 1]]

## In Python and R

The Workbench does not simulate these systems: use Python or R. This is the oven, with 20,000 runs side by side.

```python
import numpy as np

theta, kappa, sigma = 180, 0.5, 2  # deg C, per min, deg C per root min
dt, n, paths = 0.01, 1200, 20_000  # 12 minutes in steps of 0.01 minute
rng = np.random.default_rng(16)
X = np.full(paths, 170.0)                    # every run starts at 170 deg C
for k in range(1, n + 1):
    dW = np.sqrt(dt) * rng.normal(size=paths)
    X = X + kappa * (theta - X) * dt + sigma * dW  # one Euler-Maruyama step
    if k in (400, 1200):
        t = k * dt
        mean = theta + (170 - theta) * np.exp(-kappa * t)
        sd = sigma * np.sqrt((1 - np.exp(-2 * kappa * t)) / (2 * kappa))
        print(f"t = {t:.0f} min: simulated mean {X.mean():.2f},",
              f"sd {X.std(ddof=1):.2f};",
              f"exact mean {mean:.2f}, sd {sd:.2f}")
```

It prints:

```text
t = 4 min: simulated mean 178.68, sd 1.96; exact mean 178.65, sd 1.98
t = 12 min: simulated mean 179.97, sd 2.00; exact mean 179.98, sd 2.00
```

The simulated mean and standard deviation agree with the formulas. After 12 minutes the start at 170 °C no longer matters.

```r
set.seed(16)  # R draws other numbers than Python
theta <- 180; kappa <- 0.5; sigma <- 2
dt <- 0.01; paths <- 20000
X <- rep(170, paths)
for (k in 1:1200) {
  dW <- sqrt(dt) * rnorm(paths)
  X <- X + kappa * (theta - X) * dt + sigma * dW   # one Euler-Maruyama step
}
mean(X); sd(X)                                # close to 180 and 2
```

## Common mistakes

- **Multiplying the noise by Δt.** The drift takes Δt and the noise takes √Δt.
- **Using one random number for the whole path.** Each step needs a new one.
- **Reporting only the mean** of a quantity that grows by multiplying. Give the median and a range as well.
- **Taking large steps.** With κΔt above 1, the oven's rule jumps past 180 °C in one step. Take a smaller step.
- **Reading one simulated path as a forecast.** It is one of many paths that could happen. Simulate many, and describe them.

## What to do next

The **Example** tab simulates the bacteria. The **Exercise** tab has questions on steps, long-run spread, and mean against median.

[[example: A culture that grows with noise]]

A culture starts at x₀ = **1.0 g/L**. Its growth rate is μ = **0.10 per hour** on average, with noise σ = **0.30 per √hour** (illustrative). What is its concentration after 10 hours? The simulation is done in Python or R:

```python
import numpy as np
from scipy import stats

x0, mu, sigma, T = 1.0, 0.10, 0.30, 10       # g/L, per h, per root h, h
n, paths = 1000, 20_000
dt = T / n
rng = np.random.default_rng(16)
X = np.full(paths, x0)
for k in range(n):
    X = X + mu * X * dt + sigma * X * np.sqrt(dt) * rng.normal(size=paths)

print(f"Simulated: mean {X.mean():.3f}, median {np.median(X):.3f},",
      f"P(below the start) {(X < x0).mean():.3f}")
m = np.log(x0) + (mu - sigma**2 / 2) * T     # ln X(T) is normal(m, s)
s = sigma * np.sqrt(T)
exact = stats.lognorm(s=s, scale=np.exp(m))
print(f"Exact:     mean {exact.mean():.3f}, median {exact.median():.3f},",
      f"P(below the start) {exact.cdf(x0):.3f}")
print(f"Share of runs that end below the mean: {(X < X.mean()).mean():.3f}")
```

It prints:

```text
Simulated: mean 2.757, median 1.739, P(below the start) 0.278
Exact:     mean 2.718, median 1.733, P(below the start) 0.281
Share of runs that end below the mean: 0.686
```

```r
set.seed(16)
x0 <- 1; mu <- 0.10; sigma <- 0.30; t_end <- 10; n <- 1000; dt <- t_end / n
X <- rep(x0, 20000)
for (k in 1:n) {
  Z <- rnorm(length(X))
  X <- X + mu * X * dt + sigma * X * sqrt(dt) * Z
}
mean(X); median(X); mean(X < x0)  # close to 2.72, 1.73 and 0.281
x0 * exp(mu * t_end)                          # exact mean, 2.718
x0 * exp((mu - sigma^2 / 2) * t_end)          # exact median, 1.733
```

[[illustration: m16-growth-paths; says Fifteen simulated cultures over 10 hours. Most stay below 4 grams per liter and one climbs above 10. The mean curve reaches 2.72, above the dashed median curve, which reaches 1.73.; credit Drawn by Claude in Python]]

**Read it.** The mean is 2.72 g/L and the median 1.73 g/L. More than two thirds of the cultures end **below the mean**, and 28 % end lower than they started. A plant that plans one batch from the mean will usually be disappointed. A plant that pools hundreds of independent batches will come close to it.

The figure below is the exact distribution of X(10): lognormal, where ln X has mean 0.10 × 10 − 0.30²/2 × 10 = **0.55** and standard deviation 0.30 × √10 = **0.9487**. It starts at x = 1.

1. P(X ≤ 1) = **0.2810**, the median is **1.733** and the mean **2.718**.
2. **More noise, σ = 0.5**: type −0.25 for the mean of ln X (0.10 × 10 − 0.5²/2 × 10) and 1.5811 for its standard deviation. The mean is still **2.718**, but the median falls to **0.779**, and **0.5628** of the cultures end below their start.
3. **Less noise, σ = 0.1**: type 0.95 and 0.3162. The median rises to **2.586**, close to the mean. With little noise the two tell the same story.

[[try: st.m16.culture.try LogMu LogSigma X=0..10 | AtMost Median Mean figure=1]]

[[example: How often is the oven too hot?]]

In the long run the oven's temperature is normal with mean 180 °C and standard deviation σ/√(2κ) = **2 °C**. A part is damaged above 183 °C.

1. P(X > 183) = **0.0668**: the oven is too hot about 7 % of the time.
2. **Double the pull**: κ = 1 gives 2/√2 = 1.414 °C. Type 1.414. P(X > 183) falls to **0.0169**.
3. **Halve the noise instead**: σ = 1 with κ = 0.5 gives 1 °C. Type 1. P(X > 183) falls to **0.0013**. Here, removing the cause of the noise helps more than a stronger controller.

[[try: st.m16.oven.try Sigma X=170..190 | AtMost MoreThan StandardDeviation figure=1]]
