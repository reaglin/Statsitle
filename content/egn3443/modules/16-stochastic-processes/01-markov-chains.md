---
id: st.m16.markov
title: Markov chains
minutes: 60
objectives: [st.m16.o1]
example: st.m16.markov.eg
quiz: quizzes/m16-markov.json
reference: [markov-chains]
terms: [Stochastic process, Markov chain, Transition matrix, Steady state, Absorbing state, Mean return time]
---

# Markov chains

A pump station has one duty pump. Each morning an inspector writes down its **state**: *working*, *worn* (it runs, but it vibrates) or *failed*. The manager asks two questions. A pump works today: what is the chance that it is in the state *failed* a week from now? And in the long run, on what share of the days is the pump out of order? A Markov chain answers both.

## States, steps and the Markov property

A **stochastic process** is a system that chance moves through time. Here time goes in **steps** of one day, and on each day the pump is in exactly one of three states.

The process is a **Markov chain** when the probability of the next state depends **only on the present state**, and not on how the system got there. This is the **Markov property**. If the pump is worn today, the chance that it fails by tomorrow is the same whether it became worn yesterday or three weeks ago.

That is an assumption about the real system, and it can be wrong. If a pump that has been worn for three weeks is more likely to fail than one worn since yesterday, "worn" is not a complete description. You can often repair the model by using more states, such as *slightly worn* and *badly worn*.

## The transition matrix

Write p_ij for the probability of going from state i to state j in one step. The table of all of them is the **transition matrix**, P. For the pump (illustrative numbers):

| From today ↓, to tomorrow → | Working | Worn | Failed |
|---|---|---|---|
| **Working** | 0.90 | 0.08 | 0.02 |
| **Worn** | 0.00 | 0.80 | 0.20 |
| **Failed** | 0.70 | 0.00 | 0.30 |

Read it by rows. A pump that is worn today is worn tomorrow with probability 0.80 and failed with probability 0.20. A failed pump is repaired by the next morning with probability 0.70. **Each row adds to 1**, because tomorrow the pump must be somewhere. This page uses the same table every day: the chain does not change with time.

[[illustration: m16-pump-diagram; says Three circles for the states working, worn and failed. Arrows give the probabilities: working to worn 0.08, working to failed 0.02, worn to failed 0.20, failed to working 0.70. Loops show staying: working 0.90, worn 0.80, failed 0.30.; credit Drawn by Claude in Python]]

*The same table as a picture: one circle for each state, one arrow for each move that can happen.*

## Two steps ahead, by hand

The pump works today. What is the probability that it is in the state *failed* the day after tomorrow? Add up the three ways to get there:

- working, then working, then failed: 0.90 × 0.02 = 0.018
- working, then worn, then failed: 0.08 × 0.20 = 0.016
- working, then failed, then still failed: 0.02 × 0.30 = 0.006

The sum is **0.040**. This is row *working* of P multiplied by column *failed* of P, which is how matrices are multiplied. So the two-step probabilities are the entries of P × P = P², and the **n-step probabilities are the entries of Pⁿ**.

If the row vector **p₀** holds the probabilities of the states today, the probabilities after n steps are **pₙ = p₀Pⁿ**.

## The long run: the steady state

After many days the probabilities stop changing. They settle at the **steady state**, a set of probabilities **π** (one π_j for each state) with

πP = π and Σπ_j = 1.

The first equation says that one more step changes nothing.

**Two states, by hand.** A machine runs or is down, in steps of one hour. A running machine goes down in the next hour with probability a = 0.1. A machine that is down is running an hour later with probability b = 0.6. In the steady state the moves in the two directions balance: π_run × a = π_down × b. Together with π_run + π_down = 1 this gives

π_down = a/(a + b) = 0.1/0.7 = **0.143**, and π_run = 0.6/0.7 = 0.857.

In the long run the machine is down about 14 % of the hours.

**The mean return time.** If the share of steps spent in state j is π_j, then from one visit to the next takes on average **1/π_j** steps. For the machine, 1/0.143 = 7 hours from one hour that is down to the next one that is down. That mean includes the short gaps when the machine stays down.

## When the steady state exists

Two conditions matter (Ross, Chapter 4). The chains here have a finite number of states.

1. **Every state can be reached from every other**, in one step or several. The chain is then **irreducible**, and it has exactly one steady state. Each π_j is the long-run share of steps in state j.
2. **The chain is not tied to a cycle.** Such a chain is **aperiodic**. A chain that can stay where it is, with p_jj > 0 for at least one state, and that meets condition 1, is aperiodic. With both conditions, pₙ settles at π from **any** start.

