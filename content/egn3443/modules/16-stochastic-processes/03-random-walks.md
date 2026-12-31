---
id: st.m16.brownian
title: Random walks and Brownian motion
minutes: 55
objectives: [st.m16.o3]
builds-on: st.m16.poisson
example: st.m16.brownian.eg
quiz: quizzes/m16-brownian.json
reference: [brownian-motion]
terms: [Random walk, Wiener process, Independent increments, Drift rate]
---

# Random walks and Brownian motion

A small robot measures how far it has gone by counting the turns of its wheels. Each meter adds a small error, a little too long or a little too short. After 100 meters, how wrong can the robot's position be? The errors do not cancel completely, and they do not all add up in one direction either. This page finds how such a sum of random steps grows.

## The random walk

Let each step be +1 mm or −1 mm with probability ½, independent of the others. The position after n steps, **Sₙ** (starting from S₀ = 0), is a **random walk**.

**One step** has mean 0 and variance ½(1)² + ½(−1)² = 1 mm². The steps are independent, so their variances add:

- mean of Sₙ = 0
- variance of Sₙ = n × 1 = n mm²
- standard deviation of Sₙ = **√n** mm

**Check it by hand for n = 4.** There are 2⁴ = 16 equally likely walks. They end at −4, −2, 0, 2 and 4 mm in 1, 4, 6, 4 and 1 of the cases. The mean is 0, and the variance is (1 × 16 + 4 × 4 + 6 × 0 + 4 × 4 + 1 × 16)/16 = 64/16 = **4**, as the rule says.

After 100 steps the standard deviation is √100 = **10 mm**. That is not 0, and it is far below the 100 mm of the worst case. To double the typical error, the robot must go **four** times as far.

For large n the central limit theorem (item 6.3) says that Sₙ is approximately normal. So about 95 % of the robots are within 1.96 × 10 ≈ 20 mm after 100 steps.

## From steps to a continuous path

Now make the steps smaller and more frequent. Take a step every Δt units of time, and make its size **±√Δt**. By time t there have been t/Δt steps, each with variance Δt, so the variance is (t/Δt) × Δt = **t**, whatever Δt is. With this size of step the variance stays the same as Δt goes to 0. (A step of ±Δt would give a variance that goes to 0.)

[[illustration: m16-walk-to-wiener; says Three random walks from time 0 to 1. The first has 10 steps of plus or minus 0.316, the second 100 steps of 0.1, the third 2000 steps of 0.0224. The path turns from a zigzag of straight lines into a rough, unbroken curve.; credit Drawn by Claude in Python]]

*The same rule with smaller and smaller steps. The step size is the square root of the time per step.*

What the walk approaches is the **Wiener process** W(t), also called **Brownian motion** after the botanist Robert Brown, who in 1827 watched tiny particles from pollen move about at random in water. It has four properties (Ross, Chapter 10):

1. **W(0) = 0.**
2. **Independent increments**: the changes over intervals that do not overlap are independent.
3. **Normal increments**: the change from time s to time t is normal with mean 0 and **variance t − s**.
4. **The path is continuous**: it has no jumps, although it is too rough to have a slope anywhere.

So W(t) is normal with mean 0 and standard deviation √t.

## Drift and size: a model for engineering

Real quantities have units, a size of noise, and often a trend. The **Wiener process with drift** is

X(t) = x₀ + μt + σW(t).

- **x₀** is the start.
- **μ** is the **drift rate**, the mean change per unit of time.
- **σ** is the size of the noise, in units per **square root** of time (such as kPa per √month).

At a fixed time t, X(t) is normal with

mean x₀ + μt and standard deviation **σ√t**.

**By hand.** A pressure transmitter reads correctly on the day of calibration. After that its error has drift μ = 0.02 kPa per month and noise σ = 0.05 kPa per √month (illustrative). After 16 months:

- mean error = 0.02 × 16 = **0.32 kPa**
- standard deviation = 0.05 × √16 = 0.05 × 4 = **0.20 kPa**
- P(error above 0.5 kPa) = P(Z > (0.5 − 0.32)/0.20) = P(Z > 0.9) = **0.184**

