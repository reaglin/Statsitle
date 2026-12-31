"""Draws the pictures of Module 17 from the data of its lessons (the tasks and the programs on the pages).

    python -B -X utf8 tools/drawings/module17.py        writes content/egn3443/images/m17-*.png (needs numpy, scipy, matplotlib)
"""
import json
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt
import numpy as np
from matplotlib.patches import Rectangle
from scipy import stats

BOOK = Path(__file__).resolve().parents[2] / "content/egn3443"
BLUE, RED, GREEN, GRAY, INK = "#2F6690", "#B3261E", "#2E7D4F", "#8A94A0", "#1F2933"
plt.rcParams.update({"font.size": 13, "axes.edgecolor": GRAY, "axes.labelcolor": INK, "text.color": INK, "xtick.color": INK, "ytick.color": INK,
                     "axes.spines.top": False, "axes.spines.right": False, "savefig.facecolor": "white", "font.family": "DejaVu Sans"})


def columns(task):
    data = json.loads((BOOK / "tasks" / task).read_text(encoding="utf-8"))["tables"][0]["columns"]
    return {name: np.array(values, dtype=float) for name, values in data.items()}


def save(fig, name):
    fig.tight_layout()
    fig.savefig(BOOK / "images" / f"{name}.png", dpi=120)
    plt.close(fig)


def covers():
    data = columns("m17-multivariate-eg.json")
    X = np.column_stack([data["Mass (g)"], data["Length (mm)"]])
    mean, S = X.mean(axis=0), np.cov(X.T)
    sd = np.sqrt(np.diag(S))
    n, p = len(X), 2
    limit = p * (n + 1) * (n - 1) / (n * (n - p)) * stats.f.ppf(0.9973, p, n - p)
    angle = np.linspace(0, 2 * np.pi, 400)
    ring = mean[:, None] + np.sqrt(limit) * np.linalg.cholesky(S) @ np.array([np.cos(angle), np.sin(angle)])
    fig, ax = plt.subplots(figsize=(7.4, 5.2))
    ax.add_patch(Rectangle(mean - 3 * sd, *(6 * sd), fill=False, edgecolor=GRAY, lw=1.8, ls="--"))
    ax.plot(*ring, color=BLUE, lw=2.2)
    ax.scatter(*X.T, color=BLUE, s=36, zorder=3)
    ax.scatter(53.1, 119.86, color=RED, marker="D", s=85, zorder=4)
    ax.annotate("new cover\n$D^2$ = 32.2", (53.1, 119.86), (53.95, 119.86), color=RED, va="center", arrowprops={"arrowstyle": "-", "color": RED})
    ax.text(mean[0] - 3 * sd[0], mean[1] + 3 * sd[1] + 0.012, "separate limits, mean ± 3s", color="#5B6672", fontsize=12)
    ax.text(52.35, 119.63, f"together: $D^2$ = {limit:.1f}", color=BLUE, fontsize=12)
    ax.set(xlabel="mass (g)", ylabel="length (mm)", xlim=(49.95, 55.0), ylim=(119.55, 120.45))
    save(fig, "m17-covers-ellipse")


def charts():
    data = columns("m17-bores-eg.json")
    x = np.column_stack([data[f"Hole {i} (µm)"] for i in range(1, 6)])
    means, ranges, k = x.mean(axis=1), np.ptp(x, axis=1), np.arange(1, 29)
    center, r_bar = means[:20].mean(), ranges[:20].mean()
    high, low, top = center + 0.577 * r_bar, center - 0.577 * r_bar, 2.114 * r_bar
    fig, (a, b) = plt.subplots(2, 1, figsize=(7.4, 6.0), sharex=True, height_ratios=[1.4, 1])
    for ax, y, mid, limits in ((a, means, center, (low, high)), (b, ranges, r_bar, (0, top))):
        ax.axhline(mid, color=GREEN, lw=1.5)
        for level in limits:
            ax.axhline(level, color=RED, lw=1.5, ls="--")
        ax.axvline(20.5, color=GRAY, lw=1, ls=":")
        ax.plot(k, y, color=BLUE, marker="o", ms=5, lw=1.4)
        ax.set_xlim(0, 32.5)
    out = means > high
    a.scatter(k[out], means[out], color=RED, s=95, zorder=4, marker="D")
    for ax, level, words, color in ((a, high, f"{high:.1f}", RED), (a, low, f"{low:.1f}".replace("-", "−"), RED), (a, center, "0.0", GREEN),
                                    (b, top, f"{top:.1f}", RED), (b, r_bar, f"{r_bar:.1f}", GREEN), (b, 0, "0", RED)):
        ax.text(29.2, level, words, color=color, va="center", fontsize=12, bbox={"facecolor": "white", "edgecolor": "none", "pad": 1})
    a.text(10.5, 16.0, "stable period: sets the limits", ha="center", fontsize=12)
    a.text(24.6, 16.0, "next shift", ha="center", fontsize=12)
    a.set(ylabel="subgroup mean (µm)", ylim=(-16, 18.5))
    b.set(ylabel="range (µm)", xlabel="subgroup", ylim=(-3, 52), xticks=[1, 5, 10, 15, 20, 25, 28])
    save(fig, "m17-xbar-r-charts")


