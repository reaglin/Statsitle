# Statistics+ — outcomes

Every module's outcomes with their **stable IDs** (progress, mastery and reports key off them), in the course's own MO
wording from https://reaglin.github.io/EGN3443/; the items that teach each one; the exercises graded by the engine; and
the module-check and practice questions that give evidence for it. **Ron reviews them** (plan 13.6).
Written by `tools/make-outcomes.py`; do not edit by hand. `ContentTests` fails if an outcome has no item or no check question.

## Module 0: Start here

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m0.o1` | Navigate Statistics+ to reach the modules, their items and tabs, the Workbench, and your progress. | 0.1 How Statistics+ works | — | 0 / 6 |
| `st.m0.o2` | Run the course's Python or R code and read the results it prints. | 0.2 Python and R for this course | 1 | 0 / 0 |
| `st.m0.o3` | Organize an assignment as a report with the course's sections, from the title to the appendices. | 0.3 The report template | — | 0 / 6 |

## Module 1: Introduction to Statistics for Engineers

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m1.o1` | Calculate descriptive statistics — including measures of central tendency, spread, and shape — for a given engineering dataset. | 1.1 Introduction to statistics in engineering; 1.2 Descriptive statistics; 1.3 Data variability and distribution shape; 1.6 Applications in engineering analysis and quality control | 2 | 2 / 4 |
| `st.m1.o2` | Select the appropriate probability distribution (normal, binomial, or Poisson) to model a described engineering scenario. | 1.4 Probability distributions | — | 2 / 7 |
| `st.m1.o3` | Interpret confidence intervals and hypothesis test results in the context of real-world engineering tolerances and decision-making constraints. | 1.5 Statistical inference and interpretation | — | 2 / 7 |
| `st.m1.o4` | Construct a frequency distribution or visual representation (histogram or box plot) to characterize the variability and distribution shape of an engineering dataset. | 1.3 Data variability and distribution shape; 1.6 Applications in engineering analysis and quality control | 1 | 2 / 5 |
| `st.m1.o5` | Differentiate between sources of data variability and explain their implications for process consistency and product quality in a manufacturing context. | 1.1 Introduction to statistics in engineering; 1.3 Data variability and distribution shape; 1.6 Applications in engineering analysis and quality control | 1 | 2 / 4 |

## Module 2: Descriptive Statistics

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m2.o1` | Calculate measures of central tendency (mean, median, and mode) from a given dataset. | 2.1 Introduction to descriptive statistics; 2.2 Measures of central tendency | 1 | 3 / 1 |
| `st.m2.o2` | Calculate measures of variability, including range, variance, and standard deviation, for a given dataset. | 2.1 Introduction to descriptive statistics; 2.3 Measures of variability | 1 | 2 / 1 |
| `st.m2.o3` | Classify the shape of a data distribution as symmetrical, positively skewed, or negatively skewed based on its characteristics. | 2.4 Data distribution (symmetry and skewness) | — | 2 / 8 |
| `st.m2.o4` | Select the appropriate measure of central tendency for a dataset given its data type and distributional context. | 2.2 Measures of central tendency; 2.4 Data distribution (symmetry and skewness); 2.5 Selecting and applying the right measures | 1 | 2 / 4 |
| `st.m2.o5` | Interpret computed descriptive statistics in the context of a real dataset to communicate meaningful insights to a specified audience. | 2.1 Introduction to descriptive statistics; 2.3 Measures of variability; 2.5 Selecting and applying the right measures | 1 | 1 / 8 |

## Module 3: Probability Concepts

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m3.o1` | Construct a sample space for a given probability experiment using systematic methods such as lists, tables, or tree diagrams. | 3.2 Sample spaces and events | — | 2 / 7 |
| `st.m3.o2` | Calculate event probabilities using the complementary probability rule, the addition rule, and the multiplication rule. | 3.2 Sample spaces and events; 3.4 Core probability rules | 1 | 3 / 3 |
| `st.m3.o3` | Differentiate between theoretical and experimental probability by comparing their definitions, derivation methods, and the role of the Law of Large Numbers. | 3.1 Introduction to probability; 3.3 Theoretical vs experimental probability | 1 | 2 / 3 |
| `st.m3.o4` | Interpret a calculated probability value in plain language within a real-world engineering or decision-making context. | 3.1 Introduction to probability; 3.3 Theoretical vs experimental probability; 3.5 Interpreting probability in context | 1 | 1 / 5 |
| `st.m3.o5` | Select the appropriate probability rule — complementary, general addition, or general multiplication — for solving a multi-step probability problem. | 3.4 Core probability rules; 3.5 Interpreting probability in context | 1 | 2 / 3 |

