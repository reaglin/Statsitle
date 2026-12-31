---
title: Two-level factorial and fractional factorial designs
---

# Two-level factorial and fractional factorial designs

**2^k factorial:** k factors at two levels, every combination; coded −1 (low) and +1 (high); listed in standard order (A fastest); run in random order. n replicates: N = n·2^k runs.

**Contrast of an effect:** Σcᵢyᵢ over the runs, cᵢ the effect's column (a product of factor columns for an interaction).

| Quantity | Formula |
|---|---|
| Effect | Σcᵢyᵢ / (N/2): mean at + minus mean at − |
| Coefficient (coded regression) | effect / 2 |
| Sum of squares | (Σcᵢyᵢ)² / N, 1 degree of freedom |
| Error (replicated, full model) | SS_E = SS_T − Σ SS(effects), on 2^k(n − 1) df |
| F test of an effect | SS / MS_E on 1 and the error df |
| Standard error of an effect | 2√(MS_E/N) |

**Interaction AB:** half the difference between A's effect at high B and at low B. Read interactions before the main effects they involve.

**Lenth's method** (one replicate, no error df): s₀ = 1.5·median|cⱼ|; PSE = 1.5·median{|cⱼ| : |cⱼ| < 2.5s₀}; ME = t(0.975, m/3)·PSE; SME = t(γ, m/3)·PSE, γ = (1 + 0.95^(1/m))/2; m = number of effects. An effect is judged active when |cⱼ| > ME (or |cⱼ| > SME, judging all at once).

**Fractional factorial 2^(k−p):** a 1/2^p fraction, 2^(k−p) runs; p generators (D = ABC); defining relation (I = ABCD) = the generators and all their products; the alias of an effect = the effect times each word (A × ABCD = BCD). **Resolution** = length of the shortest word: III (main effects aliased with two-factor interactions), IV (main effects clear of two-factor interactions; two-factor interactions aliased with each other), V (main effects and two-factor interactions clear of each other).

## In the Workbench

**Two-level factorial design**: a table of runs; Factor columns in letter order; Terms in the model; Effect to read (letters or Name*Name).

## Python and R

| | Python | R |
|---|---|---|
| Full model on coded columns | `smf.ols('y ~ A * B * C', d).fit()`, `anova_lm(fit, typ=2)` | `anova(lm(y ~ A * B * C))` |
| Effects | `2 * fit.params` | `2 * coef(fit)` |
| A half fraction | `D = A * B * C` | `d$D <- d$A * d$B * d$C` |

## Read more

- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapter 14.
- Montgomery, D. C., *Design and Analysis of Experiments*, 9th ed., Wiley, 2017, Chapters 6–8.
- Lenth, R. V., "Quick and easy analysis of unreplicated factorials", *Technometrics* 31(4), 1989, 469–473.
- NIST/SEMATECH *e-Handbook of Statistical Methods*, §5.3.3 (choosing an experimental design: full and fractional factorials): https://www.itl.nist.gov/div898/handbook/pri/section3/pri33.htm
