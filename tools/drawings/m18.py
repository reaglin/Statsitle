"""Draws Module 18's pictures (Bayesian and Computational Statistics) from the lessons' own numbers.

    python -B tools/drawings/m18.py      (needs numpy, scipy, matplotlib; writes content/egn3443/images/m18-*.png)
"""
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from scipy import stats
from scipy.optimize import minimize

OUT = Path(__file__).resolve().parents[2] / "content/egn3443/images"
BLUE, RED, GRAY, ORANGE = "#2F6DB5", "#B83227", "#5B6770", "#B8720A"
plt.rcParams.update({"font.size": 25, "font.family": "DejaVu Sans", "axes.spines.top": False, "axes.spines.right": False,
                     "axes.linewidth": 1.6, "lines.linewidth": 4, "axes.titlesize": 26, "figure.facecolor": "white"})


def save(fig, name):
    fig.tight_layout()
    fig.savefig(OUT / f"{name}.png", dpi=100)
    plt.close(fig)


def bayes_update():
    p = np.linspace(0, 0.16, 900)
    prior, post = stats.beta(2, 38), stats.beta(3, 97)
    like = stats.beta(2, 60).pdf(p)             # p(1 - p)^59, scaled to area 1
    fig, ax = plt.subplots(figsize=(12, 8))
    lo, hi = post.ppf([0.025, 0.975])
    inside = (p >= lo) & (p <= hi)
    ax.fill_between(p[inside], post.pdf(p[inside]), color=BLUE, alpha=0.2)
    ax.plot(p, prior.pdf(p), "--", color=GRAY)
    ax.plot(p, like, ":", color=ORANGE)
    ax.plot(p, post.pdf(p), color=BLUE)
    ax.text(0.071, 13.0, "Prior: Beta(2, 38)", color=GRAY)
    ax.text(0.040, 21.5, "Likelihood of 1 in 60\n(scaled to area 1)", color=ORANGE)
    ax.text(0.050, 17.5, "Posterior: Beta(3, 97)", color=BLUE)
    ax.annotate("middle 95 %:\n0.006 to 0.071", (0.045, 3.5), (0.090, 5.5), color=BLUE, arrowprops=dict(arrowstyle="->", color=BLUE, lw=2))
    ax.set(xlabel="defect rate p", ylabel="density", xlim=(0, 0.16), ylim=(0, 30))
    save(fig, "m18-bayes-update")


def pump_trips():
    x = np.linspace(0, 7, 900)
    prior, post = stats.gamma(4, scale=1 / 2), stats.gamma(25, scale=1 / 10)
    lo, hi = post.ppf([0.025, 0.975])
    inside = (x >= lo) & (x <= hi)
    fig, ax = plt.subplots(figsize=(12, 8))
    ax.fill_between(x[inside], post.pdf(x[inside]), color=BLUE, alpha=0.2)
    ax.plot(x, prior.pdf(x), "--", color=GRAY)
    ax.plot(x, post.pdf(x), color=BLUE)
    ax.axvline(3, color=RED, lw=2.5, ls=":")
    ax.text(3.08, 0.86, "redesign above 3", color=RED)
    ax.text(3.3, 0.55, "Posterior: Gamma(25, 10)\nmean 2.5", color=BLUE)
    ax.text(4.3, 0.17, "Prior: Gamma(4, 2)\nmean 2", color=GRAY)
    ax.set(xlabel="trip rate λ (trips a month)", ylabel="density", xlim=(0, 7), ylim=(0, 0.95))
    save(fig, "m18-pump-trips")


def loglikelihood():
    lam = np.linspace(0.0012, 0.0095, 700)
    top = 1 / 240
    fig, ax = plt.subplots(figsize=(12, 8))
    for n, color, style in ((5, ORANGE, "--"), (50, BLUE, "-")):
        ell = n * np.log(lam) - lam * n * 240
        ax.plot(lam * 1000, ell - (n * np.log(top) - n), style, color=color)
    ax.axvline(top * 1000, color=GRAY, lw=2, ls=":")
    ax.text(6.9, -2.75, "5 relays: flat,\nSE 1.9", color=ORANGE)
    ax.text(6.6, -5.0, "50 relays: sharp,\nSE 0.6", color=BLUE)
    ax.text(4.3, -5.6, "peak at 4.17", color=GRAY)
    ax.set(xlabel="failure rate λ (per 1000 hours)", ylabel="log-likelihood below its peak", xlim=(1.2, 9.5), ylim=(-6, 0.3))
    save(fig, "m18-loglikelihood")