## Module 4: Discrete Probability Distributions

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m4.o1` | Construct a valid discrete probability distribution by assigning probabilities to all possible outcomes that satisfy both the non-negativity and summation-to-one properties. | 4.1 Introduction to discrete distributions; 4.2 Probability mass functions | — | 2 / 9 |
| `st.m4.o2` | Calculate the expected value and variance of a discrete random variable using its probability mass function. | 4.3 Expected value and variance | 1 | 2 / 0 |
| `st.m4.o3` | Differentiate between the binomial and Poisson distributions by evaluating whether a given scenario satisfies the defining conditions of each distribution. | 4.4 The binomial distribution; 4.5 The Poisson distribution; 4.6 Applying discrete distributions | 2 | 2 / 8 |
| `st.m4.o4` | Compute exact probabilities for real-world scenarios using the binomial and Poisson probability formulas with correctly identified parameters. | 4.4 The binomial distribution; 4.5 The Poisson distribution; 4.6 Applying discrete distributions | 2 | 2 / 1 |
| `st.m4.o5` | Interpret computed probabilities, expected values, and variances within the context of an applied engineering or scientific problem to support a data-driven conclusion. | 4.1 Introduction to discrete distributions; 4.2 Probability mass functions; 4.3 Expected value and variance; 4.4 The binomial distribution; 4.5 The Poisson distribution; 4.6 Applying discrete distributions | 3 | 2 / 4 |

## Module 5: Continuous Probability Distributions

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m5.o1` | Distinguish between discrete and continuous random variables by identifying the role of the probability density function and the cumulative distribution function in describing continuous probability distributions. | 5.1 Introduction to continuous distributions; 5.5 Calculating and interpreting probabilities | — | 2 / 7 |
| `st.m5.o2` | Calculate probabilities for the uniform, normal, and exponential distributions using their respective formulas, z-score conversion, and cumulative distribution functions. | 5.2 The uniform distribution; 5.3 The normal distribution; 5.4 The exponential distribution; 5.5 Calculating and interpreting probabilities | 3 | 5 / 5 |
| `st.m5.o3` | Select the appropriate continuous probability distribution to model a given real-world scenario by evaluating the characteristics of the uniform, normal, and exponential distributions against the properties of the data. | 5.2 The uniform distribution; 5.3 The normal distribution; 5.4 The exponential distribution; 5.6 Applying continuous distributions | 4 | 2 / 0 |
| `st.m5.o4` | Interpret calculated probabilities from continuous distributions within the context of a real-world engineering or professional problem to support data-driven decision-making. | 5.5 Calculating and interpreting probabilities; 5.6 Applying continuous distributions | 1 | 1 / 2 |

## Module 6: Sampling Distributions

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m6.o1` | Distinguish between population parameters and sample statistics in the context of a given data analysis scenario. | 6.1 Introduction to sampling distributions; 6.2 Population parameters vs sample statistics | — | 2 / 7 |
| `st.m6.o2` | Calculate the mean and standard error of a sampling distribution of the sample mean using the Central Limit Theorem formulas. | 6.1 Introduction to sampling distributions; 6.3 The Central Limit Theorem; 6.5 Interpreting and applying sampling distributions | 2 | 2 / 2 |
| `st.m6.o3` | Predict how changes in sample size affect the spread of a sampling distribution by applying the inverse relationship between sample size and standard error. | 6.4 The effect of sample size on variability | 1 | 3 / 0 |
| `st.m6.o4` | Identify the conditions under which the Central Limit Theorem justifies using a normal distribution approximation for the sampling distribution of the mean. | 6.3 The Central Limit Theorem | 1 | 2 / 0 |
| `st.m6.o5` | Interpret a sampling distribution to distinguish natural sampling variability from meaningful differences in a real-world engineering data scenario. | 6.5 Interpreting and applying sampling distributions | 1 | 1 / 0 |

## Module 7: Point Estimation and Confidence Intervals

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m7.o1` | Distinguish between the properties of unbiasedness and efficiency when evaluating point estimators such as the sample mean and sample proportion. | 7.1 Introduction to point estimation | — | 2 / 8 |
| `st.m7.o2` | Apply the Central Limit Theorem to justify the use of normal-based inference methods for the sampling distribution of the sample mean. | 7.2 Sampling distributions and the central limit theorem; 7.3 Confidence intervals for means | 2 | 2 / 0 |
| `st.m7.o3` | Construct confidence intervals for population means and proportions by selecting the appropriate distribution (z or t), computing the margin of error, and forming the interval. | 7.3 Confidence intervals for means; 7.4 Confidence intervals for proportions; 7.6 Precision and margin of error; 7.7 Applying estimation to real data | 4 | 3 / 0 |
| `st.m7.o4` | Evaluate the effect of confidence level, sample size, and population variability on the width and precision of a confidence interval. | 7.5 Interpreting confidence intervals; 7.6 Precision and margin of error; 7.7 Applying estimation to real data | 2 | 2 / 1 |
| `st.m7.o5` | Interpret a confidence interval in context using correct statistical language that accurately reflects the meaning of the confidence level. | 7.5 Interpreting confidence intervals; 7.7 Applying estimation to real data | 1 | 1 / 6 |