**Drift wins in the end.** The mean grows with t, and the noise only with √t. The mean is 2 standard deviations from zero when 0.02t = 2 × 0.05√t, which gives √t = 5 and t = **25 months**. Before that time, one instrument's record may not show clearly that there is a drift at all.

[[illustration: m16-transmitter-drift; says Fifteen simulated paths of the reading error over 16 months, wandering up and down inside a band that widens. The mean is a straight line that rises to 0.32 kPa, and the 95 percent band at 16 months goes from about minus 0.07 to 0.71 kPa.; credit Drawn by Claude in Python]]

*Fifteen transmitters with the same drift and the same noise. The band widens as √t.*

## In Python and R

The Workbench does not draw random paths, so the simulation is done in Python or R. In code, a Wiener process is a sum of normal steps. **The standard deviation of each step is √Δt.**

```python
import numpy as np

rng = np.random.default_rng(16)
# 20,000 walks of 100 steps, in mm
steps = rng.choice([-1, 1], size=(20_000, 100))
walks = steps.cumsum(axis=1)
for n in [25, 100]:
    s = walks[:, n - 1]
    print(f"Walk, n = {n}: mean {s.mean():.2f}, sd {s.std(ddof=1):.2f},",
          f"theory sd {np.sqrt(n):.0f}")

dt = 0.01  # a Wiener process on 0 to 4
# The sd of a step is sqrt(dt), not dt
dW = rng.normal(0, np.sqrt(dt), size=(20_000, 400))
W = dW.cumsum(axis=1)
for t in [1, 4]:
    w = W[:, round(t / dt) - 1]
    print(f"W({t}): mean {w.mean():.3f}, variance {w.var(ddof=1):.3f}")
# W(2) - W(0) and W(4) - W(2)
first, second = W[:, 199], W[:, 399] - W[:, 199]
r = np.corrcoef(first, second)[0, 1]
print(f"Correlation of the two increments: {r:.3f}")
```

It prints:

```text
Walk, n = 25: mean 0.03, sd 5.02, theory sd 5
Walk, n = 100: mean 0.16, sd 9.96, theory sd 10
W(1): mean 0.010, variance 0.986
W(4): mean 0.021, variance 4.036
Correlation of the two increments: 0.013
```

The variance of W(t) is close to t, and the changes over the first half and the second half are almost uncorrelated, as independent increments must be.

```r
set.seed(16)  # R draws other numbers than Python
steps <- matrix(sample(c(-1, 1), 5000 * 100, replace = TRUE), nrow = 5000)
sd(rowSums(steps))                            # close to 10

dt <- 0.01                                    # a Wiener process on 0 to 4
dW <- matrix(rnorm(5000 * 400, 0, sqrt(dt)), nrow = 5000)
W4 <- rowSums(dW)
mean(W4); var(W4)                             # close to 0 and 4
W2 <- rowSums(dW[, 1:200])
cor(W2, W4 - W2)                              # close to 0
```

[[see-example: 1]]

## In the Workbench

For **one fixed time**, no simulation is needed. Use *Continuous distribution* with the normal family. Set μ to x₀ + μt and σ to σ√t, and enter your limit as x.

## Common mistakes

- **Letting the standard deviation grow with t.** The variance grows with t, and the standard deviation with √t.
- **Giving each step the standard deviation Δt** in a program, in place of √Δt. The noise then disappears as the steps get smaller.
- **Expecting a walk to return to zero because its mean is zero.** The mean of all the paths is zero. One path has no pull back: from where it is now, it wanders with mean change 0.
- **Confusing "above the limit at 16 months" with "above it at some time in the 16 months".** The second is more likely (see the Example).
- **Using this model for errors that are related**, such as a wheel that is always 1 % too large. That error grows with the distance and not with its square root.

## What to do next

On the **Exercise** tab, an underwater vehicle loses track of its position while it cannot receive GPS. Find the mean, the standard deviation and one probability, and answer questions about random walks.

