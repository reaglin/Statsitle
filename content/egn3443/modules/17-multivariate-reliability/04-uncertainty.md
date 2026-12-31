---
id: st.m17.uncertainty
title: Uncertainty propagation
minutes: 60
objectives: [st.m17.o4]
builds-on: st.m17.reliability
example: st.m17.uncertainty.eg
quiz: quizzes/m17-uncertainty.json
reference: [uncertainty-propagation]
terms: [Standard uncertainty, Uncertainty propagation, Uncertainty budget]
---

# Uncertainty propagation

To find the density of a metal bar, you measure its mass, diameter and height, and calculate. Each measurement is a little uncertain, so the density is too. How uncertain, and which measurement is to blame? This item answers both, and then checks the answer by simulation.

## The first-order formula

The result is a function of the inputs, y = f(x₁, x₂, …). Each input has a **standard uncertainty** u(xᵢ): the standard deviation that describes how well its value is known. It may come from repeated readings (the standard error of their mean) or from a certificate or the smallest step of an instrument's display.

A small change in xᵢ changes y by about cᵢ times as much, where **cᵢ = ∂f/∂xᵢ** is the partial derivative at the measured values. For uncorrelated inputs, the variances cᵢ²u²(xᵢ) add:

u²(y) = c₁²·u²(x₁) + c₂²·u²(x₂) + …

This is **uncertainty propagation**, also called the propagation of error. It replaces f by its tangent at the measured values, so it needs a function that is nearly straight over the range of each input's uncertainty. It is exact for the standard deviation of a sum with constant coefficients.

If you have no derivative, change one input by u(xᵢ) and see how much y changes: that change is about cᵢ·u(xᵢ).

## Products and powers: work in relative uncertainties

When y is a product of powers, y = k·x₁ᵃ·x₂ᵇ …, the formula becomes simple. With the relative uncertainty u(x)/x of each input,

(u(y)/y)² = a²·(u(x₁)/x₁)² + b²·(u(x₂)/x₂)² + …

A square counts double. A division counts the same as a multiplication, because the power −1 is squared too.

**By hand.** A cylinder has mass m = 265.0 g, diameter d = 25.00 mm and height h = 200.0 mm, with standard uncertainties 0.5 g, 0.05 mm and 0.1 mm. Its density is

ρ = 4m/(π·d²·h) = 4 × 0.2650/(π × 0.02500² × 0.2000) = **2699 kg/m³**.

| Input | u(x)/x | Power | Power × u(x)/x, without its sign | Squared | Share |
|---|---|---|---|---|---|
| m | 0.189 % | 1 | 0.189 % | 0.0356 | 18 % |
| d | 0.200 % | −2 | 0.400 % | 0.1600 | 81 % |
| h | 0.050 % | −1 | 0.050 % | 0.0025 | 1 % |
| | | | sum | 0.1981 | 100 % |

The relative uncertainty is √0.1981 = 0.445 %, so u(ρ) = 0.00445 × 2699 = **12 kg/m³**. Report ρ = 2699 kg/m³ with a standard uncertainty of 12 kg/m³. Many reports give an **expanded uncertainty** U = 2u, here 24 kg/m³. If the result is about normal, ρ ± U covers about 95 %.

The table is an **uncertainty budget**. It shows where to spend effort: the diameter gives 81 % of the variance. A better balance would change almost nothing; a better micrometer would.

## Correlated inputs

Two inputs often share an error: two temperatures read with the same thermometer, two lengths with the same caliper. Then a covariance term belongs in the sum, as in the variance of a sum (item 17.1). For two inputs with correlation r,

u²(y) = c₁²u₁² + c₂²u₂² + 2·c₁·c₂·r·u₁·u₂.

**By hand.** One gauge reads the pressure before and after a filter: 352 and 318 kPa, each with u = 2 kPa. The drop is 34 kPa, and c₁ = 1, c₂ = −1.

- **If the two were uncorrelated**, u = √(4 + 4) = **2.8 kPa**.
- The gauge's calibration error is in both readings, so r = 0.8 is assumed here: u = √(4 + 4 − 2 × 0.8 × 4) = √1.6 = **1.3 kPa**.

