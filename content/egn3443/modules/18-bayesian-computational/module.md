---
id: st.m18
number: 18
part: Part II · Advanced Statistics
title: "Bayesian and Computational Statistics"
status: ready
minutes: 255
prerequisites: [st.m5, st.m7]
outcomes:
  - st.m18.o1: Update a prior distribution for a proportion, a rate or a mean with data, and interpret the posterior distribution and its credible interval
  - st.m18.o2: Estimate the parameters of a model by maximum likelihood, with a standard error, from complete and from right-censored data
  - st.m18.o3: Estimate a probability or a mean by Monte Carlo simulation, state its standard error, and choose the number of draws
  - st.m18.o4: Find a standard error and a percentile interval by bootstrapping, and recognize data for which the bootstrap fails
topics:
  - "Bayesian inference"
  - "Maximum likelihood"
  - "Monte Carlo simulation"
  - "Bootstrapping"
---

Part I estimated a mean or a proportion with a formula, and put an interval around it with another formula. Real problems do not always have a formula. An engineer may have earlier knowledge that should count, a life test that ended before every part failed, a design with six uncertain dimensions, or a small, skewed sample and a question about its median. This module has four general tools for such problems.

**Two ways to learn from data.** *Bayesian inference* starts from what is known before the data, a *prior distribution*, and updates it with Bayes' rule (item 3.5). *Maximum likelihood* uses the data alone: it takes the parameter values that make the likelihood of the observed data largest. Module 5 used it to fit a distribution. Here you see how it works, how to get a standard error from it, and how it uses parts that have not failed yet.

**Two ways to let the computer do the work.** *Monte Carlo simulation* draws random inputs many times and counts what happens. *Bootstrapping* draws new samples from your own sample, to see how much an estimate would change from one sample to the next.

This module has four topics and a module check. Each topic has these lesson tabs (and My notes, for your own notes):

- **Learn** explains the idea, works a small case by hand, and gives a short program in Python and in R with its output.
- **Example** has a case worked in Python and R, with its data, a picture and what the results mean, and an example to try that you can change on the page.
- **Exercise** gives you new data and questions. Run Python or R, type the numbers, and press **Check my answers**. The item is complete when you pass.
- **Reference** has the formulas, the functions and where to read more.

**This module's analyses are done in Python or R, not in the Workbench.** Item 0.2 shows how to run both. In Python you need numpy and scipy, which Google Colab already has; the R programs in the lessons need no extra package. The Workbench still helps with the ideas: its **Discrete distribution**, **Continuous distribution** and **Simulation** are used in the examples to try.

**Random numbers.** Programs that use random draws set a *seed*, 18 on these pages, so that you get the same output when you run them again. R draws different random numbers from Python, so its answers differ a little. The pages say how much to expect.

**The data in this module are illustrative**: made up for this book, with realistic sizes and patterns. They are not measurements of real products or processes.

The module check, the last item, asks ten questions over all four outcomes. You need 80 % to pass, and you can try again.
