"""Module 16's pictures, drawn from the lessons' own numbers (seed 16 wherever chance is used).

    python -B tools/drawings/m16_stochastic.py content/egn3443/images      (numpy and matplotlib)
"""
import sys
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from matplotlib.patches import Circle, FancyArrowPatch

OUT = Path(sys.argv[1])
BLUE, RED, GREEN, GOLD, INK = "#3B6EA5", "#C0392B", "#2E8B57", "#B9770E", "#1F2933"
plt.rcParams.update({"font.size": 20, "axes.spines.top": False, "axes.spines.right": False, "axes.edgecolor": INK, "figure.facecolor": "white",
                     "axes.titlesize": 20, "legend.fontsize": 18, "legend.frameon": False})


def save(fig, name):
    fig.savefig(OUT / f"m16-{name}.png", dpi=100)
    plt.close(fig)


def diagram():
    fig, ax = plt.subplots(figsize=(12, 6.2), layout="constrained")
    at = {"Working": (0, 0, GREEN), "Worn": (6, 0, GOLD), "Failed": (3, -3.4, RED)}
    for name, (x, y, color) in at.items():
        ax.add_patch(Circle((x, y), 0.85, fc="white", ec=color, lw=4))
        ax.text(x, y, name, ha="center", va="center", fontsize=20, color=INK)

    def arrow(a, b, words, where, bend=0.0):
        ax.add_patch(FancyArrowPatch(at[a][:2], at[b][:2], connectionstyle=f"arc3,rad={bend}", arrowstyle="-|>", mutation_scale=28, lw=2.5, color=BLUE,
                                     shrinkA=66, shrinkB=66))
        ax.text(*where, words, fontsize=21, color=INK, ha="center", va="center")

    def loop(name, dx, dy, words):
        x, y, _ = at[name]
        ax.add_patch(FancyArrowPatch((x + dx * 0.55 - dy * 0.62, y + dy * 0.55 + dx * 0.62), (x + dx * 0.55 + dy * 0.62, y + dy * 0.55 - dx * 0.62),
                                     connectionstyle="arc3,rad=-1.7", arrowstyle="-|>", mutation_scale=28, lw=2.5, color=BLUE, shrinkA=8, shrinkB=8))
        ax.text(x + dx * 2.35, y + dy * 2.35, words, fontsize=21, color=INK, ha="center", va="center")

    arrow("Working", "Worn", "0.08", (3, 0.35))
    arrow("Worn", "Failed", "0.20", (5.1, -2.0))
    arrow("Working", "Failed", "0.02", (2.35, -1.45), -0.13)
    arrow("Failed", "Working", "0.70", (0.75, -2.25), -0.13)
    loop("Working", -1, 0, "0.90")
    loop("Worn", 1, 0, "0.80")
    loop("Failed", 0, -1, "0.30")
    ax.set(xlim=(-3, 9), ylim=(-6.1, 1.3))
    ax.set_aspect("equal")
    ax.axis("off")
    save(fig, "pump-diagram")


def pump():
    P = np.array([[0.90, 0.08, 0.02], [0, 0.80, 0.20], [0.70, 0, 0.30]])
    pi = np.array([35, 14, 5]) / 54
    fig, axes = plt.subplots(1, 2, figsize=(12, 5.8), sharey=True, layout="constrained")
    for ax, start, words in zip(axes, [0, 2], ["Starts working", "Starts failed"]):
        rows = np.array([np.linalg.matrix_power(P, n)[start] for n in range(31)])
        for j, (name, color, mark) in enumerate([("Working", GREEN, "o"), ("Worn", GOLD, "s"), ("Failed", RED, "^")]):
            ax.axhline(pi[j], color=color, lw=1.5, ls="--")
            ax.plot(rows[:, j], color=color, marker=mark, ms=6, lw=2, label=name)
        ax.set(title=words, xlabel="days from now", ylim=(0, 1.02))
    axes[0].set_ylabel("probability of the state")
    axes[1].legend(loc="upper right")
    save(fig, "pump-probabilities")


def filter_press():
    C = np.array([[204, 34, 3], [12, 85, 24], [25, 2, 11]])
    P = C / C.sum(axis=1, keepdims=True)
    fig, ax = plt.subplots(figsize=(12, 5.6), layout="constrained")
    for start, name, color, mark in [(0, "clean today", GREEN, "o"), (1, "fouled today", GOLD, "s"), (2, "blocked today", RED, "^")]:
        ax.plot([np.linalg.matrix_power(P, n)[start, 2] for n in range(15)], color=color, marker=mark, ms=8, lw=2.5, label=name)
    ax.axhline(0.0951, color=INK, lw=1.5, ls="--", label="long-run share, 0.095")
    ax.set(xlabel="days from today", ylabel="probability that it is blocked", ylim=(0, 1.02))
    ax.legend(loc="upper right")
    save(fig, "filter-blocked")


def staircase():
    rng = np.random.default_rng(16)
    fig, ax = plt.subplots(figsize=(12, 5.8), layout="constrained")
    for i in range(6):
        t = rng.exponential(2, 40).cumsum()
        t = t[t <= 8]
        ax.step(np.r_[0, t, 8], np.r_[0, np.arange(1, len(t) + 1), len(t)], where="post", color=[BLUE, "#6E97C4", "#8FAFD2", "#5B7F9F", "#A9BFD9", "#2F5680"][i], lw=2.5,
                label="six simulated shifts" if i == 0 else None)
    ax.plot([0, 8], [0, 4], color=RED, lw=3, ls="--", label="mean count, 0.5t")
    ax.set(xlabel="hours into the shift, t", ylabel="alarms so far, N(t)", xlim=(0, 8.1), ylim=(0, None))
    ax.legend(loc="upper left")
    save(fig, "poisson-paths")