For a difference, a shared error partly cancels. For a sum it builds up. So ignoring a correlation can make the result look worse or better than it is.

## A check: Monte Carlo

The **Monte Carlo method** needs no derivatives. Draw each input at random from its distribution, calculate y, and repeat many times. The standard deviation of the y values is u(y), and their percentiles give an interval. It needs a distribution for each input, not only a u.

The two methods agree when f is nearly straight over the uncertainties. When it is not, trust the simulation, if it has many draws and the right distributions for the inputs. Take y = x² with x = 10 and u(x) = 3, normal. The first-order formula gives y = 100 and u = 2 × 10 × 3 = 60. The exact mean is 10² + 3² = **109**, and the exact standard deviation is **61.3**; the distribution is skewed, so ±2u is not a 95 % interval. With u(x) = 0.3, the difference is far too small to matter.

Neither method finds an error that you left out. A wrong formula or a forgotten input gives a small, wrong uncertainty.

[[see-example: 1]]

## In Python and R

This is done in Python or R (item 0.2 shows where to run a program). The density again, with derivatives by small steps and a simulation:

```python
import numpy as np

def density(m, d, h):
    return 4 * m / (np.pi * d**2 * h)

x = np.array([0.2650, 0.02500, 0.2000])   # kg, m, m
u = np.array([0.0005, 0.00005, 0.0001])   # standard uncertainties
y = density(*x)
c = np.zeros(3)                        # partial derivatives
for i in range(3):
    step = np.zeros(3)
    step[i] = u[i]
    c[i] = (density(*(x + step)) - density(*(x - step))) / (2 * u[i])
parts = (c * u)**2
print("Density:", y.round(1), "kg/m^3")
print("u:", np.sqrt(parts.sum()).round(1), "kg/m^3")
print("Shares in %:", (100 * parts / parts.sum()).round(1))

rng = np.random.default_rng(17)           # a fixed seed: same draws
draws = density(*(rng.normal(x[i], u[i], 200_000) for i in range(3)))
print("Monte Carlo mean:", draws.mean().round(1))
print("Monte Carlo u:", draws.std(ddof=1).round(1))
print("Middle 95 %:", np.percentile(draws, [2.5, 97.5]).round(0))
```

```text
Density: 2699.3 kg/m^3
u: 12.0 kg/m^3
Shares in %: [18.  80.8  1.3]
Monte Carlo mean: 2699.3
Monte Carlo u: 12.0
Middle 95 %: [2676. 2723.]
```

```r
density_of <- function(m, d, h) 4 * m / (pi * d^2 * h)
x <- c(0.2650, 0.02500, 0.2000); u <- c(0.0005, 0.00005, 0.0001)
y <- density_of(x[1], x[2], x[3])
power <- c(1, -2, -1)
u_rel <- sqrt(sum((power * u / x)^2))
c(y, y * u_rel)                              # 2699.3 and 12.0
(power * u / x)^2 / u_rel^2                  # the shares
set.seed(17); N <- 200000
draws <- density_of(rnorm(N, x[1], u[1]), rnorm(N, x[2], u[2]),
                    rnorm(N, x[3], u[3]))
c(mean(draws), sd(draws))            # R's own draws: about the same
```

R's random numbers differ from Python's, so its simulated values agree only to about three figures.

**In the Workbench**, *Continuous distribution* answers the next question: with this uncertainty, how likely is the true value to be inside a limit (the second example)?

## Common mistakes

- **Adding uncertainties instead of squares.** 3 and 4 combine to 5, not 7, when they are uncorrelated.
- **Adding relative uncertainties for a sum.** Relative uncertainties are for products and powers; for sums, use the uncertainties themselves.
- **Forgetting the power.** A diameter in d² counts twice.
- **Assuming no correlation** for readings from one instrument.
- **Too many digits.** Give the uncertainty one or two significant figures, and round the result to the same decimal place.

## What to do next

On the **Exercise** tab, find the uncertainty of a resistance from a voltage and a current, say which input dominates, and see what a correlation changes.

[[example: The heat carried by cooling water]]

