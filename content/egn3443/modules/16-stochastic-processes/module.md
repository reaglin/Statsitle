---
id: st.m16
number: 16
part: Part II · Advanced Statistics
title: "Stochastic Processes"
status: ready
minutes: 260
prerequisites: [st.m4, st.m5]
outcomes:
  - st.m16.o1: Model a system as a Markov chain, and calculate its state probabilities after n steps, its long-run (steady) state and the mean return time to a state
  - st.m16.o2: Calculate probabilities for the counts and the waiting times of a Poisson process, including merged and thinned processes
  - st.m16.o3: Explain how a random walk leads to Brownian motion (the Wiener process), and calculate the mean, the variance and probabilities of a Wiener process with drift
  - st.m16.o4: Simulate a system driven by noise step by step with the Euler–Maruyama method, and explain why its mean and its typical path can differ
topics:
  - "Markov chains"
  - "Poisson processes"
  - "Random walks and Brownian motion"
  - "Systems driven by noise"
---

Most of this book treats a sample as a set of measurements in no particular order. Many engineering systems are not like that. A pump is working today, worn next week and failed the week after. Alarms arrive one after another through a shift. The error of an instrument wanders a little further from zero each month. In all of these, chance acts **again and again as time passes**, and what happens next can depend on where the system is now. A model of such a system is a **stochastic process**: a collection of random variables, one for each time.

This module has four topics, and each one adds something to the one before it.

- **Markov chains**: a system that moves among a few states in steps, such as working, worn and failed. A table of probabilities gives its future and the share of time it spends in each state in the long run.
- **Poisson processes**: events that happen at random moments, such as alarms or failures. The counts are Poisson (Module 4), the gaps are exponential (Module 5), and streams can be merged and split.
- **Random walks and Brownian motion**: a quantity that is the sum of many small random steps. Its spread grows with the square root of time.
- **Systems driven by noise**: a rule that says how a quantity changes in a short time, with a random part. You simulate it step by step, and see why the mean can tell a different story from the typical path.

Each topic has these lesson tabs (and My notes, for your own notes):

- **Learn** explains the idea, works a small case by hand, and shows the Python and R.
- **Example** has examples to try, each with a picture or a figure that you can change. The last one is the item's worked example.
- **Exercise** gives you new cases, as questions. Several ask for a number that you find by hand, in the Workbench, or with Python or R.
- **Reference** has the formulas, the functions and where to read more.

**This module is worked in Python and R.** The Workbench has no analysis for Markov chains or for simulated paths. Each lesson therefore gives a short, complete program in both languages, with the output that the Python program prints. Copy a program, run it, and change its numbers. Item 0.2 says where to run Python and R. Where a Workbench analysis does fit (the Poisson, exponential, normal and lognormal probabilities), the lesson names it. Ctrl+B opens the Workbench, and Ctrl+L brings you back to the Course.

**About random numbers.** A simulation in this module starts from a **seed**, 16, so it prints the same numbers each time you run it. Python and R make their random numbers in different ways. The R programs give results close to the ones on the page, and not equal to them.

**The data in this module are illustrative**: made up for this book, with realistic sizes. They are not measurements of real equipment.

The module check, the last item, asks ten questions over all four outcomes. You need 80 % to pass, and you can try again.
