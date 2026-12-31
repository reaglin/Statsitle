---
id: st.m17.control-charts
title: Control charts and capability
minutes: 60
objectives: [st.m17.o2]
builds-on: st.m17.multivariate
example: st.m17.control-charts.eg
quiz: quizzes/m17-control-charts.json
reference: [control-charts-capability]
terms: [Control chart, Common-cause variation, Special-cause variation, Control limits, Western Electric rules, Specification limits, Process capability]
---

# Control charts and capability

Item 1.6 drew a first control chart: values in time order, a center line, and limits three standard deviations away. This item adds what a plant uses every day: charts of small samples, charts of single values and of proportions, rules for reading them, and the question that comes after them. A process may be steady. Is it good enough?

## Two kinds of variation

**Common-cause variation** is the scatter a process always has: many small influences, none of them worth a search. **Special-cause variation** comes from something that is not always there: a broken tool, a new batch, a wrong setting. A **control chart** separates the two. A process with common causes only is **in control**, or stable: its future can be predicted within limits.

The two call for different actions. Find and remove a special cause. To reduce common-cause variation, change the process itself. Adjusting a stable process after each value usually makes it more variable.

## The X-bar and R charts

Every so often, take a **subgroup** of n items made close together (n is often 4 or 5). For each subgroup, find its mean x̄ and its range R, the largest value minus the smallest. The items in a subgroup are made under the same conditions, so R measures common-cause variation. A change between subgroups shows in x̄.

With m subgroups from a stable period (20 to 25 is the usual advice), let x̿ be the mean of the subgroup means and R̄ the mean range. The **control limits** are

- X-bar chart: x̿ ± A₂·R̄;
- R chart: from D₃·R̄ to D₄·R̄.

They sit at three standard errors. For a normal process, the mean range is d₂·σ, so **σ̂ = R̄/d₂**, and A₂ = 3/(d₂√n). The constants are tabulated:

| n | A₂ | D₃ | D₄ | d₂ |
|---|---|---|---|---|
| 2 | 1.880 | 0 | 3.267 | 1.128 |
| 3 | 1.023 | 0 | 2.574 | 1.693 |
| 4 | 0.729 | 0 | 2.282 | 2.059 |
| 5 | 0.577 | 0 | 2.114 | 2.326 |
| 6 | 0.483 | 0 | 2.004 | 2.534 |
| 7 | 0.419 | 0.076 | 1.924 | 2.704 |
| 8 | 0.373 | 0.136 | 1.864 | 2.847 |
| 9 | 0.337 | 0.184 | 1.816 | 2.970 |
| 10 | 0.308 | 0.223 | 1.777 | 3.078 |

**By hand.** Twenty-five subgroups of n = 5 blocks have x̿ = 50.020 mm and R̄ = 0.040 mm.

- X-bar limits: 50.020 ± 0.577 × 0.040 = **49.997 and 50.043 mm**.
- R chart: 0 to 2.114 × 0.040 = **0.085 mm**.
- σ̂ = 0.040/2.326 = **0.0172 mm**.

Read the R chart first. If the ranges are not in control, R̄ does not describe one process, and the X-bar limits have no meaning.

## Single values, and proportions

**Individuals and moving range.** Sometimes there is one value at a time: one batch a day, one test a shift. The **moving range** MR is the size of the change from one value to the next. The limits are x̄ ± 2.66·MR̄ for the values (2.66 is 3/1.128, because a moving range is a range of two) and 3.267·MR̄ for the moving ranges. Six viscosities, 84, 86, 85, 88, 84 and 86 mPa·s, have the moving ranges 2, 1, 3, 4 and 2, with mean 2.4. With x̄ = 85.5, the limits are 85.5 ± 6.38, or **79.1 and 91.9 mPa·s**. (Six values only show the arithmetic; use 20 or more.) This chart is sensitive to a non-normal shape and to values that depend on the one before.

**The p chart** follows a proportion defective. With p̄ the overall proportion and n items inspected each time, the limits are p̄ ± 3√(p̄(1 − p̄)/n). For p̄ = 0.03 and n = 200: 0.03 ± 3 × 0.01206, so the upper limit is **0.066**. The lower one is negative, and is set to **0**. The items must be independent, with the same chance of a defect.

## Rules for reading a chart

One point beyond a limit is a signal. A smaller change can show earlier, as a pattern. The first four **Western Electric rules** (1956) divide each side of the center line into zones one standard error wide. Signal when:

1. one point is beyond 3σ;
2. two of three points in a row are beyond 2σ, on the same side;
3. four of five points in a row are beyond 1σ, on the same side;
4. eight points in a row are on the same side of the center line.

Here σ is the standard deviation of the plotted point: for x̄, one third of the distance from the center line to a limit.

More rules find changes sooner and give more false alarms. For a stable normal process with known limits, rule 1 alone gives a false alarm about once in 370 points; all four together, about once in 92. Choose the rules before you look.

## Control limits are not specification limits

**Control limits** come from the data: they say what the process does. **Specification limits** come from the design: they say what the customer accepts, for single parts. Never draw specification limits on an X-bar chart. Means vary less than single parts, so a mean can be inside the specification while parts are outside.