def merged():
    rng = np.random.default_rng(16)
    hours = 24
    a, b = (np.sort(rng.uniform(0, hours, rng.poisson(r * hours))) for r in (0.5, 0.3))
    both = np.sort(np.r_[a, b])
    serious = both[rng.random(len(both)) < 0.2]
    fig, ax = plt.subplots(figsize=(12, 5), layout="constrained")
    rows = [("Station A, 0.5 per hour", a, BLUE), ("Station B, 0.3 per hour", b, GOLD), ("Merged, 0.8 per hour", None, None), ("Serious, 0.16 per hour", serious, RED)]
    for i, (_, t, color) in enumerate(rows):
        y = 3 - i
        ax.axhline(y, color="#C5CED6", lw=1, zorder=0)
        if t is None:
            ax.vlines(a, y - 0.3, y + 0.3, color=BLUE, lw=3.5)
            ax.vlines(b, y - 0.3, y + 0.3, color=GOLD, lw=3.5)
        else:
            ax.vlines(t, y - 0.3, y + 0.3, color=color, lw=3.5)
    ax.set(xlabel="hours", xlim=(0, hours), ylim=(-0.5, 3.5), yticks=[3, 2, 1, 0], yticklabels=[r[0] for r in rows], xticks=range(0, 25, 4))
    ax.spines["left"].set_visible(False)
    ax.tick_params(axis="y", length=0)
    save(fig, "merge-and-thin")


def scaling():
    rng = np.random.default_rng(16)
    fig, axes = plt.subplots(1, 3, figsize=(12, 5), sharey=True, layout="constrained")
    for ax, n in zip(axes, [10, 100, 2000]):
        w = np.r_[0, rng.choice([-1, 1], n).cumsum()] / np.sqrt(n)
        t = np.linspace(0, 1, n + 1)
        ax.axhline(0, color="#C5CED6", lw=1)
        ax.plot(t, w, color=BLUE, lw=2.5 if n < 1000 else 1.3, marker="o" if n == 10 else None, ms=7)
        ax.set(title=f"{n} steps of ±{1 / np.sqrt(n):.3g}", xlabel="time t", xlim=(0, 1), xticks=[0, 0.5, 1])
    axes[0].set_ylabel("position")
    save(fig, "walk-to-wiener")


def fan(x, paths, mean, low, high, name, ylabel, xlabel, note=None, extra=None, ylim=None):
    fig, ax = plt.subplots(figsize=(12, 5.8), layout="constrained")
    ax.fill_between(x, low, high, color="#D6E4F0", label="95 % of the readings at each time")
    for i, p in enumerate(paths):
        ax.plot(x, p, color=BLUE, lw=1, alpha=0.65, label="simulated paths" if i == 0 else None)
    ax.plot(x, mean, color=RED, lw=3.5, label="mean")
    if extra is not None:
        ax.plot(x, extra, color=INK, lw=3.5, ls="--", label="median (the typical path)")
    ax.set(xlabel=xlabel, ylabel=ylabel, xlim=(x[0], x[-1]), ylim=ylim)
    ax.legend(loc="upper left")
    save(fig, name)


def drift():
    rng = np.random.default_rng(16)
    t = np.linspace(0, 16, 161)
    paths = np.c_[np.zeros(15), (0.02 * 0.1 + 0.05 * np.sqrt(0.1) * rng.normal(size=(15, 160))).cumsum(axis=1)]
    fan(t, paths, 0.02 * t, 0.02 * t - 1.96 * 0.05 * np.sqrt(t), 0.02 * t + 1.96 * 0.05 * np.sqrt(t), "transmitter-drift", "reading error (kPa)", "months since calibration",
        ylim=(-0.5, 1.25))


def oven():
    rng = np.random.default_rng(16)
    t = np.linspace(0, 12, 601)
    dt = t[1]
    x = np.full((12, 601), 170.0)
    for k in range(600):
        x[:, k + 1] = x[:, k] + 0.5 * (180 - x[:, k]) * dt + 2 * np.sqrt(dt) * rng.normal(size=12)
    mean, sd = 180 - 10 * np.exp(-0.5 * t), 2 * np.sqrt(1 - np.exp(-t))
    fan(t, x, mean, mean - 1.96 * sd, mean + 1.96 * sd, "oven-paths", "temperature (°C)", "minutes", ylim=(167, 191))


def growth():
    rng = np.random.default_rng(16)
    t = np.linspace(0, 10, 1001)
    dt = t[1]
    x = np.ones((15, 1001))
    for k in range(1000):
        x[:, k + 1] = x[:, k] * (1 + 0.1 * dt + 0.3 * np.sqrt(dt) * rng.normal(size=15))
    m, s = 0.055 * t, 0.3 * np.sqrt(t)
    fan(t, x, np.exp(0.1 * t), np.exp(m - 1.96 * s), np.exp(m + 1.96 * s), "growth-paths", "concentration (g/L)", "hours", extra=np.exp(m), ylim=(0, 12))


for draw in (diagram, pump, filter_press, staircase, merged, scaling, drift, oven, growth):
    draw()
