"""W.13 (Ron, 2026-11-30; Learning Core docs/OUTCOME-MAP.md): the course guides Statistics+ follows, and what each of the book's
outcomes meets in them. Written by hand once; tools/make-outcomes.py checks every id against the content, writes the mapping into
docs/OUTCOMES.md and writes content/egn3443/outcome-map.json, which each module page reads (package.OutcomeMarkdown).

The guides, read 2026-12-01 (docs/sources/guides/):
- EGN3443 Statistical Topics in Engineering: the statewide guide for Ron's own course (about 4 schools).
- STA2023 Elementary Statistics: 40 schools, the most offered statistics course in Florida.
STA3032 Probability and Statistics for Engineers (5 schools, the engineering equivalent of EGN3443) has no guide yet: requested
2026-12-01 (docs/sources/guides/sta3032-requested.txt); add it here when it is published.
"""

E, S = "EGN3443", "STA2023"

COURSES = [
    {"code": E, "title": "Statistical Topics in Engineering", "guide": "https://floridacourserepo.com/courses/egn3443/guide"},
    {"code": S, "title": "Elementary Statistics", "guide": "https://floridacourserepo.com/courses/sta2023/guide"},
]

# Both guides for Part I and Part III; Part II (in development) is not mapped until it is written.
PARTS = {"Part I": [E, S], "Part III": [E, S]}

# Each guide's outcomes as the guide numbers them ("optional n" for its optional outcomes, "topic n" for a topic the guide lists
# that no outcome names on its own), with a few words a learner can read in a table cell.
GUIDES = {
    E: {
        "1": "Probability theory", "2": "Discrete probability distributions", "3": "Continuous probability distributions",
        "4": "Joint and marginal distributions", "5": "Sampling distributions and the CLT", "6": "Point estimation",
        "7": "Confidence intervals", "8": "Hypothesis testing", "9": "Simple and multiple linear regression",
        "10": "Correlation analysis", "11": "Analysis of variance", "12": "Design of experiments",
        "13": "Statistical process control", "14": "Reliability engineering", "15": "Statistical software",
        "16": "Communicating statistical results",
        "optional 1": "Advanced regression", "optional 2": "Advanced ANOVA and DOE", "optional 3": "Advanced reliability",
        "optional 4": "Monte Carlo simulation", "optional 5": "Bayesian statistics", "optional 6": "Nonparametric statistics",
        "topic 1": "Introduction: descriptive statistics, population and sample",
    },
    S: {
        "1": "Visualise and summarise data", "2": "Basic probability", "3": "Random variables, sampling distributions, the CLT",
        "4": "Confidence intervals and hypothesis tests", "5": "Correlation and linear regression",
        "optional 1": "A statistical package", "optional 2": "A small project on real data",
        "optional 3": "Chi-square tests or one-way ANOVA",
        "topic 1": "Sampling and study design",
        "optional topic 3": "Non-parametric alternatives",
    },
}

