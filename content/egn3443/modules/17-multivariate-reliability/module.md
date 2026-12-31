---
id: st.m17
number: 17
part: Part II · Advanced Statistics
title: "Multivariate and Reliability Analysis"
status: ready
minutes: 270
prerequisites: [st.m5, st.m6, st.m11]
outcomes:
  - st.m17.o1: Summarize several correlated measurements by their mean vector, covariance matrix and correlation matrix, and use the Mahalanobis distance to find an unusual combination
  - st.m17.o2: Calculate the limits of a control chart, read its signals, and compare a stable process with its specification by Cp and Cpk
  - st.m17.o3: Calculate the reliability of series, parallel, k-out-of-n and mixed systems, over time for exponential parts, and judge when independence fails
  - st.m17.o4: Propagate the uncertainty of measured inputs to a calculated result, with correlation where it exists, and check the result by simulation
topics:
  - "Several measurements together"
  - "Control charts and capability"
  - "System reliability"
  - "Uncertainty propagation"
---

Most of this book has looked at one measurement at a time. Engineering work rarely stops there. A part has many dimensions that vary together. A process runs for months and must be watched. A system has many components, and each can fail. A result is calculated from several measurements, and each is uncertain. This module is about **combining**: several variables, many samples, many parts, many uncertainties. One idea returns in all four topics: what changes when the pieces are **not independent**.

- **Several measurements together**: the covariance matrix, the variance of a sum, and a distance that finds a part whose measurements do not go together.
- **Control charts and capability**: is the process steady, and is it good enough?
- **System reliability**: from the reliability of the parts to the reliability of the whole.
- **Uncertainty propagation**: from the uncertainty of the inputs to the uncertainty of the result.

This module has four topics and a module check. Each topic has these lesson tabs (and My notes, for your own notes):

- **Learn** explains the idea, works a small case by hand, and shows the Python and R.
- **Example** has a larger case worked in Python, with its printed output, a picture and the reading, and an example to try in which you change a setting. The last example uses the Workbench.
- **Exercise** has questions about new data. Work them out in Python or R, or by hand, and type the answers. The item is complete when you pass.
- **Reference** has the formulas, the functions and where to read more.

**Much of this module is done in Python or R, not in the Workbench.** Item 0.2 shows where to run a program. The Workbench helps where one of its analyses fits, and each lesson says which.

**The data in this module are illustrative**: made up for this book, with realistic sizes and patterns. The reliability numbers are for teaching and are not design guidance.

You need the distributions of Module 5, the standard error of Module 6 and the correlation of Module 11. The module check, the last item, asks ten questions over all four outcomes. You need 80 % to pass, and you can try again.