## Module 8: Hypothesis Testing

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m8.o1` | Construct correctly structured null and alternative hypotheses — including directional and non-directional forms — from a given real-world engineering claim. | 8.1 Foundations of hypothesis testing; 8.2 Formulating the null and alternative hypotheses | — | 2 / 7 |
| `st.m8.o2` | Select the appropriate hypothesis test (one-sample t-test, two-sample t-test, paired t-test, chi-square, or ANOVA) for a given data scenario based on data type, number of groups, and sample characteristics. | 8.5 Applying common hypothesis tests | 1 | 2 / 0 |
| `st.m8.o3` | Calculate a test statistic and corresponding p-value for a given sample dataset using the correct sampling distribution. | 8.3 Test statistics and sampling distributions; 8.4 P-values and significance levels; 8.5 Applying common hypothesis tests | 3 | 3 / 0 |
| `st.m8.o4` | Evaluate a hypothesis test conclusion by comparing the p-value to a pre-specified significance level and distinguishing statistical significance from practical significance. | 8.1 Foundations of hypothesis testing; 8.4 P-values and significance levels; 8.7 Interpreting and communicating results | 2 | 2 / 3 |
| `st.m8.o5` | Differentiate between Type I and Type II errors in a hypothesis testing scenario and identify the consequences of each error type for a given engineering context. | 8.1 Foundations of hypothesis testing; 8.6 Type I and Type II errors; 8.7 Interpreting and communicating results | 2 | 1 / 1 |

## Module 9: Hypothesis Testing II

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m9.o1` | Select the appropriate hypothesis test (two-sample z-test, two-sample t-test, or paired-sample t-test) for a given engineering scenario based on data type, sample size, and sample independence | 9.1 Two-sample hypothesis tests; 9.2 Paired sample comparisons; 9.3 Selecting the appropriate test | 2 | 2 / 6 |
| `st.m9.o2` | Compute the test statistic for two-sample and paired-sample hypothesis tests using the correct formula and degrees of freedom | 9.1 Two-sample hypothesis tests; 9.2 Paired sample comparisons | 2 | 2 / 0 |
| `st.m9.o3` | Evaluate whether the assumptions underlying two-sample and paired-sample tests are satisfied for a given dataset | 9.4 Assumptions and conditions; 9.5 Introduction to non-parametric methods | 2 | 2 / 0 |
| `st.m9.o4` | Interpret p-values and confidence intervals from two-sample and paired-sample tests to distinguish between statistical significance and practical significance | 9.6 Interpreting and communicating results | 1 | 2 / 0 |
| `st.m9.o5` | Identify an appropriate non-parametric alternative when the assumptions of a parametric two-sample test cannot be satisfied | 9.3 Selecting the appropriate test; 9.5 Introduction to non-parametric methods | 1 | 2 / 2 |

## Module 10: Two-Sample Hypothesis Testing

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m10.o1` | Distinguish between independent and paired sample designs based on the relationship between observations across two groups | 10.1 Foundations of two-sample testing; 10.2 Independent vs paired samples | — | 2 / 10 |
| `st.m10.o2` | Verify the statistical assumptions required for a selected two-sample hypothesis test prior to its application | 10.3 Assumptions and conditions; 10.5 Comparing two proportions | 2 | 2 / 0 |
| `st.m10.o3` | Calculate the appropriate test statistic for comparing two population means using either the independent samples t-test or the paired samples t-test | 10.4 Comparing two means | 1 | 2 / 0 |
| `st.m10.o4` | Compute the z-test statistic for the difference between two population proportions using a pooled proportion estimate | 10.5 Comparing two proportions | 1 | 2 / 0 |
| `st.m10.o5` | Evaluate two-sample hypothesis test results by interpreting p-values and confidence intervals within the real-world context of the problem | 10.1 Foundations of two-sample testing; 10.4 Comparing two means; 10.6 Interpreting results and decisions | 2 | 2 / 4 |

## Module 11: Regression Analysis

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m11.o1` | Construct a simple linear regression equation using the least squares method from a given dataset | 11.1 Foundations of regression; 11.2 Simple linear regression | 2 | 2 / 0 |
| `st.m11.o2` | Interpret regression coefficients, R-squared, Adjusted R-squared, p-values, and the F-statistic from regression output to draw conclusions about model fit and predictor significance | 11.4 Evaluating model performance; 11.5 Interpreting regression results | 2 | 3 / 0 |
| `st.m11.o3` | Differentiate between simple and multiple regression models based on the number of predictor variables and the research question being addressed | 11.1 Foundations of regression; 11.3 Multiple regression models (a preview) | 1 | 1 / 5 |
| `st.m11.o4` | Evaluate a regression model's validity by performing residual analysis and checking key assumptions such as linearity, independence, homoscedasticity, and normality | 11.4 Evaluating model performance; 11.6 Applying regression to real data | 2 | 3 / 0 |
| `st.m11.o5` | Apply regression analysis to a real-world dataset and communicate findings as actionable, data-driven insights appropriate for a non-technical audience | 11.5 Interpreting regression results; 11.6 Applying regression to real data | 2 | 1 / 0 |

## Module 12: Multiple Regression

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m12.o1` | Construct a multiple regression equation by selecting appropriate predictor variables and estimating coefficients using ordinary least squares | 12.1 From simple to multiple regression; 12.2 Model specification and structure; 12.5 Building and evaluating models | 2 | 2 / 4 |
| `st.m12.o2` | Interpret partial regression coefficients in a multiple regression model as the unique effect of each predictor on the outcome while holding all other predictors constant | 12.1 From simple to multiple regression; 12.3 Interpreting regression coefficients | 2 | 2 / 0 |
| `st.m12.o3` | Differentiate between R-squared and adjusted R-squared as measures of model fit in the context of multiple predictor variables | 12.4 Assessing model fit; 12.5 Building and evaluating models | 2 | 2 / 0 |
| `st.m12.o4` | Evaluate overall multiple regression model significance using the F-test to determine whether the model explains a statistically significant proportion of variance in the outcome variable | 12.4 Assessing model fit; 12.5 Building and evaluating models | 2 | 2 / 0 |
| `st.m12.o5` | Justify the inclusion or removal of predictor variables during model refinement based on adjusted R-squared, coefficient significance, and underlying regression assumptions | 12.2 Model specification and structure; 12.5 Building and evaluating models | 1 | 2 / 2 |

## Module 13: Validating Regression

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m13.o1` | Identify violations of core regression assumptions — including linearity, homoscedasticity, independence, and normality of residuals — using residual diagnostic plots | 13.1 Foundations of regression validation; 13.2 Assessing model assumptions; 13.3 Residual analysis; 13.6 Model refinement and decisions | 3 | 2 / 5 |
| `st.m13.o2` | Compute residuals for a given regression model and interpret their patterns to detect model misfit or assumption violations | 13.1 Foundations of regression validation; 13.3 Residual analysis | 1 | 2 / 0 |
| `st.m13.o3` | Distinguish among the holdout method, k-fold cross-validation, and leave-one-out cross-validation in terms of their procedures and appropriate use cases | 13.4 Cross-validation techniques | 1 | 2 / 1 |
| `st.m13.o4` | Diagnose common regression model weaknesses — including multicollinearity, outliers, and influential observations — using systematic diagnostic workflows and plots | 13.5 Diagnosing model weaknesses | 1 | 2 / 0 |
| `st.m13.o5` | Recommend specific model refinement strategies — such as variable removal, variable transformation, or functional form adjustment — based on validation findings | 13.6 Model refinement and decisions | 1 | 2 / 0 |

