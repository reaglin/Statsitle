---
id: st.m15
number: 15
part: Part II · Advanced Statistics
title: "Advanced Regression and Experimental Design"
status: ready
minutes: 385
prerequisites: [st.m12, st.m14]
outcomes:
  - st.m15.o1: Extend a multiple regression with indicator variables and interaction terms, interpret their coefficients, and test a group of terms together with the partial F-test
  - st.m15.o2: Fit polynomial and nonlinear regression models by least squares and interpret their parameters in engineering terms
  - st.m15.o3: Check and compare regression models by their residuals, adjusted R², residual standard error and cross-validated error, and choose the simplest adequate one
  - st.m15.o4: Plan a two-level factorial or fractional factorial experiment, and estimate and test its main effects and interactions
  - st.m15.o5: Fit a second-order response surface and locate and classify its stationary point
topics:
  - "Multiple linear regression in depth"
  - "Polynomial regression"
  - "Nonlinear regression"
  - "Checking and comparing models"
  - "Two-level factorial designs"
  - "Fractional factorial designs"
  - "Response surfaces"
---

Part I fitted straight lines and planes (Modules 11–13) and compared group means (Module 14). Real engineering responses bend, depend on how factors combine, and are often studied in experiments the engineer plans. This module carries regression and analysis of variance the rest of the way, in two halves.

**Regression that bends.** An *interaction term* lets the effect of one predictor depend on another; an *indicator variable* puts a yes-or-no factor into the equation; the *partial F-test* asks whether a group of terms earns its place. A *polynomial* follows a curve with x and x²; a *nonlinear* model, such as a rise to a limit, has parameters with physical meaning and is fitted by a search. Then the question every model raises: is it adequate, and is a simpler one as good?

**Experiments that are planned.** A *two-level factorial* runs every combination of the factors' low and high settings and estimates each factor's effect and every interaction from the same runs. A *fractional factorial* runs only a planned part of them, and pays for it with aliases. A *response surface* fits a curved model near the best settings and finds where the response peaks.

This module has seven topics and a module check. Each topic has these lesson tabs (and My notes, for your own notes):

- **Learn** explains the idea, gives the formulas with their sources, works a case from its numbers, and shows the Python and R.
- **Example** has an example to try: the Workbench's analysis on data, worked out again as you change a setting, with its figure. The last example is the item's worked example, with its data, every result and the program's own Python and R.
- **Exercise** gives you new data to analyse (or, for two topics, questions). Use the Workbench, Python or R, type the answers, and press **Check my answers**. The item is complete when you pass.
- **Reference** has the formulas, the functions and where to read more.

The Workbench (Ctrl+B) has what this module needs. **Multiple regression** now builds terms from columns: *speed^2* is a squared term and *feed\*coolant* an interaction, and **Terms to test together** runs the partial F-test; with every variable, its square and every product of two, it also finds the stationary point of a response surface. **Nonlinear regression** fits six curves by least squares. **Two-level factorial design** estimates the effects of a 2^k or fractional factorial, tests them, and lists the aliases. Ctrl+L brings you back to the Course.

**The data in this module are illustrative**: made up for this book, with realistic sizes and patterns. They are not measurements of real products or processes.

The module check, the last item, asks ten questions over all five outcomes. You need 80 % to pass, and you can try again.
