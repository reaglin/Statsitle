---
title: Response surfaces
---

# Response surfaces

**Second-order model (two coded factors):** ŷ = b₀ + b₁x₁ + b₂x₂ + b₁₁x₁² + b₂₂x₂² + b₁₂x₁x₂. Coded x = (setting − center)/half-range.

**In matrix form:** ŷ = b₀ + xᵀb + xᵀBx, with b = (b₁, b₂) and B = [ b₁₁  b₁₂/2 ; b₁₂/2  b₂₂ ].

| Quantity | Formula |
|---|---|
| Stationary point | x_s = −½B⁻¹b, when B has an inverse (no eigenvalue is 0) |
| Response there | ŷ_s = b₀ + ½x_sᵀb |
| Nature | eigenvalues of B: all < 0 maximum; all > 0 minimum; mixed saddle; one ≈ 0 ridge |
| One variable | x_s = −b₁/(2b₁₁) |

**Central composite design (k factors):** 2^k factorial runs at ±1, 2k axial runs at ±α (α = (2^k)^(1/4), 1.414 for k = 2, for a rotatable design), and n_c center runs (3 to 6). For k = 2: 13 runs with 5 center runs.

**Path of steepest ascent:** from a first-order fit ŷ = b₀ + b₁x₁ + b₂x₂, move in steps proportional to (b₁, b₂) until the response stops improving; then fit the second-order model there.

**Checks:** the partial F-test of the second-order terms (is the surface curved?); the stationary point inside the design region (otherwise run a new design near it); a confirmation run at the predicted optimum.

## In the Workbench

**Multiple regression** with Predictor columns *x1, x2, x1^2, x2^2, x1\*x2*: the Stationary point, its two coordinates, the predicted response there and its nature (with B's eigenvalues).

## Python and R

| | Python | R |
|---|---|---|
| Fit | `smf.ols('y ~ x1 + x2 + I(x1**2) + I(x2**2) + x1:x2', d)` | `lm(y ~ x1 + x2 + I(x1^2) + I(x2^2) + x1:x2)` |
| Stationary point | `-0.5 * np.linalg.solve(B, b)` | `-0.5 * solve(B, b)` |
| Eigenvalues | `np.linalg.eigvalsh(B)` | `eigen(B)$values` |

## Read more

- Montgomery, D. C. and Runger, G. C., *Applied Statistics and Probability for Engineers*, 7th ed., Wiley, 2018, Chapter 14 (response surface methods and designs).
- Montgomery, D. C., *Design and Analysis of Experiments*, 9th ed., Wiley, 2017, Chapter 11.
- NIST/SEMATECH *e-Handbook of Statistical Methods*, §5.3.3.6 (response surface designs): https://www.itl.nist.gov/div898/handbook/pri/section3/pri336.htm
