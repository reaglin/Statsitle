"""Item 18.4's coverage of the 95 % percentile interval for the mean of an exponential population (true mean 1).

    python -B tools/drawings/m18_coverage.py      prints n and the share of 4000 samples whose interval holds the mean
"""
import numpy as np

rng = np.random.default_rng(18)
for n in (5, 10, 20, 50):
    hits = 0
    for _ in range(4000):
        x = rng.exponential(1, n)
        low, high = np.percentile(rng.choice(x, (1000, n)).mean(axis=1), [2.5, 97.5])
        hits += low <= 1 <= high
    print(n, hits / 4000)