def censored():
    failed = np.array([310, 540, 720, 890, 1050, 1230, 1480, 1790])
    running = np.full(4, 2000)

    def nll(q):
        X = stats.weibull_min(np.exp(q[0]), scale=np.exp(q[1]))
        return -(X.logpdf(failed).sum() + X.logsf(running).sum())
    b, e = np.exp(minimize(nll, np.log([1, 1500]), method="Nelder-Mead", options=dict(xatol=1e-9, fatol=1e-9, maxiter=1000)).x)
    wb, _, we = stats.weibull_min.fit(failed, floc=0)
    fig, (left, right) = plt.subplots(1, 2, figsize=(14, 8), gridspec_kw={"width_ratios": [1, 1.15]})
    for i, t in enumerate([*failed, *running]):
        done = i < 8
        left.plot([0, t], [i + 1, i + 1], color=RED if done else BLUE, lw=5)
        left.plot(t, i + 1, "X" if done else ">", color=RED if done else BLUE, ms=15)
    left.set(xlabel="hours on test", ylabel="pump", xlim=(0, 2250), yticks=[1, 4, 8, 12], xticks=[0, 1000, 2000], title="8 failed, 4 still running")
    x = np.linspace(0, 2600, 500)
    right.plot(x, stats.weibull_min(b, scale=e).sf(x), color=BLUE)
    right.plot(x, stats.weibull_min(wb, scale=we).sf(x), "--", color=RED)
    right.plot([2000, 2000], [stats.weibull_min(b, scale=e).sf(2000), stats.weibull_min(wb, scale=we).sf(2000)], "o", color=GRAY, ms=12)
    right.text(1560, 0.56, "all 12 pumps:\n0.31 at 2000 h", color=BLUE)
    right.text(60, 0.03, "4 pumps left out:\n0.02 at 2000 h", color=RED)
    right.set(xlabel="hours", ylabel="reliability R(t)", xlim=(0, 2600), ylim=(0, 1.02), xticks=[0, 1000, 2000], title="Fitted reliability")
    save(fig, "m18-censored")


def monte_carlo_error():
    rng = np.random.default_rng(18)
    N = 1_000_000
    slot = rng.normal(30.15, 0.04, N)
    stack = rng.normal(10, 0.03, (N, 3)).sum(axis=1)
    k = np.unique(np.logspace(2, 6, 1500).astype(int))
    running = np.cumsum(slot < stack)[k - 1] / k
    p = stats.norm.cdf(-0.15 / 0.0043**0.5)
    se = np.sqrt(p * (1 - p) / k)
    fig, ax = plt.subplots(figsize=(12, 8))
    ax.fill_between(k, np.maximum(p - 2 * se, 0), p + 2 * se, color=GRAY, alpha=0.2)
    ax.axhline(p, color=RED, lw=3, ls="--")
    ax.plot(k, running, color=BLUE, lw=3)
    ax.text(1.2e4, 0.0205, "shaded: 2 standard errors\nabove and below 0.0111", color=GRAY)
    ax.set(xscale="log", xlabel="number of draws N", ylabel="share that fail so far", xlim=(100, 1e6), ylim=(0, 0.034))
    save(fig, "m18-monte-carlo-error")


def load_strength():
    rng = np.random.default_rng(18)
    N = 1_000_000
    strength, load = rng.normal(400, 25, N), rng.lognormal(np.log(280), 0.12, N)
    fig, ax = plt.subplots(figsize=(12, 8))
    bins = np.arange(180, 520, 5)
    ax.hist(load, bins, density=True, color=ORANGE, alpha=0.6)
    ax.hist(strength, bins, density=True, color=BLUE, alpha=0.6)
    ax.text(190, 0.0128, "Load", color="#8A5200")
    ax.text(428, 0.0128, "Strength", color=BLUE)
    ax.annotate("overlap:\nsome loads exceed\nsome strengths", (358, 0.0015), (455, 0.0045), color=RED, arrowprops=dict(arrowstyle="->", color=RED, lw=2.5))
    ax.set(xlabel="stress (MPa)", ylabel="density", xlim=(180, 580))
    save(fig, "m18-load-strength")


TIMES = np.array([1.2, 1.5, 1.8, 2.1, 2.2, 2.6, 2.9, 3.1, 3.4, 3.8, 4.1, 4.4, 5.0, 5.6, 6.3, 7.2, 8.5, 10.4, 13.9, 19.6])


def bootstrap():
    x = np.random.default_rng(18).choice(TIMES, size=(10_000, 20), replace=True)
    means, medians, largest = x.mean(axis=1), np.median(x, axis=1), x.max(axis=1)
    fig, ax = plt.subplots(figsize=(12, 8))
    ax.hist(means, 45, color=BLUE, alpha=0.75)
    for v in np.percentile(means, [2.5, 97.5]):
        ax.axvline(v, color=RED, ls="--", lw=3)
        ax.text(v + 0.06, ax.get_ylim()[1] * 0.93, f"{v:.1f} h", color=RED)
    ax.set(xlabel="mean repair time in a resample (h)", ylabel="number of resamples")
    save(fig, "m18-bootstrap-means")

    fig, (left, right) = plt.subplots(1, 2, figsize=(14, 8))
    left.hist(medians, np.arange(1.95, 8.6, 0.1), color=BLUE)
    left.set(xlabel="median (h)", ylabel="number of resamples", title="Medians", xlim=(1.5, 8.5))
    values, counts = np.unique(largest, return_counts=True)
    right.bar(values, counts, width=0.5, color=ORANGE)
    right.text(18.9, 5000, "64 % are\n19.6 h", ha="right", color="#8A5200")
    right.set(xlabel="maximum (h)", title="Maxima", xlim=(5, 21), ylim=(0, 7000))
    save(fig, "m18-bootstrap-medians")


for draw in (bayes_update, pump_trips, loglikelihood, censored, monte_carlo_error, load_strength, bootstrap):
    draw()