## Module 14: ANOVA

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m14.o1` | Justify the use of ANOVA over multiple t-tests when comparing means across three or more groups by explaining how multiple t-tests inflate the Type I error rate | 14.1 Introduction to ANOVA; 14.6 Post-hoc testing and interpreting results | 2 | 2 / 0 |
| `st.m14.o2` | Verify that a dataset meets the core ANOVA assumptions of normality, homogeneity of variance, and independence of observations using visual methods and formal statistical tests | 14.2 Assumptions underlying ANOVA; 14.4 One-way ANOVA | 2 | 2 / 0 |
| `st.m14.o3` | Calculate the F-statistic for a one-way ANOVA by partitioning total variance into between-group and within-group components and organizing results in an ANOVA summary table | 14.3 The F-statistic and ANOVA logic; 14.4 One-way ANOVA | 2 | 2 / 0 |
| `st.m14.o4` | Differentiate between main effects and interaction effects in a multi-factor ANOVA design by analyzing F-statistics and their associated p-values for each variance component | 14.5 Multi-factor designs | 1 | 2 / 0 |
| `st.m14.o5` | Select an appropriate post-hoc testing procedure and interpret its pairwise comparison output to identify which specific group means differ following a significant ANOVA result | 14.6 Post-hoc testing and interpreting results | 1 | 2 / 0 |

## Module 15: "Advanced Regression and Experimental Design"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m15.o1` | Extend a multiple regression with indicator variables and interaction terms, interpret their coefficients, and test a group of terms together with the partial F-test | 15.1 Multiple regression in depth | 1 | 3 / 0 |
| `st.m15.o2` | Fit polynomial and nonlinear regression models by least squares and interpret their parameters in engineering terms | 15.2 Polynomial regression; 15.3 Nonlinear regression | 2 | 3 / 0 |
| `st.m15.o3` | Check and compare regression models by their residuals, adjusted R², residual standard error and cross-validated error, and choose the simplest adequate one | 15.2 Polynomial regression; 15.4 Checking and comparing models | 1 | 1 / 7 |
| `st.m15.o4` | Plan a two-level factorial or fractional factorial experiment, and estimate and test its main effects and interactions | 15.5 Two-level factorial designs; 15.6 Fractional factorial designs | 1 | 2 / 6 |
| `st.m15.o5` | Fit a second-order response surface and locate and classify its stationary point | 15.7 Response surfaces | 1 | 1 / 0 |

## Module 16: "Stochastic Processes"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m16.o1` | Model a system as a Markov chain, and calculate its state probabilities after n steps, its long-run (steady) state and the mean return time to a state | 16.1 Markov chains | — | 3 / 7 |
| `st.m16.o2` | Calculate probabilities for the counts and the waiting times of a Poisson process, including merged and thinned processes | 16.2 Poisson processes | — | 3 / 7 |
| `st.m16.o3` | Explain how a random walk leads to Brownian motion (the Wiener process), and calculate the mean, the variance and probabilities of a Wiener process with drift | 16.3 Random walks and Brownian motion | — | 2 / 7 |
| `st.m16.o4` | Simulate a system driven by noise step by step with the Euler–Maruyama method, and explain why its mean and its typical path can differ | 16.4 Systems driven by noise | — | 2 / 7 |

## Module 17: "Multivariate and Reliability Analysis"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m17.o1` | Summarize several correlated measurements by their mean vector, covariance matrix and correlation matrix, and use the Mahalanobis distance to find an unusual combination | 17.1 Several measurements together | — | 3 / 7 |
| `st.m17.o2` | Calculate the limits of a control chart, read its signals, and compare a stable process with its specification by Cp and Cpk | 17.2 Control charts and capability | — | 3 / 7 |
| `st.m17.o3` | Calculate the reliability of series, parallel, k-out-of-n and mixed systems, over time for exponential parts, and judge when independence fails | 17.3 System reliability | — | 2 / 8 |
| `st.m17.o4` | Propagate the uncertainty of measured inputs to a calculated result, with correlation where it exists, and check the result by simulation | 17.4 Uncertainty propagation | — | 2 / 7 |

