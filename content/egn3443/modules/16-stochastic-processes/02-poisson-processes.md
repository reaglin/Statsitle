---
id: st.m16.poisson
title: Poisson processes
minutes: 55
objectives: [st.m16.o2]
builds-on: st.m16.markov
example: st.m16.poisson.eg
quiz: quizzes/m16-poisson.json
reference: [poisson-process]
terms: [Poisson process, Memoryless property, Thinning]
---

# Poisson processes

A Markov chain moves in steps, one each day or each hour. Many events do not wait for a step: an alarm, a failure or a call can come at any moment. Module 4 counted such events in one interval, and Module 5 measured the time until the next one. The **Poisson process** puts the two together. It describes the whole stream of events, and it lets you add streams together and split them.

## The model and its conditions

Let **N(t)** be the number of events from time 0 to time t. The events form a Poisson process with **rate** λ (events per unit of time) when

1. **the numbers of events in intervals that do not overlap are independent**;
2. **the rate is constant**: the chance of an event in a short time h is about λh, at any time of the day;
3. **events come one at a time**, never two at the same instant.

From these three conditions follow two facts that you have already used (Ross, Chapter 5):

- **Counts.** The number of events in *any* interval of length t is Poisson with mean λt, wherever the interval starts.
- **Gaps.** The times between events are independent, and each is exponential with rate λ and mean 1/λ.

**Check the conditions first.** Alarms that come in bursts, because one fault sets off five, break condition 3. Calls that peak in the evening break condition 2. For a busy hour and a quiet hour, use two rates.

## A small case by hand

A pumping station gives alarms at λ = **0.5 per hour**, at random. A shift lasts 8 hours.

- **The mean count in a shift** is λt = 0.5 × 8 = **4 alarms**, with standard deviation √4 = 2.
- **No alarm in the first 3 hours**: the mean count is 0.5 × 3 = 1.5, so P(N(3) = 0) = e^(−1.5) = **0.2231**.
- **The same question asked of the gap**: the first alarm comes later than 3 hours, P(T > 3) = e^(−0.5 × 3) = 0.2231. "No event in 3 hours" and "the first gap is longer than 3 hours" are the same thing.
- **Two hours have passed without an alarm.** The chance of 3 more quiet hours is still **0.2231**. This is the **memoryless property** of item 5.4: a quiet spell does not mean that an alarm is due, and an alarm just now does not mean that the next one is far away.

[[illustration: m16-poisson-paths; says Six staircases of alarms so far against hours into the shift. Each rises by one at random times and ends between 2 and 8 alarms after 8 hours. A dashed straight line shows the mean count, 0.5t, which reaches 4.; credit Drawn by Claude in Python]]

*Six shifts from the same process, with the same rate. Each alarm is one stair up. Quiet hours and clusters both come from chance alone.*

## Merging two streams

A second station gives alarms at 0.3 per hour, independent of the first. One operator sees both. The merged stream is again a Poisson process, and **its rate is the sum**:

λ = λ₁ + λ₂ = 0.5 + 0.3 = **0.8 per hour**.

In a shift the operator expects 0.8 × 8 = 6.4 alarms. The means always add. For the merged stream to be a Poisson process, the rule needs two **independent** streams. If one power failure sets off both stations, they are not independent, and two alarms come at the same moment.

## Splitting a stream: thinning

Suppose that each alarm is *serious* with probability p = 0.20, independent of the other alarms and of the time. Keep only the serious ones. What is left is a Poisson process with rate

pλ = 0.20 × 0.8 = **0.16 per hour**.

This is called **thinning**. The alarms that are left out are also a Poisson process, with rate (1 − p)λ = 0.64 per hour, and the two are independent of each other. The chance of a shift with no serious alarm is e^(−0.16 × 8) = e^(−1.28) = **0.278**.

The condition matters here too. If a serious alarm makes the next one more likely to be serious, the kept events are no longer a Poisson process.

[[illustration: m16-merge-and-thin; says Four rows of event times over 24 hours. Row one has station A's alarms, row two station B's, row three has all of them on one line, and row four has the few that are serious.; credit Drawn by Claude in Python]]

*One simulated day. The third row holds each mark of the first two. The last row keeps each of those with probability 0.20.*

## In Python and R

The probabilities above come from the Poisson and exponential functions you know. A program can also **simulate the process from its gaps**: draw exponential gaps, add them up to get the times of the events, and count.

```python
import numpy as np
from scipy import stats

lam, hours = 0.5, 8  # alarms per hour, length of a shift
rng = np.random.default_rng(16)  # the seed: the same numbers every time
# Numpy takes the mean gap, 1 / lam
gaps = rng.exponential(1 / lam, size=(10_000, 40))
times = gaps.cumsum(axis=1)  # the times of the alarms in each shift
counts = (times <= hours).sum(axis=1)        # how many fall in the shift

print("Simulated: mean", counts.mean(),
      " variance", round(counts.var(ddof=1), 3))
print("Theory:    mean", lam * hours, " variance", lam * hours)
print("P(no alarm in 3 h):",
      round((times[:, 0] > 3).mean(), 4), "simulated,",
      round(stats.poisson.pmf(0, lam * 3), 4), "exact")
print("P(7 or more in the shift):", (counts >= 7).mean(), "simulated,",
      round(stats.poisson.sf(6, lam * hours), 4), "exact")
```

It prints:

```text
Simulated: mean 3.9645  variance 3.972
Theory:    mean 4.0  variance 4.0
P(no alarm in 3 h): 0.2235 simulated, 0.2231 exact
P(7 or more in the shift): 0.1064 simulated, 0.1107 exact
```

