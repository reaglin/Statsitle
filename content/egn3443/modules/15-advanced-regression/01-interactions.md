---
id: st.m15.interactions
title: Multiple regression in depth
minutes: 55
objectives: [st.m15.o1]
example: st.m15.interactions.eg
exercise: st.m15.interactions.ex
reference: [advanced-regression]
terms: [F-test, Multiple regression, Indicator variable, Interaction term, Partial F-test]
---

# Multiple regression in depth

Module 12's model, ŷ = b₀ + b₁x₁ + … + bₖxₖ, assumes that each predictor has **one** effect, the same whatever the others are doing. Engineering is full of cases where that is false. Coolant helps a cut more at a high feed than at a low one. A new electrode may make strength rise faster with current. A catalyst may matter only above a certain temperature. This item adds three tools to multiple regression: the **indicator variable**, the **interaction term**, and the **partial F-test** that judges a group of terms together.

## Indicator variables: a category in the equation

A predictor need not be a measurement. A factor with two categories (dry or flood coolant, old or new electrode, supplier A or B) goes into the model as an **indicator variable** (also called a dummy variable): a column that is 0 for one category and 1 for the other. In

Roughness = b₀ + b₁·Feed + b₂·Coolant,

with Coolant = 0 for a dry cut and 1 for a flooded one, the dry cuts follow the line b₀ + b₁·Feed and the flooded cuts the line (b₀ + b₂) + b₁·Feed. The coefficient b₂ is the difference between the two categories **at the same feed**: two parallel lines, b₂ apart.

A factor with c categories needs c − 1 indicators, each 0 or 1, and the category with all of them 0 is the **reference** the others are compared with. (Coding three suppliers as 1, 2, 3 in one column would force the difference between suppliers 1 and 3 to be twice that between 1 and 2, which nothing guarantees.)

## Interaction terms: when one effect depends on another

Parallel lines say the coolant lowers the roughness by the same amount at every feed. To let the slope differ too, add the **interaction term**, the product of the two columns:

Roughness = b₀ + b₁·Feed + b₂·Coolant + b₃·Feed·Coolant.

For dry cuts (Coolant = 0) the line is b₀ + b₁·Feed. For flooded cuts (Coolant = 1) it is (b₀ + b₂) + (b₁ + b₃)·Feed. So **b₃ is the change in the slope** of Feed when the coolant is switched on, and the two lines can now cross or fan out. The same product works for two measured predictors: in ŷ = b₀ + b₁x₁ + b₂x₂ + b₃x₁x₂ the slope of x₁ is b₁ + b₃x₂, so the effect of x₁ grows or shrinks with x₂ (Montgomery and Runger, Chapter 12).

Two rules go with interaction terms:

- **Keep the parts with the product.** When x₁x₂ is in the model, keep x₁ and x₂ too, even if one of them has a large p-value (the *hierarchy principle*). Without them the product term would be measured from an arbitrary zero.
- **Read a main coefficient as a slope at zero.** With the interaction in the model, b₂ (Coolant) is the difference between the categories **where Feed = 0**, not an overall coolant effect. If 0 is outside the data, b₂ alone is not worth interpreting; the two fitted lines are.

## The Example: feed rate and coolant

Sixteen cuts on a lathe, eight dry and eight with flood coolant, at feed rates from 0.10 to 0.45 mm/rev; the response is the surface roughness Ra (µm).

[[data: st.m15.interactions.eg]]

[[results: st.m15.interactions.eg]]

The fitted model is

Roughness = 0.285 + 6.331·Feed − 0.122·Coolant − 3.010·Feed·Coolant.

- **Dry cuts** (Coolant = 0): Roughness = 0.285 + 6.331·Feed, so Ra rises 0.63 µm for each 0.1 mm/rev of feed.
- **Flooded cuts** (Coolant = 1): Roughness = (0.285 − 0.122) + (6.331 − 3.010)·Feed = 0.163 + 3.321·Feed, about half the slope.

The interaction coefficient b₃ = −3.010 µm per mm/rev has p < 0.0001: the coolant changes how fast roughness grows with feed. At a feed of 0.10 mm/rev the coolant saves 0.918 − 0.495 = 0.42 µm; at 0.40 it saves 2.818 − 1.491 = 1.33 µm. The Coolant coefficient itself, −0.122 with p = 0.36, is the difference at a feed of 0, where no cut was made: it says nothing about the coolant's value and is kept only because the interaction is in the model.

[[figure: st.m15.interactions.eg 1]]

[[see-example: 1]]

## The partial F-test: several terms at once

Does the coolant matter **at all**? That question is about two coefficients at once, b₂ and b₃, so a single t-test cannot answer it. The **partial F-test** (or extra-sum-of-squares test) compares the full model with a reduced one that leaves the q terms out:

F = [ (SS_E(reduced) − SS_E(full)) / q ] / MS_E(full),

