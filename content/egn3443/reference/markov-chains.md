---
title: Markov chains
---

# Markov chains

**Markov property:** the probability of the next state depends only on the present state.

| Quantity | Formula |
|---|---|
| Transition matrix P | p_ij = P(next state j, given present state i); rows are *from*, columns are *to*; each row adds to 1 |
| After n steps | pₙ = p₀Pⁿ (p₀ and pₙ are row vectors); the entries of Pⁿ are the n-step probabilities |
| Steady state π | πP = π and Σπ_j = 1 |
| Two states, a = P(1 to 2), b = P(2 to 1) | π₁ = b/(a + b), π₂ = a/(a + b) |
| Mean return time to state j, when every state can be reached from every other | 1/π_j steps |
| Steps until the chain leaves state j | geometric with probability 1 − p_jj; mean 1/(1 − p_jj) |
| P estimated from counts of moves | p̂_ij = (moves from i to j)/(all moves from i) |

**Conditions (a finite number of states).** If every state can be reached from every other (*irreducible*), there is exactly one steady state, and π_j is the long-run share of steps in state j. If the chain is also not tied to a cycle (*aperiodic*), pₙ goes to π from any start. An irreducible chain with at least one p_jj > 0 is aperiodic. An **absorbing state** has p_jj = 1.

## In the Workbench

There is no analysis for Markov chains: use Python or R. **Discrete distribution** (geometric) gives the time in one state. **Chi-square tests** (independence) checks from a table of moves whether tomorrow's state depends on today's.

## Python and R

| | Python | R |
|---|---|---|
| Pⁿ | `np.linalg.matrix_power(P, n)` | `p <- p %*% P`, n times |
| Steady state | `np.linalg.lstsq(A, b, rcond=None)[0]` | `qr.solve(A, b)` |

A is Pᵀ − I with a row of ones under it, and b is zeros with a 1 at the end.

## Read more

- Ross, S. M., *Introduction to Probability Models*, Academic Press, Chapter 4 (Markov chains).
- Hillier, F. S. and Lieberman, G. J., *Introduction to Operations Research*, McGraw-Hill, the chapter on Markov chains.