The two simulated probabilities agree with the exact ones to about 0.004, which is what chance allows with 10,000 shifts. The mean and the variance of the counts are nearly equal, as they must be for a Poisson count. In your own data, a variance far above the mean is a warning that events come in groups or that the rate changes.

```r
lam <- 0.5; hours <- 8
set.seed(16)  # R draws other numbers than Python
# R takes the rate
gaps <- matrix(rexp(10000 * 40, rate = lam), nrow = 10000)
times <- t(apply(gaps, 1, cumsum))  # the times of the alarms in each shift
counts <- rowSums(times <= hours)
mean(counts); var(counts)                     # both close to 4
mean(times[, 1] > 3)                          # close to 0.2231
ppois(6, lam * hours, lower.tail = FALSE)     # exact P(7 or more), 0.1107
exp(-lam * 3)  # exact P(no alarm in 3 h), 0.2231
```

Watch the parameter: numpy's `rng.exponential` takes the **mean gap** 1/λ, and R's `rexp` takes the **rate** λ.

[[see-example: 1]]

## In the Workbench

*Discrete distribution* with the Poisson family gives the counts: enter the **mean count of your interval**, λt, not the hourly rate. *Continuous distribution* with the exponential family gives the waiting times: enter λ itself. The merging, the thinning and the simulation are for you, or for Python or R.

## Common mistakes

- **Using the hourly rate for a whole shift.** The Poisson mean is λt.
- **Expecting an event because none has come for a long time.** A Poisson process has no memory.
- **Adding rates in different units.** 0.5 per hour and 6 per day are 0.5 and 0.25 per hour. Change the units first.
- **Thinning a stream by a rule that depends on time**, such as "every fifth alarm". That is not random thinning, and what is left is not a Poisson process.
- **Using one rate for a system that wears out.** If failures become more frequent with age, the rate is not constant.

## What to do next

Try the merged alarms on the **Example** tab. The **Exercise** tab has questions about two production lines that feed one rework bench, and about when the model fits.

[[example: Alarms from two stations: merge, then thin]]

The program simulates 40,000 hours (5,000 shifts of 8 hours) at both stations, puts the two lists of times together, and keeps each alarm as *serious* with probability 0.20. It needs no formula for the merged stream: it only counts.

```python
import numpy as np

rng = np.random.default_rng(16)
hours = 40_000

def poisson_times(rate):
    # More gaps than needed
    gaps = rng.exponential(1 / rate, size=int(2 * rate * hours))
    times = gaps.cumsum()
    return times[times <= hours]

a = poisson_times(0.5)                       # station A
b = poisson_times(0.3)                       # station B
both = np.sort(np.concatenate([a, b]))  # merge: put the times in one list
serious = both[rng.random(len(both)) < 0.20] # thin

for name, t in [("A", a), ("B", b), ("A and B", both),
                ("serious", serious)]:
    per_shift = np.histogram(t, bins=np.arange(0, hours + 1, 8))[0]
    print(f"{name}: rate {len(t) / hours:.3f} per hour, 8-hour counts: "
          f"mean {per_shift.mean():.2f}, "
          f"variance {per_shift.var(ddof=1):.2f}")
```

It prints:

```text
A: rate 0.492 per hour, 8-hour counts: mean 3.93, variance 3.91
B: rate 0.297 per hour, 8-hour counts: mean 2.38, variance 2.35
A and B: rate 0.789 per hour, 8-hour counts: mean 6.31, variance 6.38
serious: rate 0.155 per hour, 8-hour counts: mean 1.24, variance 1.28
```

The rates come out near **0.5, 0.3, 0.8 and 0.16** per hour, as the rules say. In each row the variance of the 8-hour counts is close to their mean, the mark of a Poisson count.

```r
set.seed(16)
hours <- 40000
poisson_times <- function(rate) {
  times <- cumsum(rexp(2 * rate * hours, rate))     # more gaps than needed
  times[times <= hours]
}
a <- poisson_times(0.5)
b <- poisson_times(0.3)
both <- sort(c(a, b))                               # merge
serious <- both[runif(length(both)) < 0.20]         # thin
# Near 0.5 0.3 0.8 0.16
c(length(a), length(b), length(both), length(serious)) / hours
```

Now the exact probabilities, in the figure below. It starts with the merged stream in one shift: mean count **6.4**.

1. **k = 10 at the start.** P(X > 10) = **0.0614**: about one shift in 16 has more than 10 alarms.
2. **Move λ to 1.28**, the serious alarms, and **k to 0**. P(X = 0) = **0.278**: more than a quarter of the shifts have no serious alarm.
3. **Move k to 3.** P(X > 3) = **0.0411**. Four or more serious alarms in one shift are rare. If you see it often, the rate has probably changed.

[[try: st.m16.alarms.try Rate=0.08..12 K=0..20 | Exactly AtMost MoreThan Mean StandardDeviation figure=1]]

[[example: How long until the next alarm?]]

The gap to the next alarm is exponential with the rate of the stream you watch. It starts with the merged stream, λ = **0.8 per hour**, and x = 2 hours.

1. The mean gap is 1/0.8 = **1.25 hours**. P(X > 2) = **0.2019**: one gap in five is longer than 2 hours.
2. **Set the rate to 0.16**, the serious alarms only. The mean gap is **6.25 hours**, and P(X > 2) rises to **0.7261**.
3. **Move x to 8.** P(X > 8) = **0.278**. It is the same number as "no serious alarm in a shift" in Example 1, because it is the same event.

[[try: st.m16.next-alarm.try Rate=0.02..2 X=0..12 | AtMost MoreThan Mean Median figure=1]]
