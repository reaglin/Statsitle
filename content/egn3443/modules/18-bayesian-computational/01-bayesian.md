---
id: st.m18.bayesian
title: Bayesian inference
minutes: 60
objectives: [st.m18.o1]
quiz: quizzes/m18-bayesian.json
reference: [bayesian-inference]
terms: [Bayesian inference, Prior distribution, Posterior distribution, Likelihood function, Conjugate prior, Beta distribution, Gamma distribution, Credible interval]
---

# Bayesian inference

A new batch of 60 castings has one defective part. The sample proportion is 1/60 = 1.7 %. But the foundry has made similar castings for years, and about 5 % of them were defective. Should the estimate be 1.7 %, 5 %, or something between? **Bayesian inference** answers this. It describes what is known about a parameter by a probability distribution, and updates that distribution when data arrive.

## The rule

Item 3.5 used Bayes' rule for an event: a **prior** probability, evidence, and a **posterior** probability. Now the unknown is a **parameter**, such as the defect rate p. Three pieces go together:

- The **prior distribution** says which values of the parameter are plausible *before* the data.
- The **likelihood function** is the probability (for a continuous measurement, the density) of the data you observed, seen as a function of the parameter.
- The **posterior distribution** says which values are plausible *after* the data.

posterior = prior × likelihood / total, or in short, posterior ∝ prior × likelihood.

The sign ∝ means "is proportional to". The total is the sum (or the integral) of prior × likelihood over all values of the parameter. Dividing by it makes the posterior add to 1.

## A case by hand

Suppose p can have only three values. From past batches, the prior probabilities are 0.5, 0.3 and 0.2. A sample of 20 castings has 2 defective. The likelihood is the binomial probability of 2 in 20 (Module 4) at each p.

| p | Prior | Likelihood P(2 of 20) | Prior × likelihood | Posterior |
|---|---|---|---|---|
| 0.02 | 0.5 | 0.0528 | 0.0264 | 0.0264/0.1401 = **0.189** |
| 0.05 | 0.3 | 0.1887 | 0.0566 | **0.404** |
| 0.10 | 0.2 | 0.2852 | 0.0570 | **0.407** |
| Total | 1 | | 0.1401 | 1 |

The table shows rounded numbers, but the totals and posteriors are worked out before rounding. Your calculator gives 0.188 from the rounded ones.

Before the sample, p = 0.02 was the most plausible value. Two defectives in 20 would be unusual at 2 %, so its probability falls from 0.5 to 0.19.

## Three updates with a formula

In practice p can be any number from 0 to 1, and the prior is a curve. For some pairs of prior and data the posterior is the same kind of curve, with new parameters. Such a prior is a **conjugate prior**. Three pairs cover many engineering problems:

| Unknown | Data | Prior | Posterior |
|---|---|---|---|
| Proportion p | k successes in n trials (binomial) | Beta(a, b), mean a/(a + b) | Beta(a + k, b + n − k) |
| Rate λ | k events in time t (Poisson) | Gamma(a, b), mean a/b | Gamma(a + k, b + t) |
| Mean μ, with σ known | mean x̄ of n values (normal) | Normal(m₀, s₀) | normal, by precision (below) |

A **beta distribution** lives on 0 to 1. A **gamma distribution** lives above 0; here a is its shape and b its rate. The prior's numbers read like earlier data: Beta(a, b) acts like a successes and b failures seen before, and Gamma(a, b) acts like a events seen in time b.

**The castings.** A prior of Beta(2, 38) has mean 2/40 = 0.05 and acts like 40 earlier castings with 2 defective. The new data are k = 1 in n = 60. The posterior is

Beta(2 + 1, 38 + 59) = **Beta(3, 97)**, with mean 3/100 = **0.030**.

The estimate lies between the prior's 0.05 and the data's 0.017, nearer to the data because 60 is more than 40.

[[illustration: m18-bayes-update; says Three curves over the defect rate p. The prior is wide, with its peak at 0.026. The likelihood of 1 in 60 peaks at 0.017. The posterior is the narrowest, with its peak between them at 0.020 and its middle 95 % shaded from 0.006 to 0.071.; credit Drawn by Claude in Python]]

**A mean.** The *precision* is 1/variance. For independent normal readings with known σ, the mean x̄ has precision n/σ². The precisions of the prior and the data add, and the posterior mean is the average of m₀ and x̄ weighted by them. The prior for a shaft diameter offset is m₀ = 50 µm with s₀ = 0.5 µm: precision 1/0.5² = 4. Nine readings with σ = 1.2 µm average 51.0 µm: precision 9/1.2² = 6.25. The posterior mean is (4 × 50 + 6.25 × 51)/10.25 = **50.61 µm**, with standard deviation 1/√10.25 = **0.31 µm**.

## The credible interval

A 95 % **credible interval** holds 95 % of the posterior probability. The usual one leaves 2.5 % on each side. For the castings it is 0.006 to 0.071. You may say: "Given this prior and these data, the probability that p is between 0.6 % and 7.1 % is 95 %."

A 95 % **confidence interval** (Module 7) makes a different statement: the *method* catches the true value in 95 % of repeated samples. It uses no prior. For 1 in 60 the exact binomial interval, whose method catches the true value *at least* 95 % of the time, is 0.0004 to 0.089. It is wider, because it does not use the foundry's experience.

## How much the prior matters

The same share of defects, 1 in 60, is seen in a small sample and in one ten times as large. The table gives the posterior mean and the 95 % credible interval.