**Process capability** compares the two. With a lower and an upper specification limit, LSL and USL:

Cp = (USL − LSL)/(6σ̂),  Cpk = the smaller of (USL − x̿) and (x̿ − LSL), divided by 3σ̂.

Cp asks whether the spread could fit. Cpk also asks whether the process is centered; it is at most Cp, and equal to it when the process is centered.

**By hand.** The blocks above have a specification of 50.00 ± 0.06 mm. Cp = 0.12/(6 × 0.0172) = **1.16**. The mean is 0.020 mm high, so Cpk = 0.040/(3 × 0.0172) = **0.78**. The spread would fit, but the process is off center: about 1 % of the blocks are too long. Many customers ask for at least 1.33.

Two conditions. The process must be **in control**, or there is no single σ to use. And a statement such as "Cpk 1 means 0.13 % beyond the nearer limit" needs an approximately normal process.

[[see-example: 1]]

## In Python and R

X-bar, R and p charts are done in Python or R (item 0.2 shows where to run a program). This one repeats the cases worked by hand:

```python
import numpy as np

A2, D4, d2 = 0.577, 2.114, 2.326               # n = 5
center, r_bar = 50.020, 0.040
half = A2 * r_bar
print("X-bar limits:", round(center - half, 3), round(center + half, 3))
print("R chart upper limit:", round(D4 * r_bar, 3))
sigma = r_bar / d2
LSL, USL = 49.94, 50.06
print("Cp:", round((USL - LSL) / (6 * sigma), 2))
print("Cpk:", round(min(USL - center, center - LSL) / (3 * sigma), 2))

x = np.array([84, 86, 85, 88, 84, 86])         # individuals
mr_bar = np.abs(np.diff(x)).mean()
limits = x.mean() + np.array([-2.66, 2.66]) * mr_bar
print("Individuals limits:", limits.round(1))

p, n = 0.03, 200                               # p chart
half = 3 * np.sqrt(p * (1 - p) / n)
print("p limits:", round(max(0, p - half), 3), round(p + half, 3))
```

```text
X-bar limits: 49.997 50.043
R chart upper limit: 0.085
Cp: 1.16
Cpk: 0.78
Individuals limits: [79.1 91.9]
p limits: 0 0.066
```

```r
A2 <- 0.577; D4 <- 2.114; d2 <- 2.326
center <- 50.020; r_bar <- 0.040
center + c(-1, 1) * A2 * r_bar              # X-bar limits
D4 * r_bar                                  # R chart upper limit
sigma <- r_bar / d2
(50.06 - 49.94) / (6 * sigma)               # Cp
min(50.06 - center, center - 49.94) / (3 * sigma)    # Cpk
x <- c(84, 86, 85, 88, 84, 86)
mean(x) + c(-2.66, 2.66) * mean(abs(diff(x)))        # individuals
p <- 0.03; n <- 200
pmax(0, p + c(-3, 3) * sqrt(p * (1 - p) / n))        # p chart
```

**In the Workbench**, the third figure of *Descriptive statistics* is an individuals chart with the limits x̄ ± 3s. That s includes any drift between the values, so when the process has moved, its limits are often wider than those from the moving range. *Continuous distribution* gives the share of parts between two specification limits (the second example).

## Common mistakes

- **Using specification limits as control limits**, or the other way around.
- **Setting limits from a period that includes a special cause.** Find the cause, leave those subgroups out, and calculate again.
- **Using A₂ for the wrong n.** Each subgroup size has its own row.
- **Reporting Cpk for a process that is not in control.**
- **Recalculating the limits after every new point.** Set them from the stable period, and keep them until the process is changed on purpose.

## What to do next

On the **Exercise** tab, a filling line's ten subgroups of n = 4: limits, capability, and a signal to recognize. Copy this into Python. For R, change each `[` to `c(` and each `]` to `)`:

```python
# both in grams
means = [501.2, 499.6, 500.4, 500.9, 499.1,
         500.2, 499.8, 500.7, 499.5, 500.6]
ranges = [4.1, 3.2, 5.0, 3.6, 4.4, 2.9, 3.8, 4.6, 3.1, 4.3]
```

[[example: A boring machine: X-bar and R charts, then a signal]]

**The question.** A machine bores holes of 25.000 mm. Each value below is the deviation from 25.000 mm in micrometers (µm), and each row is a subgroup of five holes (illustrative data). Subgroups 1 to 20 come from a stable period and set the limits. Subgroups 21 to 28 are the next shift. Did something change? The specification is 0 ± 30 µm.

[[data: st.m17.bores.eg]]

**The program.**