## Module 18: "Bayesian and Computational Statistics"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m18.o1` | Update a prior distribution for a proportion, a rate or a mean with data, and interpret the posterior distribution and its credible interval | 18.1 Bayesian inference | — | 3 / 6 |
| `st.m18.o2` | Estimate the parameters of a model by maximum likelihood, with a standard error, from complete and from right-censored data | 18.2 Maximum likelihood | — | 3 / 6 |
| `st.m18.o3` | Estimate a probability or a mean by Monte Carlo simulation, state its standard error, and choose the number of draws | 18.3 Monte Carlo simulation | — | 2 / 6 |
| `st.m18.o4` | Find a standard error and a percentile interval by bootstrapping, and recognize data for which the bootstrap fails | 18.4 Bootstrapping | — | 2 / 6 |

## Module 19: "Biology and Medicine"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m19.o1` | Explain how a clinical trial uses randomization, blinding and a planned sample size, and compare two treatments' outcome rates | 19.1 Clinical trials | 1 | 2 / 0 |
| `st.m19.o2` | Calculate incidence, prevalence, relative risk and the odds ratio from a study's 2 × 2 table, and explain confounding | 19.2 Epidemiology | 1 | 2 / 0 |
| `st.m19.o3` | Find a diagnostic test's predictive values from its sensitivity, specificity and the prevalence with Bayes' rule, and read an ROC curve | 19.3 Diagnostic tests | 1 | 2 / 0 |
| `st.m19.o4` | Estimate a survival curve with the Kaplan–Meier method, and describe time to an event with the hazard and a parametric model | 19.4 Survival analysis | 1 | 1 / 0 |
| `st.m19.o5` | Test Hardy–Weinberg equilibrium with a chi-square test, and control the false discovery rate when many genes are tested at once | 19.5 Genetics and genomics | 1 | 2 / 0 |
| `st.m19.o6` | Fit a dose–response line on the logit scale and estimate the LD50 or EC50 | 19.6 Dose–response and bioassay | 1 | 1 / 0 |

## Module 20: "Business and Economics"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m20.o1` | Estimate a price elasticity from a log–log regression on economic data, and explain how an omitted variable can bias it | 20.1 Econometrics | 1 | 2 / 0 |
| `st.m20.o2` | Forecast an economic series with a trend, a moving average or exponential smoothing, and give the forecast's uncertainty | 20.2 Economic forecasting | 1 | 1 / 0 |
| `st.m20.o3` | Calculate inflation from a price index, and fit and read a Taylor rule for a central bank's policy rate | 20.3 Monetary policy | 1 | 2 / 0 |
| `st.m20.o4` | Measure the risk of a decision with the expected value, the standard deviation and the Value at Risk | 20.4 Risk and uncertainty | 1 | 2 / 0 |
| `st.m20.o5` | Estimate a stock's beta and alpha by regression, and explain diversification with the variance of a portfolio | 20.5 Asset pricing | 1 | 2 / 0 |
| `st.m20.o6` | Design and analyze market research: a survey's margin of error and an A/B test of two conversion rates | 20.6 Market research and A/B testing | 1 | 1 / 0 |

## Module 21: "Environmental and Earth Sciences"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m21.o1` | Estimate a design flood or rainfall from annual maxima with a probability distribution, and relate the return period to the exceedance probability | 21.1 Frequency analysis of floods and rainfall | 1 | 2 / 0 |
| `st.m21.o2` | Detect and size a trend in a climate or environmental record with regression and the Mann–Kendall test | 21.2 Extreme values and climate trends | 1 | 2 / 0 |
| `st.m21.o3` | Model skewed monitoring data with a lognormal distribution, judge compliance with a standard, and handle values below a detection limit | 21.3 Water and air quality monitoring | 1 | 1 / 0 |
| `st.m21.o4` | Interpolate a quantity between measured places, and read a variogram's nugget, slope, sill and range | 21.4 Spatial statistics | — | 1 / 5 |
| `st.m21.o5` | Describe earthquake occurrence with the Gutenberg–Richter law and the chance of at least one event with a Poisson model | 21.5 Earthquakes and natural hazards | 1 | 2 / 0 |
| `st.m21.o6` | Estimate an animal population by mark–recapture and describe a community with a diversity index | 21.6 Ecological sampling | 1 | 2 / 0 |

## Module 22: "Social Sciences and Psychology"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m22.o1` | Plan a survey sample, report a poll's margin of error, and explain the errors it does not cover (coverage, nonresponse, wording) | 22.1 Survey design and polling | 1 | 2 / 0 |
| `st.m22.o2` | Build a scale from Likert items and judge its reliability with Cronbach's alpha and its validity | 22.2 "Measurement: Likert scales, reliability and validity" | — | 1 / 5 |
| `st.m22.o3` | Analyze a two-group psychology experiment, report the effect size, and read and write an APA results line | 22.3 Experiments in psychology | 1 | 2 / 0 |
| `st.m22.o4` | Tell correlation from causation in observational data, and recognize confounding and Simpson's paradox | 22.4 Correlation, causation and confounding | 1 | 2 / 0 |
| `st.m22.o5` | Turn a raw test score into a z-score, a standard score and a percentile against norms, and explain the idea of factor analysis | 22.5 "Psychometrics: scores, norms and percentiles" | 1 | 2 / 0 |
| `st.m22.o6` | Explain the replication crisis, p-hacking and preregistration, and plan a study with enough power | 22.6 The replication crisis | 1 | 1 / 0 |