on q and n − p degrees of freedom, where p is the number of coefficients of the full model (Montgomery and Runger, Chapter 12, "tests on subsets of coefficients"). The numerator is how much the q terms lower the error sum of squares, per term; the denominator is the noise. With one term, the partial F is the square of that term's t.

For the coolant, the reduced model is Roughness on Feed alone, with SS_E = 4.2026. The full model has SS_E = 0.1171 and MS_E = 0.1171/12 = 0.00976. So

F = [(4.2026 − 0.1171)/2] / 0.00976 = 2.0428 / 0.00976 = **209.3**, on 2 and 12 degrees of freedom, p < 0.0001.

The coolant matters. In the Workbench, name the terms in **Terms to test together** (here *Coolant, Feed\*Coolant*), and read **Partial F** and its p-value.

## A note on interactions and VIF

An interaction term is built from its parts, so it is often correlated with them (in the coded designs of item 15.5 it is not). The VIF of Feed·Coolant here is 7.8 (Module 13 called above 5 a warning). That inflation is mostly an artifact of where zero is. Centering a measured predictor (subtracting its mean before forming the product) can lower it. Here, centering Feed takes it from 7.8 to 2.0, without changing the fitted lines, R² or the test of the interaction. Item 15.2 shows the same for x².

## In Python and R

```python
import numpy as np, pandas as pd
import statsmodels.formula.api as smf
d = pd.DataFrame({
    'feed': [0.10, 0.15, 0.20, 0.25, 0.30, 0.35, 0.40, 0.45] * 2,
    'coolant': [0] * 8 + [1] * 8,
    'ra': [0.9, 1.3, 1.43, 1.8, 2.31, 2.62, 2.82, 3.03,
           0.48, 0.63, 0.97, 0.91, 1.13, 1.26, 1.62, 1.61]})
full = smf.ols('ra ~ feed * coolant', d).fit()   # feed + coolant + feed:coolant
reduced = smf.ols('ra ~ feed', d).fit()
print(full.params)                 # 0.2852, 6.3310, -0.1224, -3.0095
print(full.compare_f_test(reduced))  # F 209.29, p 4.7e-10, q 2
```

```r
d <- data.frame(feed = rep(c(0.10, 0.15, 0.20, 0.25, 0.30, 0.35, 0.40, 0.45), 2),
                coolant = rep(c(0, 1), each = 8),
                ra = c(0.9, 1.3, 1.43, 1.8, 2.31, 2.62, 2.82, 3.03,
                       0.48, 0.63, 0.97, 0.91, 1.13, 1.26, 1.62, 1.61))
full <- lm(ra ~ feed * coolant, data = d)   # feed + coolant + feed:coolant
reduced <- lm(ra ~ feed, data = d)
coef(full)
anova(reduced, full)   # F 209.29 on 2 and 12 df
```

In a formula (statsmodels' and R's alike), `feed * coolant` means the two parts and their product, and `feed:coolant` the product alone.

The program's own code for the Example, with every result printed:

[[code: st.m15.interactions.eg]]

## Common mistakes

- **Coding a category as 1, 2, 3 in one column.** Use c − 1 indicator columns of 0's and 1's.
- **Dropping a main term because its p is large while its interaction stays.** Keep the parts of every product in the model.
- **Reading b₂ as "the coolant effect"** when an interaction is in the model. It is the difference at Feed = 0; compare the two fitted lines instead.
- **Testing a group of terms one t at a time.** Use the partial F-test for the group.

## What to do next

On the **Exercise** tab, fit a weld-strength model with an electrode indicator and its interaction with current, and test the two electrode terms together.

[[example: Roughness: the interaction and the partial F-test]]

This is the Learn page's Example: sixteen cuts, Roughness = 0.285 + 6.331·Feed − 0.122·Coolant − 3.010·Feed·Coolant, adjusted R² = **0.9839**, the interaction coefficient **−3.010** (p < 0.0001), and the partial F for the two coolant terms **209.29**.

1. **Drop the interaction**: first set Terms to test together to *Coolant* (a term it names must be in the model), then Predictor columns to *Feed, Coolant*. Until both are changed the program says the term is not in the model. The two lines are now parallel, 0.95 µm apart (the Coolant coefficient is −0.950). Adjusted R² falls to **0.9248** and σ̂ rises from 0.099 to **0.214 µm**: forcing one slope on both lines misses the fan-out.
2. **Test the interaction alone**: put the model back (*Feed, Coolant, Feed\*Coolant*) and set Terms to test together to *Feed\*Coolant*. The partial F is **48.72**, the square of the interaction's t (−6.98): with one term the two tests are the same test.
3. **Remove the coolant altogether**: clear Terms to test together, then set Predictor columns to *Feed*. Adjusted R² is only **0.5049**, and the residuals against fitted values split into two bands, the dry cuts above and the flooded ones below.

[[try: st.m15.interactions.try Predictors TermsToTest | Equation AdjustedRSquared ResidualSe PartialF PartialP figure=2]]
