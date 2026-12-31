---
id: st.m15.factorial
title: Two-level factorial designs
minutes: 60
objectives: [st.m15.o4]
builds-on: st.m15.comparing
example: st.m15.factorial.eg
exercise: st.m15.factorial.ex
reference: [factorial-designs]
terms: [Factorial design, Margin of error, Main effect, Coded variable, Lenth's method]
---

# Two-level factorial designs

Module 14's two-way ANOVA compared every combination of two factors. A process engineer usually has more than two factors that might matter (temperature, pressure, time, material, operator …) and a limited budget of runs. Changing one factor at a time is the instinct, and it is a poor plan: it uses many runs, gives each factor's effect at only one setting of the others, and cannot see an **interaction**, where the effect of one factor depends on another. The **2^k factorial design** answers all three: k factors, each at two levels, every combination run.

## The design

Each factor gets a **low** and a **high** level (two temperatures, two pressures, two suppliers). With k factors there are 2^k combinations: 4 for two factors, 8 for three, 16 for four. In the analysis each factor is **coded** −1 at its low level and +1 at its high level, and the factors are named by letters, A, B, C …. The runs are usually listed in **standard order**, A changing fastest:

| Run | A | B | C |
|---|---|---|---|
| 1 | − | − | − |
| 2 | + | − | − |
| 3 | − | + | − |
| 4 | + | + | − |
| 5 | − | − | + |
| 6 | + | − | + |
| 7 | − | + | + |
| 8 | + | + | + |

Three rules of planning come with it (Montgomery and Runger, Chapter 14):

- **Randomize** the order in which the runs are made, so that drift in the material, the instrument or the weather is not mistaken for an effect. Standard order is how the runs are listed, not how they are made.
- **Replicate** if you can: run each combination n times. Replicates measure the run-to-run noise (pure error) that the effects are tested against.
- **Block** what you cannot hold constant: if the runs need two days or two batches of material, put a balanced half of the design in each block. The price is that the block difference is confounded with one interaction, usually the highest-order one (ABC for a 2³ in two blocks), which can then no longer be estimated (Montgomery, *Design and Analysis of Experiments*, Chapter 7).

Two levels see only straight-line effects between them; whether the response curves in between is item 15.7's question.

## Effects from contrasts

The **main effect** of a factor is the mean response at its high level minus the mean at its low level. Its column of signs gives it as a **contrast**:

Effect of A = (Σ cᵢyᵢ) / (N/2),

where cᵢ is run i's coded level of A (−1 or +1) and N the number of runs. An **interaction** has a column too: the product of its factors' columns (the column AB is A × B, run by run). The AB effect is half the difference between the effect of A at high B and the effect of A at low B; a large AB means the factors do not act separately. Because every column is balanced and every pair of columns is **orthogonal** (their products sum to zero), each effect is estimated from all N runs, independently of the others.

Each effect has a sum of squares on one degree of freedom,

SS = (Σ cᵢyᵢ)² / N,

and with replicates the error sum of squares is what is left: SS_E = SS_T − Σ SS(effects), on N − 1 − (2^k − 1) = 2^k(n − 1) degrees of freedom. Each effect is tested by F = SS/MS_E on 1 and those degrees of freedom; equivalently, every effect has the standard error 2√(MS_E/N). The **coefficient** of an effect in the regression on the coded columns is half the effect, because the coded variable runs from −1 to +1, two units (Montgomery and Runger, Chapter 14).

## The Example: molding shrinkage

An injection-molded housing must shrink as little as possible. Three factors at two levels each, every combination run twice in random order (16 runs): barrel temperature 200 or 240 °C (A), injection pressure 60 or 90 MPa (B), hold time 4 or 8 s (C).

[[data: st.m15.factorial.eg]]

[[results: st.m15.factorial.eg]]

Reading the effects table, largest first. Each effect is a difference of two percentages, so its unit is the **percentage point** (point, for short):

- **A, temperature: −0.360 points** (F = 482, p < 0.0001). The hotter barrel shrinks less.
- **C, hold time: −0.235 points** (F = 205, p < 0.0001). Holding longer packs more material in.
- **AC: +0.1475 points** (F = 81, p < 0.0001). Temperature and hold time interact.
- **B, pressure: +0.1025 points** (F = 39, p = 0.0002), smaller but real.
- AB (p = 0.065), BC (p = 0.77) and ABC (p = 0.13) are not significant.

MS_E = 0.001075 on 8 degrees of freedom (from the replicates), so every effect has the standard error 2√(0.001075/16) = 0.0164 points.

**Read the interaction before the main effects it involves.** The effect of temperature at short hold time is A − AC = −0.360 − 0.1475 = **−0.51 points**; at long hold time it is A + AC = −0.360 + 0.1475 = **−0.21 points**. Temperature matters most when the hold is short. The four cell means show the same: 1.975 % (low A, short hold), 1.468 % (high A, short), 1.593 % (low A, long), 1.380 % (high A, long). The lowest shrinkage is at high temperature, long hold and low pressure (1.30 % in its two runs).

[[figure: st.m15.factorial.eg 4]]

[[figure: st.m15.factorial.eg 1]]

[[see-example: 1]]

## One run per combination: Lenth's method

Replicates cost runs: a replicated 2⁴ is 32 runs. With **one replicate** and every interaction in the model, the 2^k − 1 effects use all the degrees of freedom and nothing is left for error. Two facts rescue the analysis. Most effects in a real process are small (the **sparsity-of-effects** principle), so the many small effects are a sample of pure noise. And their sizes measure that noise. **Lenth's method** (Lenth, 1989) turns this into numbers:

- s₀ = 1.5 × median |effect|;
- the pseudo standard error PSE = 1.5 × median of the |effects| smaller than 2.5·s₀;
- the **margin of error** ME = t(0.975, m/3) × PSE, m the number of effects and 0.975 the area below t; an effect whose size |effect| is larger than ME is active at about the 5 % level;
- the stricter **simultaneous margin** SME = t(γ, m/3) × PSE, γ = (1 + 0.95^(1/m))/2, allows for judging all m effects at once: compare |effect| with it in the same way.

The same idea is drawn as the **normal probability plot of the effects**: the noise effects lie on a straight line through zero, and the active ones fall off it. The second example on the Example tab is a plasma etcher studied in an unreplicated 2⁴.

## In Python and R

```python
import numpy as np, pandas as pd
import statsmodels.formula.api as smf
from statsmodels.stats.anova import anova_lm
A = np.tile([-1, 1], 8); B = np.tile([-1, -1, 1, 1], 4); C = np.tile([-1] * 4 + [1] * 4, 2)
y = np.array([1.88, 1.42, 2.03, 1.54, 1.56, 1.27, 1.59, 1.48,
              1.97, 1.40, 2.02, 1.51, 1.59, 1.33, 1.63, 1.44])
print((A * C) @ y / 8)              # the AC effect, 0.1475
fit = smf.ols('y ~ A * B * C', pd.DataFrame({'A': A, 'B': B, 'C': C, 'y': y})).fit()
print(2 * fit.params)               # every effect is twice its coefficient
print(anova_lm(fit, typ=2))         # A:C  F = 80.95
```

```r
A <- rep(c(-1, 1), 8); B <- rep(c(-1, -1, 1, 1), 4); C <- rep(rep(c(-1, 1), each = 4), 2)
y <- c(1.88, 1.42, 2.03, 1.54, 1.56, 1.27, 1.59, 1.48,
       1.97, 1.40, 2.02, 1.51, 1.59, 1.33, 1.63, 1.44)
fit <- lm(y ~ A * B * C)
2 * coef(fit)                       # the effects
anova(fit)                          # A:C  F = 80.95
```

The program's own code for the Example, with every result printed:

[[code: st.m15.factorial.eg]]

## Common mistakes

- **Running the combinations in standard order.** Randomize, or a drift becomes an effect.
- **Judging a main effect alone when its interaction is active.** Read the interaction first, from the cell means.
- **Confusing the effect with the coefficient.** The effect is twice the coefficient on the coded column.
- **Calling an unreplicated design untestable.** Use Lenth's method, or pool the higher-order interactions into error if they can be assumed negligible.

## What to do next

On the **Exercise** tab, analyze a 2³ factorial on the strength of an adhesive bond.

[[example: Molding shrinkage: read the effects]]

The sixteen molding runs of the Learn page, every interaction in the model, the AC effect read: **0.1475 percentage points**, F = **80.95**, MS_E = **0.001075** on 8 degrees of freedom.

1. **Read another effect**: type *B* in Effect to read. The pressure effect is **0.1025 points**, p = **0.0002**. Type *Pressure\*Temperature*: the AB effect, **0.035 points**, p = **0.065**.
2. **Pool the three-factor interaction**: set Terms in the model to *Main effects and two-factor interactions*. ABC, small (0.0275 points), joins the error: the error degrees of freedom go from 8 to **9**, MS_E from 0.0011 to **0.0013**, and every conclusion stands.
3. **Main effects only**: type *A* in Effect to read (AC is about to leave the model: Effect to read would say it is pooled), then set Terms in the model to *Main effects only*. The three two-factor interactions are pooled, AC among them. AC is large, so MS_E grows to **0.0086**, and A's F falls from 482 to about **60**: pooling a term that is not negligible inflates the error. Decide what to pool before looking at the effects.

[[try: st.m15.factorial.try Terms EffectOf | ActiveEffects ChosenEffect ChosenF ChosenP MsError DfError figure=1]]

[[example: Plasma etch rate: an unreplicated 2⁴]]

Sixteen runs of a plasma etcher, one per combination of four factors: power (A), gas flow (B), chamber pressure (C) and electrode gap (D). Every interaction is in the model, so there is no error to test against, and Lenth's method judges the effects. Effect to read starts at AC.

1. **Read the margins.** Lenth's PSE is **2.25 nm/min**, the margin of error **5.78** and the simultaneous margin **11.74**. Power (A, **+77.25**), pressure (C, **−42.5**) and their interaction (AC, **−27.75**) are far beyond both in size, whatever their sign. In the normal plot they sit off the line through zero that the other effects follow.
2. **Read B**: the gas flow effect is **9.5 nm/min**, beyond the margin of error but inside the simultaneous margin: possibly real, worth confirming in a follow-up run.
3. **Pool the higher interactions**: type *B* in Effect to read, then set Terms in the model to *Main effects and two-factor interactions*. The five three- and four-factor interactions become the error (MS_E **37.7** on 5 degrees of freedom), and B's F is **9.58**, p = **0.027**: the same verdict by another route. Type *D*: the gap (4.75) has p = **0.18**.

[[try: st.m15.unreplicated.try Terms EffectOf | ActiveEffects ChosenEffect LenthPse LenthMargin LenthSimultaneous ChosenP MsError DfError figure=2]]