## Module 23: "Data Science and Computing"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m23.o1` | Judge a predictive model on data it has not seen, with a training and test split and cross-validation, and recognize overfitting | 23.1 "Learning from data: training, testing and cross-validation" | 1 | 2 / 0 |
| `st.m23.o2` | Read a classifier's confusion matrix and calculate accuracy, precision, recall and the F1 score, and explain logistic regression as a classifier | 23.2 Classification and its measures | — | 2 / 5 |
| `st.m23.o3` | Run and read an online A/B test at scale, including the traps of peeking and many metrics, and judge practical significance | 23.3 Online experiments | 1 | 1 / 0 |
| `st.m23.o4` | Classify with naive Bayes by combining a prior with the evidence of several features | 23.4 Naive Bayes | 1 | 2 / 0 |
| `st.m23.o5` | Group data with k-means and flag anomalies with z-scores, fences and control limits | 23.5 Clustering and anomaly detection | 1 | 2 / 0 |
| `st.m23.o6` | Benchmark a system's performance with a confidence interval, model arrivals with the Poisson distribution, and calculate availability | 23.6 Performance and reliability of systems | 1 | 1 / 0 |

## Module 24: "Sports"

| ID | The learner can | Taught in | Graded exercises | Questions (check / practice) |
|---|---|---|---|---|
| `st.m24.o1` | Compare batting statistics by how well they track run scoring, and explain regression to the mean in player performance | 24.1 Sabermetrics and moneyball | 1 | 2 / 0 |
| `st.m24.o2` | Fit the Pythagorean expectation as a regression on the log scale, and read a team's luck from its residual | 24.2 The Pythagorean expectation | 1 | 2 / 0 |
| `st.m24.o3` | Calculate an Elo expected score and rating change, a win probability from the score and the time left, and the chance of winning a series | 24.3 Ratings and win probability | 1 | 2 / 0 |
| `st.m24.o4` | Test for a hot hand with a 2 × 2 table and a runs test, and explain what chance alone produces in a sequence of shots | 24.4 Streaks and the hot hand | 1 | 2 / 0 |
| `st.m24.o5` | Turn odds into implied probabilities, explain why they add to more than 1, and calculate an expected value | 24.5 Odds as probability | 1 | 1 / 0 |
| `st.m24.o6` | Judge a fitness test's reliability with the test–retest correlation and the typical error, and decide whether a change is bigger than the smallest worthwhile change | 24.6 Sports science and measurement | 1 | 1 / 0 |

## Totals

125 outcomes; 137 graded exercises, 240 module-check questions and 301 practice questions
list one of them (an exercise counts once for each outcome its item lists).

## How the outcomes meet the statewide course guides (W.13)

Statistics+ follows Ron's own course, EGN3443 (https://reaglin.github.io/EGN3443/). Its outcomes are mapped here to the
statewide guides on the Florida Course Repository: **EGN3443 Statistical Topics in Engineering** (about 4 schools),
**STA2023 Elementary Statistics** (40 schools, the most offered statistics course in Florida) and **STA3032 Probability and
Statistics for Engineers** (5 state universities, the engineering equivalent; its guide published 2026-12-01). The mapping is
written by hand in `tools/outcome_guides.py` (STA3032 read from the EGN3443 column, with its own exceptions listed there);
`tools/make-outcomes.py` checks it against the content and writes `content/egn3443/outcome-map.json`, each module page's
table *The courses these outcomes meet*. Part II's Modules 15 and 18 are mapped; Modules 16 and 17 are in development and not mapped yet.

*A PlusBook accompanies a real course* (Ron, 2026-11-30): a guide outcome the book does not meet is listed for the instructor,
who steers the course; it is not a fault the book must close.

### EGN3443 · Statistical Topics in Engineering