| Prior | Acts like | 1 in 60 | 10 in 600 |
|---|---|---|---|
| Beta(1, 1), flat | 2 parts | 0.032 (0.004 to 0.088) | 0.018 (0.009 to 0.030) |
| Beta(2, 38) | 40 parts | 0.030 (0.006 to 0.071) | 0.019 (0.010 to 0.031) |
| Beta(20, 380) | 400 parts | 0.046 (0.029 to 0.066) | 0.030 (0.020 to 0.041) |

A **weak** prior leaves the answer to the data. A **strong** prior needs a lot of data to move it. With enough data, reasonable priors lead to nearly the same posterior. So state the prior and its source, and show the result for at least one other prior. If the conclusion changes, the data alone do not settle the question. A prior of exactly 0 for some value can never be changed by data.

## In Python and R

The Workbench has no Bayesian analysis. Use Python or R (item 0.2 shows how to run them).

```python
from scipy import stats
a, b = 2, 38                    # the prior: like 2 defective in 40
k, n = 1, 60                    # the data
post = stats.beta(a + k, b + n - k)
print("mean", round(post.mean(), 4))
print("95 % interval", post.ppf([0.025, 0.975]).round(4))
print("P(p < 0.05)", round(post.cdf(0.05), 3))
```

```text
mean 0.03
95 % interval [0.0063 0.0711]
P(p < 0.05) 0.878
```

```r
a <- 2; b <- 38; k <- 1; n <- 60
a2 <- a + k; b2 <- b + n - k
a2 / (a2 + b2)                       # 0.03
qbeta(c(0.025, 0.975), a2, b2)       # 0.0063 0.0711
pbeta(0.05, a2, b2)                  # 0.878
```

The last line answers a question that a confidence interval cannot: the probability that the defect rate is below 5 % is **0.88**.

## Common mistakes

- **Using the data twice**: choosing the prior after looking at the data, then updating with the same data. The prior must come from other information.
- **Hiding the prior.** A reader needs it to judge the result.
- **Calling a confidence interval a 95 % probability for the parameter.** That is the reading of a credible interval, and it depends on the prior.
- **Mixing up the gamma's parameters.** scipy takes `scale = 1/b`; R takes `rate = b`.

## What to do next

[[see-example: 1]]

On the **Exercise** tab, update a proportion, a rate and a mean with new data.

[[example: Pump trips: a gamma prior for a rate]]

A water plant wants the trip rate λ of a new pump, in trips a month. Two similar pumps gave 4 trips in 2 pump-months in all, so the prior is Gamma(4, 2), with mean 2 trips a month. The new pump's trips in its first 8 months (illustrative data):

[[data: st.m18.trips.data]]

The model says that the counts are Poisson with the same rate every month, and that the earlier pumps are a fair guide to this one.

```python
import numpy as np
from scipy import stats
trips = np.array([3, 1, 4, 2, 2, 5, 1, 3])
a, b = 4, 2                                    # the prior
a2, b2 = a + trips.sum(), b + len(trips)       # events add to a, months to b
post = stats.gamma(a2, scale=1 / b2)           # scipy takes scale = 1/rate
print("posterior: Gamma", int(a2), b2)
print("mean", post.mean(), " sd", post.std())
print("95 % interval", post.ppf([0.025, 0.975]).round(2))
print("P(rate > 3)", round(post.sf(3), 3))
```

```text
posterior: Gamma 25 10
mean 2.5  sd 0.5
95 % interval [1.62 3.57]
P(rate > 3) 0.157
```

```r
trips <- c(3, 1, 4, 2, 2, 5, 1, 3)
a2 <- 4 + sum(trips); b2 <- 2 + length(trips)
c(a2, b2, a2 / b2, sqrt(a2) / b2)                  # 25 10 2.5 0.5
qgamma(c(0.025, 0.975), shape = a2, rate = b2)     # 1.62 3.57
pgamma(3, shape = a2, rate = b2, lower.tail = FALSE)   # 0.157
```

[[illustration: m18-pump-trips; says The wide prior curve for the trip rate has mean 2. The narrower posterior curve has mean 2.5, and its middle 95 % is shaded from 1.6 to 3.6 trips a month.; credit Drawn by Claude in Python]]

1. **Read the posterior.** 21 trips in 8 months is 2.63 a month from the data alone. The posterior mean is **2.5**, pulled a little toward the prior's 2. The prior counts as 2 months and the data as 8.
2. **Answer the plant's question.** A rate above 3 a month would need a redesign. Its probability is **0.16**.
3. **Change the prior** in your own copy: a, b = 1, 0.5 has the same mean of 2 but acts like half a month. The posterior mean becomes 22/8.5 = 2.59, closer to the data's 2.63.

[[example: The likelihood of one defective in 60]]

This is the likelihood function of the Learn page's castings, one point at a time. The analysis gives the binomial probability of exactly **1** defective in **60** when the defect rate is p. It starts at p = 0.05, the prior mean.

1. **Read the start.** At p = 0.05 the probability of 1 in 60 is **0.1455**.
2. **Slide p down to 0.017.** The probability rises to **0.3709**. This is close to the top: the likelihood is largest at p = 1/60.
3. **Slide p up to 0.10.** It falls to **0.0120**. The data make a defect rate of 10 % hard to believe, and the posterior multiplies the prior by exactly this small number.

The likelihood does not add to 1 over p. It is not a distribution of p until a prior and the total turn it into one.

[[try: st.m18.castings.try SuccessProbability=0.002..0.15 | Exactly Mean figure=1]]