Two cases show what goes wrong without them:

- A pump that is never repaired has a *failed* state it cannot leave. That is an **absorbing state**: p_jj = 1. In the long run the probability of *failed* goes to 1, and the useful question is how long it takes to get there.
- A valve that is open, closed, open, closed in strict turn is in each state half of the time. But its probabilities never settle: if it is open now, it is open for certain after 2, 4, 6 … steps.

The pump on this page meets both conditions. You can go from working to worn to failed and back to working, and every state can also be kept for a day.

## In Python and R

The Workbench has no Markov chain. This analysis is done in Python or R (item 0.2 says where to run them). `matrix_power(P, n)` is Pⁿ and `@` multiplies matrices. The steady state solves πP = π together with Σπ_j = 1: four equations in three unknowns. One of the four follows from the others, so least squares finds the exact solution.

```python
import numpy as np

states = ["Working", "Worn", "Failed"]
P = np.array([[0.90, 0.08, 0.02],
              [0.00, 0.80, 0.20],
              [0.70, 0.00, 0.30]])
print("Rows add to", P.sum(axis=1))

start = np.array([1.0, 0.0, 0.0])            # a pump that works today
for n in [1, 2, 7, 30]:
    after = start @ np.linalg.matrix_power(P, n)
    print("After", n, "days:", np.round(after, 4))

# Steady state: pi P = pi, and the probabilities add to 1
k = len(P)
A = np.vstack([P.T - np.eye(k), np.ones(k)])
b = np.append(np.zeros(k), 1.0)
pi = np.linalg.lstsq(A, b, rcond=None)[0]
for name, share in zip(states, pi):
    print(f"{name}: long-run share {share:.4f},",
          f"mean return time {1 / share:.2f} days")
```

It prints:

```text
Rows add to [1. 1. 1.]
After 1 days: [0.9  0.08 0.02]
After 2 days: [0.824 0.136 0.04 ]
After 7 days: [0.675  0.2407 0.0843]
After 30 days: [0.6482 0.2593 0.0926]
Working: long-run share 0.6481, mean return time 1.54 days
Worn: long-run share 0.2593, mean return time 3.86 days
Failed: long-run share 0.0926, mean return time 10.80 days
```

- **After 7 days** the pump that works today is in the state *failed* with probability **0.084**. This is not the chance of a failure at some time in the week. That is higher, 0.307, because a pump can fail and be repaired within the week.
- **In the long run** it is working 64.8 % of the days, worn 25.9 % and failed **9.3 %**, which is about 34 days in a year.
- It is seen failed once in **10.8 days** on average.

```r
P <- matrix(c(0.90, 0.08, 0.02,
              0.00, 0.80, 0.20,
              0.70, 0.00, 0.30), nrow = 3, byrow = TRUE)
rowSums(P)                                    # each row adds to 1
p <- c(1, 0, 0)                               # a pump that works today
for (day in 1:7) p <- p %*% P                 # one step a day
round(p, 4)                                   # 0.6750 0.2407 0.0843

k <- nrow(P)  # steady state: pi P = pi, sum = 1
A <- rbind(t(P) - diag(k), rep(1, k))
steady <- qr.solve(A, c(rep(0, k), 1))
round(steady, 4)                              # 0.6481 0.2593 0.0926
round(1 / steady, 2)  # mean return times: 1.54 3.86 10.80
```

`byrow = TRUE` matters: without it, R fills the matrix by columns, and the rows no longer add to 1.

[[illustration: m16-pump-probabilities; says Two panels of state probabilities against days from now. On the left the pump starts working, on the right it starts failed. In both panels the probabilities level off at the same dashed lines: working 0.648, worn 0.259, failed 0.093.; credit Drawn by Claude in Python]]

*Two different starts, one long run. After about two weeks it hardly matters how the pump started.*

[[see-example: 1]]

## Common mistakes

- **Rows and columns exchanged.** Here rows are *from* and columns are *to*, so rows add to 1. Some books write the matrix the other way round.
- **Multiplying one probability by n.** The chance of *failed* after 7 days is not 7 × 0.02. The chain can also leave a state and come back.
- **Reading π_j as "it will be so on that day"**. π_j is a probability for one far day, and a share over many days.
- **Quoting a steady state for a chain that has an absorbing state** and asking what share of the time the system works. It works until it is absorbed.
- **Trusting the Markov property without a look at the records.** Compare how often a worn pump fails after one day in that state and after ten.

## What to do next

The **Example** tab estimates a transition matrix from an inspection log. The **Exercise** tab has questions about an air compressor and other systems. For two of them you need Python or R.

[[example: From an inspection log to a forecast]]

