---
id: st.m15.fractional
title: Fractional factorial designs
minutes: 45
objectives: [st.m15.o4]
builds-on: st.m15.factorial
example: st.m15.fractional.eg
quiz: quizzes/m15-fractional.json
reference: [factorial-designs]
terms: [Factorial design, Fractional factorial design, Defining relation, Alias, Resolution]
---

# Fractional factorial designs

A full 2^k grows fast: 32 runs for five factors, 128 for seven. Early in a study, when the question is only *which of these factors matter?* (a **screening** experiment), that is more than the question needs. Of a 2⁷'s 127 effects, 99 are interactions of three or more factors, and those are almost always negligible. A **fractional factorial** runs a planned half, quarter or smaller part of the combinations, and gives up information only about effects one is willing to assume away.

## Building a half fraction

A 2^(k−1) design (a **half fraction**, 2^(k−1) runs) is built in two steps:

1. Write the full factorial in the first k − 1 factors.
2. Set the last factor by a **generator**: its column is the product of the others' columns. For four factors in 8 runs: a full 2³ in A, B, C, and **D = ABC**.

Multiplying both sides of D = ABC by D (and D × D = I, a column of +1's) gives the **defining relation** I = ABCD. Every column multiplied by ABCD gives a column the design cannot tell it from: A × ABCD = BCD (since A² = I), so **A = BCD**; AB × ABCD = CD, so **AB = CD**. Effects with the same column are **aliases**: the design estimates their sum, not each alone. The half fraction of four factors has these alias pairs:

| Estimated | Is really |
|---|---|
| A | A + BCD |
| B | B + ACD |
| C | C + ABD |
| D | D + ABC |
| AB | AB + CD |
| AC | AC + BD |
| AD | AD + BC |

## Resolution

The **resolution** of a fraction is the length of the shortest word in its defining relation (Montgomery and Runger, Chapter 14):

- **Resolution III**: main effects are aliased with two-factor interactions (I = ABC). Use with care.
- **Resolution IV**: main effects are clear of two-factor interactions (aliased with three-factor ones), but two-factor interactions are aliased with each other (I = ABCD, as above).
- **Resolution V**: main effects and two-factor interactions are clear of each other (I = ABCDE, 16 runs for five factors).

A higher resolution often needs more runs, but the generator matters too: for four factors in 8 runs, D = AB gives resolution III and D = ABC gives resolution IV. A common plan is to screen with a resolution IV fraction, and then **de-alias** what matters with a follow-up fraction (a *fold-over*) or a full factorial in the few active factors.

Smaller fractions use more generators: a 2^(k−2) quarter fraction has two generators, and its defining relation has three words (the two and their product). The Workbench finds the defining relation, the aliases and the resolution from the runs themselves.

## The Example: catalyst yield in eight runs

Four factors of a catalytic reaction in a 2⁴⁻¹ half fraction with D = ABC: temperature 150 or 170 °C (A), catalyst concentration 2 or 4 % (B), stirring 300 or 500 rpm (C), and time 30 or 60 min (D).

[[data: st.m15.fractional.eg]]

[[results: st.m15.fractional.eg]]

The Workbench recognizes a **2^(4−1) fractional factorial, resolution IV**, defining relation **I = ABCD**. With main effects only in the model, the three two-factor alias pairs (AB = CD, AC = BD, AD = BC) are pooled into error, giving 3 error degrees of freedom. That is a plan made **before** the data: the chemists expected two-factor interactions to be small, and then their pooled mean square (MS_E = 0.285) is a fair noise estimate. (Pooling the estimates that turn out smallest, after looking, would make MS_E too small and the p-values too optimistic; Lenth's method, on the Example tab, is the honest check then.) Then, in percentage points of yield:

- **A, temperature: +11.75 points** (p = 0.0001), really A + BCD;
- **D, time: +7.95 points** (p = 0.0002), really D + ABC;
- **C, stirring: +7.35 points** (p = 0.0003);
- **B, concentration: +0.85 points** (p = 0.11), not significant.

Each main effect carries a three-factor interaction with it, which the resolution IV design accepts as negligible. Eight runs point to three factors that matter: A, C and D. The same runs are also a **full 2³ in A, C and D** (a resolution IV half fraction projects onto any three of its factors as a full factorial). So there are estimates for AC and AD too, but each is still a sum: AC + BD and AD + BC. To read them as AC and AD alone, you must assume that BD and BC are negligible. The small main effect of B does not prove that, because a factor with a weak main effect can still interact. A follow-up fraction can separate the pairs, and its runs also check the three main effects.

[[figure: st.m15.fractional.eg 1]]

[[see-example: 1]]

## In Python and R

```python
import numpy as np, itertools
A, B, C = np.array(list(itertools.product([-1, 1], repeat=3)))[:, ::-1].T   # a full 2^3, A fastest
D = A * B * C                                     # the generator D = ABC
y = np.array([56.3, 75.9, 64.4, 68.2, 70.9, 74.7, 64.4, 84.2])
print(np.all(A * B * C * D == 1))                 # the defining relation I = ABCD
for name, c in {'A': A, 'B': B, 'C': C, 'D': D, 'AB=CD': A * B}.items():
    print(name, c @ y / 4)                        # effect = contrast / (N/2)
```

```r
d <- expand.grid(A = c(-1, 1), B = c(-1, 1), C = c(-1, 1))   # A changes fastest
d$D <- d$A * d$B * d$C
y <- c(56.3, 75.9, 64.4, 68.2, 70.9, 74.7, 64.4, 84.2)
fit <- lm(y ~ A + B + C + D, data = d)
2 * coef(fit)[-1]                                 # A 11.75, B 0.85, C 7.35, D 7.95
anova(fit)
```

The program's own code for the Example, with every result printed:

[[code: st.m15.fractional.eg]]

## Common mistakes

- **Reading an aliased estimate as one effect.** "A = 11.75" is A + BCD; say so.
- **Choosing a resolution III design** when two-factor interactions are likely: a main effect could be an interaction in disguise.
- **Pooling interactions into error without a reason** to believe they are small. Look at them first (the Example tab shows how).
- **Forgetting to randomize** the 8 runs because they are few.

## What to do next

The **Exercise** tab has questions on generators, defining relations, aliases and resolution.

[[example: Catalyst yield: the aliases of a half fraction]]

The eight catalyst runs with main effects and two-factor interactions in the model: seven estimates, and no error degrees of freedom left, so Lenth's method judges them. Effect to read starts at AB.

1. **Read the aliases**: A = BCD, B = ACD, C = ABD, D = ABC, **AB = CD, AC = BD, AD = BC**. The AB estimate is **0.05 percentage points**, and so is AC; AD is **0.65**. Lenth's margin of error is **1.98**: only A, D and C are beyond it.
2. **Ask for an alias**: type *CD* in Effect to read. The answer is the AB estimate, **0.05 points**: the design cannot tell AB from CD.
3. **Main effects only**: type *A* in Effect to read (AB is about to be pooled), then set Terms in the model to *Main effects only*. The three interaction estimates (0.05, 0.05, 0.65) become the error, MS_E = **0.285** on 3 degrees of freedom, and each main effect gets an F-test. This is fair because it was planned (two-factor interactions expected small); pooling only after seeing that they are small would make the p-values too optimistic.

[[try: st.m15.fractional.try Terms EffectOf | Design DefiningRelation AliasStructure ActiveEffects ChosenEffect LenthMargin MsError DfError figure=2]]
