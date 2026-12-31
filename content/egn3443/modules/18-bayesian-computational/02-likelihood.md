---
id: st.m18.likelihood
title: Maximum likelihood
minutes: 60
objectives: [st.m18.o2]
builds-on: st.m18.bayesian
quiz: quizzes/m18-likelihood.json
reference: [maximum-likelihood]
terms: [Maximum likelihood, Log-likelihood, Observed information, Likelihood function, Censoring, Exponential distribution, Weibull distribution]
---

# Maximum likelihood

Module 5 fitted a Weibull distribution to the lives of pump seals, and said that the program chose the parameters by **maximum likelihood**: the values that make the likelihood of the observed data largest. This page shows how that works. It also shows what the method can do that an average cannot: use parts that were still running when a test ended.

## The likelihood

Take a model with a parameter θ (theta) and data x₁, …, xₙ that are independent. The **likelihood function** is the probability (or, for a continuous variable, the density) of the observed data, read as a function of θ:

L(θ) = f(x₁; θ) · f(x₂; θ) · … · f(xₙ; θ).

The data are fixed; θ varies. The maximum-likelihood estimate θ̂ is the θ that makes L largest.

A product of many small numbers soon becomes too small for a computer. The **log-likelihood** ℓ(θ) = ln L(θ) is a sum instead, and it peaks at the same θ, because the logarithm always rises when its argument rises. (Here ln is the natural logarithm.)

## A case by hand: the exponential

Five relays failed after 120, 340, 80, 460 and 200 hours. Model the life as exponential with rate λ, so the density is f(x) = λe^(−λx).

1. **Log-likelihood**: ℓ(λ) = n·ln λ − λ·Σxᵢ = 5·ln λ − 1200λ.
2. **Set the slope to zero**: dℓ/dλ = n/λ − Σxᵢ = 0.
3. **Solve**: λ̂ = n/Σxᵢ = 5/1200 = **0.00417 per hour**, which is 1/x̄.

The estimated mean life is 1/λ̂ = 240 hours. The maximum-likelihood estimate of a function of θ is that function of θ̂.

The same three steps give other familiar estimates:

- **Poisson** counts: λ̂ = x̄. Counts of 2, 0, 3, 1 and 4 flaws give λ̂ = 10/5 = 2.0.
- **Normal** data: μ̂ = x̄ and σ̂ = √(Σ(xᵢ − x̄)²/**n**).

**Why n and not n − 1?** Maximum likelihood asks only which σ makes the likelihood largest, and the answer divides by n. The sample standard deviation s divides by n − 1, because the deviations are taken from x̄, which sits in the middle of the data, and not from the true μ. This makes them a little too small. So σ̂² is too low on average, by the factor (n − 1)/n. For 9.8, 10.0, 10.1, 10.3 and 10.3 mm, Σ(xᵢ − x̄)² = 0.18, so σ̂ = √(0.18/5) = 0.190 and s = √(0.18/4) = 0.212. With 100 values the difference is only 0.5 %.

## A standard error from the curve

A sharp peak means that values near θ̂ fit much better than values farther away. A flat peak means that many values fit almost as well. The **observed information** measures the sharpness: I = −ℓ″(θ̂), minus the second derivative at the peak. Then

SE(θ̂) = 1/√I, and θ̂ ± 1.96·SE is an approximate 95 % interval.

For the exponential, ℓ″ = −n/λ², so SE = λ̂/√n. For the relays this is 0.00417/√5 = **0.0019**, almost half of the estimate. For Poisson counts SE = √(λ̂/n), and for the normal mean SE = σ̂/√n.

These are **large-sample** results. They need independent data, a model that is right, and a peak that is not at the edge of the possible values. With five relays the interval is rough.

[[illustration: m18-loglikelihood; says Two log-likelihood curves for the failure rate, both with their peak at 0.00417 per hour. The curve for 50 relays falls away steeply on both sides. The curve for 5 relays is much flatter.; credit Drawn by Claude in Python]]

## Censored lifetimes

A life test usually ends before everything has failed. A part that is still running at 500 hours has a life *longer* than 500 hours, and nothing more is known. This is right **censoring**. Two shortcuts are tempting, and both are wrong:

- **Leave the survivors out.** The longest lives are lost, and the estimate is too short.
- **Count 500 hours as a failure time.** This also pretends that good parts failed.

The likelihood uses exactly what is known. A failed part gives its density f(x). A part running at time c gives the probability of lasting that long, R(c) = P(X > c):

L(θ) = Π f(xᵢ; θ) × Π R(cⱼ; θ), the first product over the failures, the second over the running parts.

For the exponential, R(c) = e^(−λc), and the answer is simple: **λ̂ = failures / total time on test**. Suppose three more relays were still running at 500 hours. The total time is 1200 + 3 × 500 = 2700 hours, with 5 failures.

| What is done with the 3 running relays | Mean life |
|---|---|
| Left out | 1200/5 = 240 h |
| Counted as failures at 500 h | 2700/8 = 338 h |
| **Censored** | 2700/5 = **540 h** |

The condition: a part must not be taken off the test *because* it is about to fail. A measurement below a detection limit d (item 21.3) works the same way with P(X < d) in place of R(c).

## In Python and R

The Workbench fits complete data, in **Continuous distribution** with **Parameters from** set to *Fitted to a data column (maximum likelihood)*. It has no censoring, so use Python or R (item 0.2). When there is no formula, the computer searches for the peak. Search routines look for a minimum, so give them −ℓ.

```python
import numpy as np
from scipy.optimize import minimize_scalar
failed = np.array([120, 340, 80, 460, 200])
running = np.array([500, 500, 500])
def nll(lam):                             # minus the log-likelihood
    return -(np.log(lam) - lam * failed).sum() + (lam * running).sum()
fit = minimize_scalar(nll, bounds=(1e-5, 0.02), method="bounded", options={"xatol": 1e-9})
lam = fit.x
h = lam / 100                             # the second derivative by differences
info = (nll(lam + h) - 2 * nll(lam) + nll(lam - h)) / h**2
print("rate", round(lam, 6), " SE", round(info**-0.5, 6), " mean life", round(1 / lam, 1))
print("formula", round(5 / 2700, 6), round(5 / 2700 / 5**0.5, 6))
```

```text
rate 0.001852  SE 0.000828  mean life 540.0
formula 0.001852 0.000828
```

```r
failed <- c(120, 340, 80, 460, 200); running <- c(500, 500, 500)
nll <- function(lam) -sum(dexp(failed, lam, log = TRUE)) -
                      sum(pexp(running, lam, lower.tail = FALSE, log.p = TRUE))
fit <- optimize(nll, c(1e-5, 0.02), tol = 1e-9)
fit$minimum                                     # 0.001852
sqrt(1 / optimHess(fit$minimum, nll, control = list(ndeps = 1e-6)))   # about 0.00083
```

The search and the formula agree. That check is worth making whenever a formula exists. With censoring, the SE is λ̂/√r, where r is the number of *failures*: running parts add time but no failures.

## Common mistakes

- **Reading the likelihood as the probability of the parameter.** It is the probability (or density) of the data at each parameter value. Turning it into a statement about θ needs a prior (item 18.1).
- **Dropping or "failing" the censored parts.**
- **Trusting the peak without checking the model.** The method finds the best Weibull even if the data are not Weibull. Draw the Q–Q plot (item 5.6).
- **Comparing σ̂ from a fit with s** and calling the difference an error. One divides by n, the other by n − 1.
- **One start for a hard search.** Check that the program says the search finished. Then try a second start and see that the peak is the same.

## What to do next

[[see-example: 1]]

On the **Exercise** tab, estimate a rate and a Weibull distribution from tests that ended early.

[[example: A pump life test that ended at 2000 hours]]

Twelve pumps went on a life test. Eight failed, and four were still running when the test ended at 2000 hours (illustrative data; Failed is 1 for a failure and 0 for a pump still running):

[[data: st.m18.pumps.data]]

A Weibull distribution has shape β and scale η. The search works on ln β and ln η, so both stay above zero.

```python
import numpy as np
from scipy import stats
from scipy.optimize import minimize
failed = np.array([310, 540, 720, 890, 1050, 1230, 1480, 1790])
running = np.array([2000, 2000, 2000, 2000])
def nll(q):
    shape, scale = np.exp(q)
    X = stats.weibull_min(shape, scale=scale)
    return -(X.logpdf(failed).sum() + X.logsf(running).sum())
fit = minimize(nll, np.log([1, 1500]), method="Nelder-Mead",
               options={"xatol": 1e-8, "fatol": 1e-8, "maxiter": 1000})
print("search finished:", fit.success)
shape, scale = np.exp(fit.x)
X = stats.weibull_min(shape, scale=scale)
print("shape", round(shape, 3), " scale", round(scale))
print("R(1000)", round(X.sf(1000), 3), " R(2000)", round(X.sf(2000), 3))
wrong = stats.weibull_min.fit(failed, floc=0)      # the four running pumps left out
print("left out: shape", round(wrong[0], 3), " scale", round(wrong[2]))
print("left out: R(2000)", round(stats.weibull_min(wrong[0], scale=wrong[2]).sf(2000), 3))
```

```text
search finished: True
shape 1.621  scale 1823
R(1000) 0.685  R(2000) 0.313
left out: shape 2.354  scale 1133
left out: R(2000) 0.022
```

```r
failed <- c(310, 540, 720, 890, 1050, 1230, 1480, 1790); running <- rep(2000, 4)
nll <- function(q) -sum(dweibull(failed, exp(q[1]), exp(q[2]), log = TRUE)) -
                    sum(pweibull(running, exp(q[1]), exp(q[2]), lower.tail = FALSE, log.p = TRUE))
fit <- optim(log(c(1, 1500)), nll, hessian = TRUE, control = list(reltol = 1e-12))
exp(fit$par)                              # about 1.62 and 1823
se <- sqrt(diag(solve(fit$hessian)))      # standard errors of the two logarithms
exp(fit$par[1] + c(-1.96, 1.96) * se[1])  # shape: about 0.88 to 2.97
```

[[illustration: m18-censored; says On the left, twelve bars show the pumps' running times, eight ending in a failure and four still running at 2000 hours. On the right, the fitted reliability curve that uses all twelve pumps stays at 0.31 at 2000 hours, and the curve with the running pumps left out falls to 0.02.; credit Drawn by Claude in Python]]

1. **Read the fit.** β̂ = **1.62** and η̂ = **1823 h**. The fitted reliability at 2000 h is **0.31**. In the test 4 of 12 pumps, 0.33, were running then: the fit agrees with what was seen.
2. **See the wrong answer.** With the running pumps left out, R(2000) is **0.022**. The fit says that almost no pump lasts 2000 hours, although four of the twelve just did.
3. **Read the uncertainty.** The approximate 95 % interval for β is about 0.9 to 3.0 (the last lines of the R program). It includes 1, so eight failures do not prove that these pumps wear out.

[[example: An exponential fitted to complete data]]

The five relays of the Learn page, all failed. **Continuous distribution** fits the exponential by maximum likelihood, λ̂ = 1/x̄. It starts at λ̂ = **0.004167 per hour** and P(X > 500) = **0.1245**.

1. **Change 460 to 960.** One long life raises the mean to 340 h. λ̂ falls to **0.002941**, and P(X > 500) rises to **0.2298**.
2. **Type 500 for a relay that is still running.** First change 960 back to 460. Then add three rows of 500 below the five times. The program reads them as failures: 1/λ̂ = 337.5 h, the second wrong answer in the Learn page's table. The Workbench cannot tell a running relay from a failed one, and this is why the censored fit is done in Python or R.

[[try: st.m18.relays.try "@Relays/Hours" X=100..1500 | FitRate Mean MoreThan figure=3]]