A filter press is inspected every morning: *clean*, *fouled* or *blocked*. The log (illustrative) has 401 mornings in a row, so it has 400 moves from one morning to the next. This table counts them. The rows are the state **today**: the first row is clean, the second fouled, the third blocked. The columns are the state **tomorrow**.

[[data: st.m16.markov.eg]]

**Estimate P.** Divide each count by the total of its row. A filter that was clean today was seen 204 + 34 + 3 = 241 times, and it was fouled the next morning 34 times, so p̂ = 34/241 = 0.141. This is a Python or R calculation, not one of the Workbench's:

```python
import numpy as np

states = ["Clean", "Fouled", "Blocked"]
counts = np.array([[204, 34, 3],
                   [12, 85, 24],
                   [25, 2, 11]])      # rows: today, columns: tomorrow
P = counts / counts.sum(axis=1, keepdims=True)
print(np.round(P, 3))

k = len(P)
A = np.vstack([P.T - np.eye(k), np.ones(k)])
pi = np.linalg.lstsq(A, np.append(np.zeros(k), 1.0), rcond=None)[0]
print("Long-run shares:", np.round(pi, 4))
print("Blocked days in a year of 365:", round(365 * pi[2], 1))
print("Mean days from one blocked day to the next:", round(1 / pi[2], 1))

today = np.array([1.0, 0.0, 0.0])            # a clean filter today
for n in [1, 3, 7]:
    after = today @ np.linalg.matrix_power(P, n)
    print(f"P(blocked in {n} days) = {after[2]:.3f}")
```

It prints:

```text
[[0.846 0.141 0.012]
 [0.099 0.702 0.198]
 [0.658 0.053 0.289]]
Long-run shares: [0.6025 0.3025 0.095 ]
Blocked days in a year of 365: 34.7
Mean days from one blocked day to the next: 10.5
P(blocked in 1 days) = 0.012
P(blocked in 3 days) = 0.065
P(blocked in 7 days) = 0.093
```

```r
counts <- matrix(c(204, 34, 3,
                   12, 85, 24,
                   25, 2, 11), nrow = 3, byrow = TRUE)
P <- counts / rowSums(counts)  # each row divided by its own total
round(P, 3)
k <- nrow(P)
steady <- qr.solve(rbind(t(P) - diag(k), rep(1, k)), c(rep(0, k), 1))
round(steady, 4)                              # 0.6025 0.3025 0.0950
p <- c(1, 0, 0)
for (day in 1:7) p <- p %*% P
round(p, 3)  # the third is P(blocked in 7 days), 0.093
```

[[illustration: m16-filter-blocked; says Three curves of the probability that the filter is blocked against days from today, for a filter that is clean, fouled or blocked today. They start at 0, 0 and 1 and meet at the long-run share 0.095 after about a week.; credit Drawn by Claude in Python]]

**Read it.**

1. The filter is blocked on about 9.5 % of the days, close to **35 days a year**. If a blocked day costs 2,000 dollars, that is about 69,000 dollars a year, a number to compare with the price of a better filter.
2. **Today matters for about a week.** For tomorrow, a fouled filter is blocked with probability 0.198 and a clean one with 0.012. A week ahead, both are near 0.095.
3. **These are estimates.** The *blocked* row rests on only 38 mornings, so its probabilities are the least certain. 11 out of 38 is 0.29, with a standard error of about √(0.29 × 0.71/38) = 0.07.

Try it: change the 25 in the last row of `counts` to 5, a crew that seldom clears a blocked filter, and run the program again. The long-run share of blocked days rises from 0.095 to **0.174**, about 64 days a year.

[[example: How long does the pump stay worn?]]

The Workbench can answer one more question about the pump of the Learn page. A worn pump leaves the state *worn* on any day with probability 1 − 0.80 = **0.20**, whatever happened before. So the number of days until it leaves is **geometric** with p = 0.20 (item 4.6). Counting the day on which it leaves, the mean is 1/0.20 = **5 days**.

1. It starts at k = 3: P(X ≤ 3) = **0.488**. About half of the worn pumps have failed within three days.
2. **Move k to 7.** P(X > 7) = **0.2097**: one worn pump in five is still running, worn, after a week.
3. **Set the probability to 0.7**, the chance that a *failed* pump is repaired by the next morning. The mean falls to **1.43 days**.
4. **Set it to 0.1**, the chance that a *working* pump leaves its state. The mean is **10 days** of work before it becomes worn or fails.

[[try: st.m16.worn-days.try SuccessProbability=0.05..0.95 K=1..20 | Exactly AtMost MoreThan Mean figure=1]]