# The book's outcome -> (what it meets in EGN3443, in STA2023). Both empty: the book's own.
MAP = {
    "st.m0.o1": ([], []),
    "st.m0.o2": (["15"], ["optional 1"]),
    "st.m0.o3": (["16"], ["optional 2"]),
    "st.m1.o1": (["topic 1"], ["1"]),
    "st.m1.o2": (["2", "3"], ["3"]),
    "st.m1.o3": (["7", "8"], ["4"]),
    "st.m1.o4": (["topic 1"], ["1"]),
    "st.m1.o5": (["topic 1", "13"], []),
    "st.m2.o1": (["topic 1"], ["1"]),
    "st.m2.o2": (["topic 1"], ["1"]),
    "st.m2.o3": (["topic 1"], ["1"]),
    "st.m2.o4": (["topic 1"], ["1"]),
    "st.m2.o5": (["topic 1", "16"], ["1"]),
    "st.m3.o1": (["1"], ["2"]),
    "st.m3.o2": (["1"], ["2"]),
    "st.m3.o3": (["1", "optional 4"], ["2"]),
    "st.m3.o4": (["1"], ["2"]),
    "st.m3.o5": (["1"], ["2"]),
    "st.m4.o1": (["2"], ["3"]),
    "st.m4.o2": (["2"], ["3"]),
    "st.m4.o3": (["2"], ["3"]),
    "st.m4.o4": (["2"], ["3"]),
    "st.m4.o5": (["2"], ["3"]),
    "st.m5.o1": (["3"], ["3"]),
    "st.m5.o2": (["3"], ["3"]),
    "st.m5.o3": (["3"], ["3"]),
    "st.m5.o4": (["3"], ["3"]),
    "st.m6.o1": (["topic 1"], ["3", "topic 1"]),
    "st.m6.o2": (["5"], ["3"]),
    "st.m6.o3": (["5"], ["3"]),
    "st.m6.o4": (["5"], ["3"]),
    "st.m6.o5": (["5"], ["3"]),
    "st.m7.o1": (["6"], []),
    "st.m7.o2": (["5"], ["3"]),
    "st.m7.o3": (["7"], ["4"]),
    "st.m7.o4": (["7"], ["4"]),
    "st.m7.o5": (["7", "16"], ["4"]),
    "st.m8.o1": (["8"], ["4"]),
    "st.m8.o2": (["8"], ["4", "optional 3"]),
    "st.m8.o3": (["8"], ["4"]),
    "st.m8.o4": (["8"], ["4"]),
    "st.m8.o5": (["8"], ["4"]),
    "st.m9.o1": (["8"], ["4"]),
    "st.m9.o2": (["8"], ["4"]),
    "st.m9.o3": (["8"], ["4"]),
    "st.m9.o4": (["7", "8"], ["4"]),
    "st.m9.o5": (["optional 6"], ["optional topic 3"]),
    "st.m10.o1": (["8"], ["4"]),
    "st.m10.o2": (["8"], ["4"]),
    "st.m10.o3": (["8"], ["4"]),
    "st.m10.o4": (["8"], ["4"]),
    "st.m10.o5": (["7", "8"], ["4"]),
    "st.m11.o1": (["9"], ["5"]),
    "st.m11.o2": (["9"], ["5"]),
    "st.m11.o3": (["9"], ["5"]),
    "st.m11.o4": (["9"], ["5"]),
    "st.m11.o5": (["9", "16"], ["5"]),
    "st.m12.o1": (["9"], []),
    "st.m12.o2": (["9"], []),
    "st.m12.o3": (["9"], []),
    "st.m12.o4": (["9"], []),
    "st.m12.o5": (["9", "optional 1"], []),
    "st.m13.o1": (["9", "optional 1"], []),
    "st.m13.o2": (["9"], ["5"]),
    "st.m13.o3": ([], []),
    "st.m13.o4": (["optional 1"], []),
    "st.m13.o5": (["optional 1"], []),
    "st.m14.o1": (["11"], ["optional 3"]),
    "st.m14.o2": (["11"], ["optional 3"]),
    "st.m14.o3": (["11"], ["optional 3"]),
    "st.m14.o4": (["optional 2"], []),
    "st.m14.o5": (["11"], ["optional 3"]),
    "st.m19.o1": (["12"], ["topic 1"]),
    "st.m19.o2": (["1"], ["2"]),
    "st.m19.o3": (["1"], ["2"]),
    "st.m19.o4": (["14"], []),
    "st.m19.o5": (["8"], ["optional 3"]),
    "st.m19.o6": (["optional 1"], []),
    "st.m20.o1": (["9"], ["5"]),
    "st.m20.o2": (["9"], []),
    "st.m20.o3": (["9"], ["5"]),
    "st.m20.o4": (["2"], ["3"]),
    "st.m20.o5": (["4", "9"], ["5"]),
    "st.m20.o6": (["7", "8"], ["4"]),
    "st.m21.o1": (["3"], []),
    "st.m21.o2": (["9", "optional 6"], ["5"]),
    "st.m21.o3": (["3"], []),
    "st.m21.o4": ([], []),
    "st.m21.o5": (["2"], ["3"]),
    "st.m21.o6": ([], []),
    "st.m22.o1": (["7"], ["4", "topic 1"]),
    "st.m22.o2": (["10"], []),
    "st.m22.o3": (["8"], ["4"]),
    "st.m22.o4": (["10"], ["5", "topic 1"]),
    "st.m22.o5": (["3"], ["3"]),
    "st.m22.o6": (["8"], ["4"]),
    "st.m23.o1": ([], []),
    "st.m23.o2": (["optional 1"], []),
    "st.m23.o3": (["8"], ["4"]),
    "st.m23.o4": (["1"], ["2"]),
    "st.m23.o5": (["13"], ["1"]),
    "st.m23.o6": (["2", "7", "14"], ["4"]),
    "st.m24.o1": (["10"], ["5"]),
    "st.m24.o2": (["9"], ["5"]),
    "st.m24.o3": (["1", "2"], ["2"]),
    "st.m24.o4": (["8", "optional 6"], ["optional 3"]),
    "st.m24.o5": (["2"], ["2"]),
    "st.m24.o6": (["10"], ["5"]),
}

# Said under the gaps: what Part II (in development) will bring.
PART_TWO_NOTE = ("Thin in the guides' terms today and taught in Part II when it is written (in development): design of experiments "
                 "(EGN3443 12; Module 15, the pilot), statistical process control and reliability (13, 14; Module 17), joint "
                 "distributions (4; Module 17), Monte Carlo simulation and Bayesian statistics (optional 4, 5; Module 18).")