| Guide | What it asks | The book's outcomes that meet it |
|---|---|---|
| 1 | Probability theory | `st.m3.o1`, `st.m3.o2`, `st.m3.o3`, `st.m3.o4`, `st.m3.o5`, `st.m19.o2`, `st.m19.o3`, `st.m23.o4`, `st.m24.o3` |
| 2 | Discrete probability distributions | `st.m1.o2`, `st.m4.o1`, `st.m4.o2`, `st.m4.o3`, `st.m4.o4`, `st.m4.o5`, `st.m16.o2`, `st.m20.o4`, `st.m21.o5`, `st.m23.o6`, `st.m24.o3`, `st.m24.o5` |
| 3 | Continuous probability distributions | `st.m1.o2`, `st.m5.o1`, `st.m5.o2`, `st.m5.o3`, `st.m5.o4`, `st.m16.o2`, `st.m16.o3`, `st.m21.o1`, `st.m21.o3`, `st.m22.o5` |
| 4 | Joint and marginal distributions | `st.m17.o1`, `st.m17.o4`, `st.m20.o5` |
| 5 | Sampling distributions and the CLT | `st.m6.o2`, `st.m6.o3`, `st.m6.o4`, `st.m6.o5`, `st.m7.o2` |
| 6 | Point estimation | `st.m7.o1`, `st.m18.o2` |
| 7 | Confidence intervals | `st.m1.o3`, `st.m7.o3`, `st.m7.o4`, `st.m7.o5`, `st.m9.o4`, `st.m10.o5`, `st.m20.o6`, `st.m22.o1`, `st.m23.o6` |
| 8 | Hypothesis testing | `st.m1.o3`, `st.m8.o1`, `st.m8.o2`, `st.m8.o3`, `st.m8.o4`, `st.m8.o5`, `st.m9.o1`, `st.m9.o2`, `st.m9.o3`, `st.m9.o4`, `st.m10.o1`, `st.m10.o2`, `st.m10.o3`, `st.m10.o4`, `st.m10.o5`, `st.m19.o5`, `st.m20.o6`, `st.m22.o3`, `st.m22.o6`, `st.m23.o3`, `st.m24.o4` |
| 9 | Simple and multiple linear regression | `st.m11.o1`, `st.m11.o2`, `st.m11.o3`, `st.m11.o4`, `st.m11.o5`, `st.m12.o1`, `st.m12.o2`, `st.m12.o3`, `st.m12.o4`, `st.m12.o5`, `st.m13.o1`, `st.m13.o2`, `st.m15.o1`, `st.m15.o3`, `st.m20.o1`, `st.m20.o2`, `st.m20.o3`, `st.m20.o5`, `st.m21.o2`, `st.m24.o2` |
| 10 | Correlation analysis | `st.m17.o1`, `st.m22.o2`, `st.m22.o4`, `st.m24.o1`, `st.m24.o6` |
| 11 | Analysis of variance | `st.m14.o1`, `st.m14.o2`, `st.m14.o3`, `st.m14.o5` |
| 12 | Design of experiments | `st.m15.o4`, `st.m19.o1` |
| 13 | Statistical process control | `st.m1.o5`, `st.m17.o2`, `st.m23.o5` |
| 14 | Reliability engineering | `st.m17.o3`, `st.m19.o4`, `st.m23.o6` |
| 15 | Statistical software | `st.m0.o2` |
| 16 | Communicating statistical results | `st.m0.o3`, `st.m2.o5`, `st.m7.o5`, `st.m11.o5` |
| optional 1 | Advanced regression | `st.m12.o5`, `st.m13.o1`, `st.m13.o4`, `st.m13.o5`, `st.m15.o1`, `st.m15.o2`, `st.m15.o3`, `st.m19.o6`, `st.m23.o2` |
| optional 2 | Advanced ANOVA and DOE | `st.m14.o4`, `st.m15.o4`, `st.m15.o5` |
| optional 3 | Advanced reliability | `st.m17.o3` |
| optional 4 | Monte Carlo simulation | `st.m3.o3`, `st.m17.o4`, `st.m16.o4`, `st.m18.o3` |
| optional 5 | Bayesian statistics | `st.m18.o1` |
| optional 6 | Nonparametric statistics | `st.m9.o5`, `st.m21.o2`, `st.m24.o4` |
| topic 1 | Introduction: descriptive statistics, population and sample | `st.m1.o1`, `st.m1.o4`, `st.m1.o5`, `st.m2.o1`, `st.m2.o2`, `st.m2.o3`, `st.m2.o4`, `st.m2.o5`, `st.m6.o1` |

Every outcome of this guide is met.

### STA2023 · Elementary Statistics

| Guide | What it asks | The book's outcomes that meet it |
|---|---|---|
| 1 | Visualise and summarise data | `st.m1.o1`, `st.m1.o4`, `st.m2.o1`, `st.m2.o2`, `st.m2.o3`, `st.m2.o4`, `st.m2.o5`, `st.m23.o5` |
| 2 | Basic probability | `st.m3.o1`, `st.m3.o2`, `st.m3.o3`, `st.m3.o4`, `st.m3.o5`, `st.m19.o2`, `st.m19.o3`, `st.m23.o4`, `st.m24.o3`, `st.m24.o5` |
| 3 | Random variables, sampling distributions, the CLT | `st.m1.o2`, `st.m4.o1`, `st.m4.o2`, `st.m4.o3`, `st.m4.o4`, `st.m4.o5`, `st.m5.o1`, `st.m5.o2`, `st.m5.o3`, `st.m5.o4`, `st.m6.o1`, `st.m6.o2`, `st.m6.o3`, `st.m6.o4`, `st.m6.o5`, `st.m7.o2`, `st.m16.o2`, `st.m20.o4`, `st.m21.o5`, `st.m22.o5` |
| 4 | Confidence intervals and hypothesis tests | `st.m1.o3`, `st.m7.o3`, `st.m7.o4`, `st.m7.o5`, `st.m8.o1`, `st.m8.o2`, `st.m8.o3`, `st.m8.o4`, `st.m8.o5`, `st.m9.o1`, `st.m9.o2`, `st.m9.o3`, `st.m9.o4`, `st.m10.o1`, `st.m10.o2`, `st.m10.o3`, `st.m10.o4`, `st.m10.o5`, `st.m20.o6`, `st.m22.o1`, `st.m22.o3`, `st.m22.o6`, `st.m23.o3`, `st.m23.o6` |
| 5 | Correlation and linear regression | `st.m11.o1`, `st.m11.o2`, `st.m11.o3`, `st.m11.o4`, `st.m11.o5`, `st.m13.o2`, `st.m15.o1`, `st.m15.o3`, `st.m20.o1`, `st.m20.o3`, `st.m20.o5`, `st.m21.o2`, `st.m22.o4`, `st.m24.o1`, `st.m24.o2`, `st.m24.o6` |
| optional 1 | A statistical package | `st.m0.o2` |
| optional 2 | A small project on real data | `st.m0.o3` |
| optional 3 | Chi-square tests or one-way ANOVA | `st.m8.o2`, `st.m14.o1`, `st.m14.o2`, `st.m14.o3`, `st.m14.o5`, `st.m19.o5`, `st.m24.o4` |
| topic 1 | Sampling and study design | `st.m6.o1`, `st.m15.o4`, `st.m19.o1`, `st.m22.o1`, `st.m22.o4` |
| optional topic 3 | Non-parametric alternatives | `st.m9.o5` |