[[example: A transmitter that drifts]]

The Learn page's transmitter: drift 0.02 kPa per month, noise 0.05 kPa per √month, 16 months. The program simulates 20,000 of them and compares the last reading with the exact normal distribution. This is done in Python or R:

```python
import numpy as np
from scipy import stats

mu, sigma = 0.02, 0.05  # kPa per month, kPa per root month
T, n, paths = 16, 160, 20_000
dt = T / n
rng = np.random.default_rng(16)
dX = mu * dt + sigma * np.sqrt(dt) * rng.normal(size=(paths, n))
X = dX.cumsum(axis=1)                        # the reading error starts at 0

end = X[:, -1]
print(f"Simulated: mean {end.mean():.3f}, sd {end.std(ddof=1):.3f},",
      f"P(error > 0.5) {(end > 0.5).mean():.4f}")
mean, sd = mu * T, sigma * np.sqrt(T)
print(f"Exact:     mean {mean:.3f}, sd {sd:.3f},",
      f"P(error > 0.5) {stats.norm.sf(0.5, mean, sd):.4f}")
ever = (X.max(axis=1) > 0.5).mean()
print(f"P(above 0.5 at some time in the 16 months): {ever:.4f} simulated")
```

It prints:

```text
Simulated: mean 0.322, sd 0.199, P(error > 0.5) 0.1842
Exact:     mean 0.320, sd 0.200, P(error > 0.5) 0.1841
P(above 0.5 at some time in the 16 months): 0.2319 simulated
```

```r
set.seed(16)
mu <- 0.02; sigma <- 0.05; t_end <- 16; n <- 160; dt <- t_end / n
end <- replicate(5000, sum(mu * dt + sigma * sqrt(dt) * rnorm(n)))
mean(end); sd(end); mean(end > 0.5)  # close to 0.32, 0.20 and 0.184
# Exact, 0.1841
pnorm(0.5, mu * t_end, sigma * sqrt(t_end), lower.tail = FALSE)
```

**Read the last line of the output.** About 23 % of the transmitters go above 0.5 kPa at **some** time in the 16 months, but only 18 % are above it **at** 16 months. Some went over the limit and came back. If the limit must hold all the time, the first number is the one that counts. (The program looks 10 times a month. The exact value for a path watched without a break is a little higher, 0.246.)

The figure below has the exact distribution of the error at 16 months: normal with mean 0.32 and standard deviation 0.20, and x = 0.5.

1. P(X > 0.5) = **0.1841** at the start.
2. **After 4 months**: set the mean to 0.08 and the standard deviation to 0.1. P(X > 0.5) falls to about **0.00001**.
3. **After 36 months**: set the mean to 0.72 and the standard deviation to 0.3. P(X > 0.5) is **0.768**. By then most of these instruments are above the limit.

[[try: st.m16.transmitter.try Mu=0..1 Sigma=0.05..0.5 X=-0.5..1.5 | AtMost MoreThan Mean StandardDeviation figure=1]]

[[example: Twenty steps, counted exactly]]

For a walk with few steps you need no approximation. If U of n steps go up, the position is U − (n − U) = 2U − n, and U is **binomial**. For the robot after n = 20 steps, "at +6 mm or more" means 2U − 20 ≥ 6, so U ≥ 13.

1. It starts at n = 20, p = 0.5 and k = 12. P(U > 12) = **0.1316**: about 13 % of the walks end at +6 mm or beyond.
2. **Compare the normal approximation.** The standard deviation is √20 = 4.47 mm. The walk ends only on even numbers, so the limit lies halfway between 4 and 6: P(Z > 5/4.47) = **0.1318**. The two agree.
3. **Give the walk a drift**: set p to 0.55, a wheel that is slightly more likely to read long. The mean number of steps up is 11, so the mean position is +2 mm, and P(U > 12) rises to **0.2520**.

[[try: st.m16.walk.try Trials=5..60 SuccessProbability=0.3..0.7 K=0..40 | AtMost MoreThan Mean StandardDeviation figure=1]]