```python
import numpy as np

x = np.array([
    [-7, 2, -15, 6, 10], [-4, 4, 2, -4, -8], [-18, 13, 0, 23, 7],
    [3, -6, 13, -5, 14], [-4, 2, -14, 21, -1], [-3, 7, -8, 7, -11],
    [5, -9, -17, -5, -13], [5, 0, 5, 1, -3], [0, 9, -2, -7, -9],
    [-2, -7, 17, -11, -10], [-3, 6, -2, -9, -7], [-3, 9, -9, -1, -6],
    [3, 4, -13, 21, 2], [-5, -8, -2, 0, 5], [0, 4, -14, -7, -9],
    [1, 4, -13, -2, 7], [8, -10, 5, 3, -4], [18, -10, -2, 4, 2],
    [-2, 12, 13, 8, 9], [0, -10, 20, -9, 20], [7, 10, 6, 17, 3],
    [25, 13, 10, 3, 11], [8, 25, 16, -6, 22], [-13, 22, -9, 8, 15],
    [8, -2, 19, -8, -5], [20, 0, 10, 15, 7], [10, 9, 10, 19, 16],
    [11, 16, 3, 1, -1]])
means = x.mean(axis=1)
ranges = x.max(axis=1) - x.min(axis=1)

A2, D4, d2 = 0.577, 2.114, 2.326                     # n = 5
center = means[:20].mean()             # the stable period only
r_bar = ranges[:20].mean()
half = A2 * r_bar
print("Center line:", center.round(2), " mean range:", r_bar.round(1))
print("X-bar limits:", np.round([center - half, center + half], 2))
print("R chart upper limit:", (D4 * r_bar).round(1))
print("Largest range:", ranges.max())

z = (means - center) / (half / 3)      # in standard errors
print("Largest |z| in subgroups 1-20:", np.abs(z[:20]).max().round(2))
for i in range(20, 28):
    notes = []
    if abs(z[i]) > 3:
        notes.append("rule 1")
    three = z[i-2:i+1]                 # this point and two before
    if (three > 2).sum() >= 2 or (three < -2).sum() >= 2:
        notes.append("rule 2")
    print("Subgroup", i + 1, " mean", means[i].round(1),
          " z", z[i].round(2), " ", ", ".join(notes))

sigma = r_bar / d2
nearer = min(30 - center, center + 30)
print("sigma:", sigma.round(2), " Cp:", (60 / (6 * sigma)).round(2),
      " Cpk:", (nearer / (3 * sigma)).round(2))
```

```text
Center line: 0.01  mean range: 21.8
X-bar limits: [-12.57  12.59]
R chart upper limit: 46.1
Largest range: 41
Largest |z| in subgroups 1-20: 1.91
Subgroup 21  mean 8.6  z 2.05
Subgroup 22  mean 12.4  z 2.96   rule 2
Subgroup 23  mean 13.0  z 3.1   rule 1, rule 2
Subgroup 24  mean 4.6  z 1.09   rule 2
Subgroup 25  mean 2.4  z 0.57
Subgroup 26  mean 10.4  z 2.48
Subgroup 27  mean 12.8  z 3.05   rule 1, rule 2
Subgroup 28  mean 6.0  z 1.43   rule 2
sigma: 9.37  Cp: 1.07  Cpk: 1.07
```

[[illustration: m17-xbar-r-charts; says Two charts of 28 subgroups. Above, the subgroup means with limits near plus and minus 12.6 micrometers, all inside for subgroups 1 to 20 and mostly high after that, with subgroups 23 and 27 above the upper limit. Below, the ranges, all under the upper limit of 46.1.; credit Drawn by Claude in Python]]

**The reading.**

- **R chart:** every range is below 46.1 µm, so there is no sign that the spread within subgroups has grown.
- **X-bar chart, stable period:** the 20 means stay within 1.91 standard errors of the center line. The limits are fit for use.
- **X-bar chart, next shift:** subgroups 21 and 22 are both beyond 2σ on the high side, so rule 2 signals at subgroup **22**. Subgroup **23** is above the upper limit, and rule 1 signals too. The holes have become larger: look for a special cause, such as a new tool or a changed offset. The program checks rules 1 and 2 only. By rules 3 and 4, the chart also signals from subgroups 23 and 24 on.
- **Capability of the stable process:** Cp and Cpk are both **1.07**, because the process is very nearly centered. It just fits. This value does not describe the next shift: that process is not in control.

**The same in R.** With the values in a matrix `x`, `means <- rowMeans(x)` and `ranges <- apply(x, 1, function(v) max(v) - min(v))`; the rest is the same arithmetic.

[[example: Capability: move the mean, then shrink the spread]]

The blocks of the Learn page, as a normal distribution with mean **50.02 mm** and σ = **0.0172 mm**. The shaded area is the share between the specification limits, 49.94 and 50.06 mm: **0.9900**. Cpk is 0.78.

1. **Center the process.** Move the mean to *50.00*. The share inside rises to **0.9995**. Cpk is now equal to Cp, 1.16.
2. **Put the mean back to 50.02 and shrink the spread** to *0.0103*. The share inside is **0.9999**: Cp is now 1.94, and Cpk is 1.29.
3. **Move the mean to 50.04** with the small spread. The share falls to **0.9739**. A process with a small spread still makes bad parts when it is far off center.

[[try: st.m17.capability.try Mu=49.98..50.05 Sigma=0.005..0.03 | Between StandardDeviation figure=1]]