Every outcome of this guide is met.

### STA3032 · Probability and Statistics for Engineers

| Guide | What it asks | The book's outcomes that meet it |
|---|---|---|
| 1 | Describe and summarise engineering data | `st.m1.o1`, `st.m1.o4`, `st.m1.o5`, `st.m2.o1`, `st.m2.o2`, `st.m2.o3`, `st.m2.o4`, `st.m2.o5`, `st.m6.o1` |
| 2 | Probability, conditional probability, Bayes' theorem | `st.m3.o1`, `st.m3.o2`, `st.m3.o3`, `st.m3.o4`, `st.m3.o5`, `st.m19.o2`, `st.m19.o3`, `st.m23.o4`, `st.m24.o3` |
| 3 | Discrete and continuous random variables, expectation and variance | `st.m1.o2`, `st.m4.o1`, `st.m4.o2`, `st.m4.o3`, `st.m4.o4`, `st.m4.o5`, `st.m5.o1`, `st.m5.o2`, `st.m5.o3`, `st.m5.o4`, `st.m16.o2`, `st.m16.o3`, `st.m20.o4`, `st.m21.o1`, `st.m21.o3`, `st.m21.o5`, `st.m22.o5`, `st.m23.o6`, `st.m24.o3`, `st.m24.o5` |
| 4 | The common distributions | `st.m1.o2`, `st.m4.o1`, `st.m4.o2`, `st.m4.o3`, `st.m4.o4`, `st.m4.o5`, `st.m5.o1`, `st.m5.o2`, `st.m5.o3`, `st.m5.o4`, `st.m16.o2`, `st.m16.o3`, `st.m20.o4`, `st.m21.o1`, `st.m21.o3`, `st.m21.o5`, `st.m22.o5`, `st.m23.o6`, `st.m24.o3`, `st.m24.o5` |
| 5 | Sampling distributions and the CLT | `st.m6.o2`, `st.m6.o3`, `st.m6.o4`, `st.m6.o5`, `st.m7.o2` |
| 6 | Confidence intervals | `st.m1.o3`, `st.m7.o1`, `st.m7.o3`, `st.m7.o4`, `st.m7.o5`, `st.m9.o4`, `st.m10.o5`, `st.m18.o2`, `st.m20.o6`, `st.m22.o1`, `st.m23.o6` |
| 7 | Hypothesis tests and the two errors | `st.m1.o3`, `st.m8.o1`, `st.m8.o2`, `st.m8.o3`, `st.m8.o4`, `st.m8.o5`, `st.m9.o1`, `st.m9.o2`, `st.m9.o3`, `st.m9.o4`, `st.m10.o1`, `st.m10.o2`, `st.m10.o3`, `st.m10.o4`, `st.m10.o5`, `st.m19.o5`, `st.m20.o6`, `st.m22.o3`, `st.m22.o6`, `st.m23.o3`, `st.m24.o4` |
| 8 | Fit a regression model and judge its adequacy | `st.m11.o1`, `st.m11.o2`, `st.m11.o3`, `st.m11.o4`, `st.m11.o5`, `st.m12.o1`, `st.m12.o5`, `st.m13.o1`, `st.m13.o2`, `st.m13.o3`, `st.m13.o4`, `st.m13.o5`, `st.m15.o2`, `st.m15.o3`, `st.m19.o6`, `st.m20.o1`, `st.m20.o2`, `st.m20.o3`, `st.m20.o5`, `st.m21.o2`, `st.m23.o2`, `st.m24.o2` |
| optional 1 | Multiple regression | `st.m12.o1`, `st.m12.o2`, `st.m12.o3`, `st.m12.o4`, `st.m12.o5`, `st.m15.o1` |
| optional 2 | Joint distributions, covariance and correlation | `st.m17.o1`, `st.m17.o4`, `st.m20.o5`, `st.m22.o2`, `st.m22.o4`, `st.m24.o1`, `st.m24.o6` |
| optional 3 | ANOVA for designed experiments | `st.m14.o1`, `st.m14.o2`, `st.m14.o3`, `st.m14.o4`, `st.m14.o5`, `st.m15.o4`, `st.m15.o5`, `st.m19.o1` |
| optional 4 | Statistical process control and reliability | `st.m1.o5`, `st.m17.o2`, `st.m17.o3`, `st.m19.o4`, `st.m23.o5`, `st.m23.o6` |
| optional 5 | Analysis with software | `st.m0.o2` |
| optional topic 6 | Nonparametric methods | `st.m9.o5`, `st.m21.o2`, `st.m24.o4` |

Every outcome of this guide is met.

### The book's own

Outcomes no guide asks for: `st.m0.o1`, `st.m16.o1`, `st.m18.o4`, `st.m21.o4`, `st.m21.o6`, `st.m23.o1`.

Part II's Module 15 (its pilot, written 2026-12-01) brings design of experiments (EGN3443 12 and optional 2; STA3032 optional 3) and advanced regression (EGN3443 optional 1). Still thin, and taught in Part II's Modules 16-18 when they are written (in development): statistical process control and reliability (EGN3443 13, 14; STA3032 optional 4; Module 17), joint distributions (EGN3443 4; Module 17). Module 18 (written 2026-12-31) brings maximum likelihood (6), Monte Carlo simulation (optional 4) and Bayesian statistics (optional 5); its bootstrap is the book's own.
