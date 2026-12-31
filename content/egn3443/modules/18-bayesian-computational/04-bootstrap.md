---
id: st.m18.bootstrap
title: Bootstrapping
minutes: 55
objectives: [st.m18.o4]
builds-on: st.m18.monte-carlo
quiz: quizzes/m18-bootstrap.json
reference: [bootstrap]
terms: [Bootstrap, Resample, Bootstrap standard error, Percentile interval, Sampling distribution, Independent events]
---

# Bootstrapping

A mean has a simple standard error, s/√n. What is the standard error of a **median**? Of a ratio, or of a 90th percentile? Formulas exist for some of these, but they are hard or need conditions you cannot check. The **bootstrap** (Efron, 1979) replaces the formula by computing. It uses one idea: the sample is the best picture you have of the population, so draw new samples *from the sample*.

## The idea

If you could take many samples of size n from the population, you would calculate the statistic in each one and look at its spread. That spread is its standard error (Module 6). You have only one sample. So:

1. Draw n values from your sample **with replacement**: after each draw the value goes back, so some values come up twice or more, and some not at all. This is one **resample**.
2. Calculate the statistic from the resample.
3. Repeat B times. Use B = 1000 or more for a standard error, and 10 000 for an interval.
4. The standard deviation of the B results is the **bootstrap standard error**.
5. The 2.5th and 97.5th percentiles of the B results are the 95 % **percentile interval**.

The bootstrap is a Monte Carlo simulation (item 18.3) whose "population" is your data.

## A case by hand

Four repair times: 2, 3, 5 and 10 hours. The mean is 5.0 and the median is 4.0. Number them 1 to 4, and roll a four-sided die four times for each resample:

| Rolls | Resample | Mean | Median |
|---|---|---|---|
| 3, 1, 4, 4 | 5, 2, 10, 10 | 6.75 | 7.5 |
| 2, 2, 1, 3 | 3, 3, 2, 5 | 3.25 | 3.0 |
| 1, 4, 2, 2 | 2, 10, 3, 3 | 4.50 | 3.0 |

The means 6.75, 3.25 and 4.50 vary, and their standard deviation is 1.77. Three resamples are far too few, and four data values are too few as well. But the computer does the same thing ten thousand times. A resample always has the same size as the sample, because the standard error depends on n.

## The mean first: a known answer

Twenty repair times of a packaging machine, in hours (illustrative data):

1.2, 1.5, 1.8, 2.1, 2.2, 2.6, 2.9, 3.1, 3.4, 3.8, 4.1, 4.4, 5.0, 5.6, 6.3, 7.2, 8.5, 10.4, 13.9, 19.6

They have a long right tail. The mean is 5.48 h and s = 4.64 h. For the mean the formulas exist, so check the bootstrap against them.

```python
import numpy as np
from scipy import stats
times = np.array([1.2, 1.5, 1.8, 2.1, 2.2, 2.6, 2.9, 3.1, 3.4, 3.8,
                  4.1, 4.4, 5.0, 5.6, 6.3, 7.2, 8.5, 10.4, 13.9, 19.6])
n, B = len(times), 10_000
rng = np.random.default_rng(18)
resamples = rng.choice(times, size=(B, n), replace=True)    # one resample in each row
means = resamples.mean(axis=1)
print("mean", round(times.mean(), 2))
print("bootstrap SE", round(means.std(ddof=1), 2), " formula", round(times.std(ddof=1) / n**0.5, 2))
print("percentile interval", np.percentile(means, [2.5, 97.5]).round(2))
t = stats.t.interval(0.95, n - 1, times.mean(), times.std(ddof=1) / n**0.5)
print("t interval", np.round(t, 2))
```

```text
mean 5.48
bootstrap SE 1.01  formula 1.04
percentile interval [3.7  7.62]
t interval [3.31 7.65]
```

```r
times <- c(1.2, 1.5, 1.8, 2.1, 2.2, 2.6, 2.9, 3.1, 3.4, 3.8,
           4.1, 4.4, 5.0, 5.6, 6.3, 7.2, 8.5, 10.4, 13.9, 19.6)
set.seed(18)
means <- replicate(10000, mean(sample(times, replace = TRUE)))
c(sd(means), sd(times) / sqrt(20))         # about 1.01, and 1.04
quantile(means, c(0.025, 0.975))           # about 3.7 and 7.6
t.test(times)$conf.int                     # 3.31 7.65
```

The Workbench has no bootstrap, so this analysis is done in Python or R (item 0.2). R's draws differ from Python's, so expect the second decimal to change.