def blocks():
    fig, ax = plt.subplots(figsize=(7.8, 3.6))
    ax.set(xlim=(0, 10.6), ylim=(-0.55, 4.1))
    ax.axis("off")

    def box(x, y, words, color):
        ax.add_patch(Rectangle((x - 0.95, y - 0.4), 1.9, 0.8, facecolor=color, edgecolor=INK, lw=1.3, zorder=3))
        ax.text(x, y, words, ha="center", va="center", fontsize=12, zorder=4)

    def line(*points):
        ax.plot(*zip(*points), color=INK, lw=1.6, zorder=1)

    line((0.1, 2), (2.9, 2))
    box(1.55, 2, "controller\n0.98", "#F6E3B4")
    for y in (3.1, 2, 0.9):
        line((2.9, 2), (2.9, y), (6.0, y), (6.0, 2))
        box(4.45, y, "pump 0.90", "#CFE2F1")
    line((6.0, 2), (6.7, 2))
    for y in (2.6, 1.4):
        line((6.7, 2), (6.7, y), (9.8, y), (9.8, 2))
        box(8.25, y, "valve 0.95", "#D3EBD9")
    line((9.8, 2), (10.5, 2))
    ax.text(4.45, 0.02, "2 of 3 needed\n0.972", ha="center", va="center", fontsize=12)
    ax.text(8.25, 0.42, "1 of 2 needed\n0.9975", ha="center", va="center", fontsize=12)
    save(fig, "m17-station-blocks")


def curves():
    t = np.linspace(0, 20_000, 500)
    pump, valve = np.exp(-t / 10_000), np.exp(-t / 20_000)
    pumps = 3 * pump**2 * (1 - pump) + pump**3
    station = np.exp(-t / 50_000) * pumps * (1 - (1 - valve)**2)
    fig, ax = plt.subplots(figsize=(7.4, 4.6))
    ax.plot(t, pump, color=GRAY, lw=2.2, ls="--")
    ax.plot(t, pumps, color=BLUE, lw=2.4)
    ax.plot(t, station, color=RED, lw=2.4)
    cross = 10_000 * np.log(2)
    ax.scatter(cross, 0.5, color=INK, s=45, zorder=4)
    ax.annotate("equal at 6931 h, R = 0.5", (cross, 0.5), (8300, 0.66), arrowprops={"arrowstyle": "-", "color": INK}, fontsize=12)
    ax.text(14_600, 0.27, "one pump", color="#5B6672")
    ax.annotate("two of three pumps", (11_600, pumps[290]), (11_900, 0.42), color=BLUE, arrowprops={"arrowstyle": "-", "color": BLUE})
    ax.text(5000, 0.17, "whole station", color=RED)
    ax.set(xlabel="time t (hours)", ylabel="reliability R(t)", xlim=(0, 20_000), ylim=(0, 1.03), xticks=range(0, 20_001, 5000))
    ax.set_xticklabels(["0", "5,000", "10,000", "15,000", "20,000"])
    save(fig, "m17-station-curves")


def heat():
    x, u = np.array([0.250, 4180, 20.0, 28.0]), np.array([0.003, 10, 0.2, 0.2])
    fig, ax = plt.subplots(figsize=(7.4, 4.4))
    bins = np.linspace(7000, 9700, 91)
    for r, color in ((0.0, GRAY), (0.9, BLUE)):
        corr = np.eye(4)
        corr[2, 3] = corr[3, 2] = r
        flow, cp, t_in, t_out = np.random.default_rng(17).multivariate_normal(x, corr * np.outer(u, u), 200_000).T
        ax.hist(flow * cp * (t_out - t_in), bins, density=True, histtype="stepfilled", alpha=0.45, color=color, edgecolor=color, lw=1.8)
    ax.text(8640, 0.00225, "correlation 0.9\nu = 139 W", color=BLUE)
    ax.text(8840, 0.00068, "uncorrelated\nu = 313 W", color="#5B6672")
    ax.set(xlabel="heat P (W)", yticks=[], xlim=(7200, 9700))
    ax.spines["left"].set_visible(False)
    save(fig, "m17-heat-monte-carlo")


for draw in (covers, charts, blocks, curves, heat):
    draw()