**The question.** Water carries heat from a motor: P = ṁ·c·(T₂ − T₁). The flow is ṁ = 0.250 kg/s (u = 0.003), the specific heat is c = 4180 J/(kg·K) (u = 10), and the inlet and outlet temperatures are 20.0 and 28.0 °C (u = 0.2 °C each). Both temperatures are read with the same thermometer, and most of its error is a calibration error that both share: r = 0.9 is assumed. How uncertain is P? The values are illustrative.

**The program.** It puts the four uncertainties and the correlation into a covariance matrix V. In matrix form the formula is u²(P) = c·V·cᵀ, with c the row of partial derivatives.

```python
import numpy as np

def heat(flow, cp, t_in, t_out):
    return flow * cp * (t_out - t_in)                    # watts

x = np.array([0.250, 4180, 20.0, 28.0])
u = np.array([0.003, 10, 0.2, 0.2])
# the derivatives of P with respect to each input
sens = np.array([4180 * 8, 0.250 * 8, -0.250 * 4180, 0.250 * 4180])
print("P:", heat(*x), "W")
print("Each |c|*u:", np.abs(sens * u).round(1), "W")

for r in (0.0, 0.9):
    corr = np.eye(4)
    corr[2, 3] = corr[3, 2] = r        # the two temperatures
    V = corr * np.outer(u, u)          # covariance matrix of the inputs
    first_order = np.sqrt(sens @ V @ sens)
    rng = np.random.default_rng(17)
    draws = heat(*rng.multivariate_normal(x, V, 200_000).T)
    print("r =", r, " first-order u:", first_order.round(1),
          " Monte Carlo u:", draws.std(ddof=1).round(1), "W")
```

```text
P: 8360.0 W
Each |c|*u: [100.3  20.  209.  209. ] W
r = 0.0  first-order u: 312.8  Monte Carlo u: 313.3 W
r = 0.9  first-order u: 138.6  Monte Carlo u: 138.4 W
```

[[illustration: m17-heat-monte-carlo; says Two bell-shaped histograms of simulated heat, both centered at 8,360 watts. The one for uncorrelated thermometer readings is wide, from about 7,500 to 9,200 watts. The one for a correlation of 0.9 is less than half as wide.; credit Drawn by Claude in Python]]

**The reading.**

- P = **8360 W**. Treated as uncorrelated, the temperatures give the largest contributions, 209 W each, and u is about **313 W** (3.7 %).
- With the shared error, most of the thermometer's contribution cancels in the difference: u falls to about **139 W** (1.7 %), less than half.
- The budget changes too. The flow meter's 100 W is now the largest part. With r = 0, you would have bought a better thermometer. With r = 0.9, a better flow meter is the first choice.
- The simulation gives the same uncertainties to within about 1 W, so the first-order formula is good enough here. The value of r is an assumption, and the report should say so.

**Using the result.** The design needs at least 8000 W. With mean 8360 W and u = 139 W, a normal distribution gives P(X > 8000) = **0.995**. This is the picture in the Workbench, with the area beyond 8000 W left unshaded:

[[figure: st.m17.uncertainty.eg 1]]

**The same in R:** with the same `sens` and `corr`, `V <- corr * outer(u, u)`, and `sqrt(t(sens) %*% V %*% sens)` is the first-order line.

[[example: Is the density inside the supplier's limits?]]

The cylinder's density is 2699 kg/m³ with a standard uncertainty of 12 kg/m³. A supplier states that this alloy lies between 2680 and 2720 kg/m³. Describe what is known about the density by a normal distribution. The shaded area is the chance that the true value lies inside the limits: **0.9033**.

1. **A better micrometer.** Halving the uncertainty of the diameter brings the standard uncertainty to about *7.5* kg/m³. The chance rises to **0.9918**.
2. **A result near a limit.** Move the mean to *2715* with σ back at 12. The chance is only **0.6598**, although the measured value is inside the limits.
3. **A result on the limit.** Move the mean to *2720*. The chance is **0.4996**: a value on the limit says almost nothing about which side the truth is on.

[[try: st.m17.density.try Mu=2670..2730 Sigma=3..25 | Between StandardDeviation figure=1]]