The two standard errors agree: 1.01 against 1.04. (The bootstrap's is a little smaller, because it treats the sample as the whole population and so divides by n, not n − 1.) The intervals differ in **shape**. The t interval is the same distance above and below the mean. The percentile interval reaches 1.8 h below it and 2.1 h above it, because the data have a long right tail.

[[illustration: m18-bootstrap-means; says A histogram of 10 000 bootstrap means of the repair times. It is centered near 5.5 hours, leans slightly to the right, and has dashed lines at 3.7 and 7.6 hours for the percentile interval.; credit Drawn by Claude in Python]]

Now use another function of the sample. For the median, the line becomes `medians = np.median(resamples, axis=1)` in Python, and `median` replaces `mean` inside `replicate` in R. The standard deviation and the percentiles are found in the same way. The formula and the t interval are for the mean only, so leave them out. That is what the bootstrap is for: it needs no formula.

## When it fails

- **Very small samples.** A few values are a poor picture of a population. In a simulation with an exponential population (4000 samples of each size, 1000 resamples each, seed 18), the 95 % percentile interval for the mean caught the true mean in only 78 % of samples of 5, 85 % of samples of 10, 89 % of samples of 20 and 93 % of samples of 50.
- **Extremes.** No resample can hold a value larger than the largest in the sample. For the maximum, the bootstrap gives the sample maximum again in 1 − (1 − 1/n)ⁿ of the resamples, 64 % for n = 20 (when the largest value occurs once). This says nothing about larger values in the population. Use an extreme-value model (item 21.1).
- **Dependent data.** Resampling single values shuffles the order. If neighbors in time or place are alike, the true standard error is often much larger than the bootstrap's. Resample blocks of neighbors, or use a model for the dependence.
- **A biased sample.** The bootstrap copies the sample, with every fault in how it was collected.

More resamples do not help with any of these. A larger B removes the randomness of the bootstrap itself. To make the standard error of a mean or a median smaller, collect more data.

## Common mistakes

- **Resampling without replacement.** Each resample is then the same data in a new order, and the statistic never changes.
- **Resamples of a different size** from the sample.
- **Dividing the bootstrap standard deviation by √B.** The standard deviation of the B results *is* the standard error.
- **Pairs pulled apart.** For a correlation or a regression, resample whole rows (x and y together).

## What to do next

[[see-example: 1]]

On the **Exercise** tab, bootstrap a mean and a median of new data.

[[example: The median repair time]]

The twenty repair times of the Learn page again. The histogram shows the long right tail, so the median describes a typical repair better than the mean does:

[[figure: st.m18.repairs.eg 1]]

```python
import numpy as np
times = np.array([1.2, 1.5, 1.8, 2.1, 2.2, 2.6, 2.9, 3.1, 3.4, 3.8,
                  4.1, 4.4, 5.0, 5.6, 6.3, 7.2, 8.5, 10.4, 13.9, 19.6])
rng = np.random.default_rng(18)
resamples = rng.choice(times, size=(10_000, len(times)), replace=True)
medians = np.median(resamples, axis=1)
print("median", round(np.median(times), 2))
print("bootstrap SE", round(medians.std(ddof=1), 2))
print("percentile interval", np.percentile(medians, [2.5, 97.5]).round(2))
largest = resamples.max(axis=1)
print("share of resamples with maximum 19.6:", round((largest == 19.6).mean(), 2))
```

```text
median 3.95
bootstrap SE 0.83
percentile interval [2.75 5.95]
share of resamples with maximum 19.6: 0.64
```

```r
times <- c(1.2, 1.5, 1.8, 2.1, 2.2, 2.6, 2.9, 3.1, 3.4, 3.8,
           4.1, 4.4, 5.0, 5.6, 6.3, 7.2, 8.5, 10.4, 13.9, 19.6)
set.seed(18)
medians <- replicate(10000, median(sample(times, replace = TRUE)))
sd(medians)                                # about 0.83
quantile(medians, c(0.025, 0.975))         # about 2.8 and 6.0
```

[[illustration: m18-bootstrap-medians; says Left, the bootstrap medians form a rough hill from about 2.5 to 6 hours with gaps between the bars. Right, the bootstrap maxima fall on only a few values, and 64 % of them are 19.6 hours.; credit Drawn by Claude in Python]]

1. **Read the result.** The median is **3.95 h** with a bootstrap standard error of **0.83 h**. The 95 % percentile interval is **2.75 to 5.95 h**. No normal population was assumed.
2. **Look at the gaps** in the left picture. A resample's median is a data value or the middle of two, so only some numbers can occur. The interval is usable but rough.
3. **Look at the maximum** on the right. The share with 19.6 h is **0.64**, and no resample goes higher. A standard error of these values would tell you nothing about the longest repair next year.

[[example: Make one resample yourself]]

The box holds the hand-worked sample: 2, 3, 5 and 10 hours, with mean **5** and median **4**.

1. **Type the first resample** of the Learn page: 5, 2, 10, 10. The mean is **6.75** and the median **7.5**.
2. **Make your own.** Roll a die four times (roll again for a 5 or a 6), and type the values with those numbers. Write down the mean. Do it five times and look at how much the means vary.
3. **Try the largest resample possible**: 10, 10, 10, 10, with mean 10. It has a chance of only 1 in 256, but no resample can go beyond it.

[[try: st.m18.resample.try Sample | Count Mean Median Maximum figure=1]]
