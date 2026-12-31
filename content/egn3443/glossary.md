---
title: Glossary
---

The book's key terms. Each term is a heading; an "Also:" line gives the other ways the lessons write it; then the
definition, in one or two sentences a first-year engineering student can use. A term is underlined the first time a page
uses it: point at it to read its meaning.

## Alternative hypothesis
Also: alternative hypotheses, H1
The claim a test looks for evidence of, such as "the mean strength is above 50 MPa". A test accepts the claim only when the evidence is strong enough to reject the null hypothesis.

Example: For a machine set to 25.000 mm, the alternative hypothesis is that the mean is no longer 25.000 mm.

Picture: term-alpha-beta-power; says At the critical value 1.645, the null curve shows Type I error on the right and the alternative curve shows Type II error on the left and power on the right.; credit Drawn by a program from calculated values

## Analysis of variance
Also: ANOVA
A method that splits the variation in the data into parts and compares them with an F-test. Most often it tests whether the means of three or more groups differ, by comparing the variation between the groups with the variation within them. In regression it compares what the model explains with what is left over.

Example: To compare the mean life of four battery brands, 10 batteries each, an analysis of variance uses one F test with 3 and 36 degrees of freedom instead of six t-tests.

Picture: term-anova-spread; says Brackets compare the range of eight observations in group A with the distance between the lowest and highest group means, and a dashed line marks the overall mean.; credit Drawn by a program from calculated values

## Bimodal
A distribution with two peaks, often a sign that the data come from two different sources mixed together.

Example: Shaft diameters from two machines with different settings can be bimodal, with one peak at 24.96 mm and one at 25.04 mm.

Picture: term-histogram-shapes; says Three histograms show a long right tail, a symmetric peak, and two distinct peaks.; credit Drawn by a program from calculated values

## Box plot
Also: box plots, boxplot, boxplots
A picture of the five-number summary: a box from the first to the third quartile with a line at the median, whiskers to the data within 1.5 IQR, and points beyond them as outliers.

Example: Three box plots side by side show at a glance which of three machines has the widest spread.

Picture: term-box-plot-parts; says The box spans 15 to 21 with a median of 18, whiskers at 12 and 23, and one outlier at 34.; credit Drawn by a program from calculated values

## Central limit theorem
The rule that the sampling distribution of the sample mean is close to normal for a large enough sample, whatever the shape of the population (as long as its variance is finite), with standard error σ/√n for independent values.

Example: Single service times at a counter are skewed, but by the central limit theorem the mean of 100 independent times is usually close to normal.

Picture: term-central-limit; says As sample size increases from 5 to 30, the means of exponential observations cluster more tightly around 1 and form a nearly bell-shaped distribution.; credit Drawn by a program from calculated values

## Chi-square test
Also: chi-square tests, chi-squared test
A test that compares counts with the counts expected: goodness of fit to stated proportions, or independence in a table of counts. (Another chi-square test, on normal measurements, tests one variance.)

Example: To see whether the choice of lunch depends on the shift, a chi-square test compares the number of each meal sold on each shift with the numbers expected if the shift made no difference.

## Coefficient of determination
Also: R², R-squared
The share of the variation in the response that a regression explains, from 0 (none) to 1 (all of it).

Example: If a line for the sag of a cable against temperature has R² = 0.81, temperature explains 81 % of the variation in the sag.

Picture: term-regression-bands; says A rising least-squares line with R² = 0.953 runs through 15 points, with one vertical residual and a 95% confidence band inside a wider 95% prediction band.; credit Drawn by a program from calculated values

## Coefficient of variation
Also: CV
The standard deviation divided by the mean, often as a percent: spread compared with size, so two scales can be compared.

Example: A standard deviation of 5 mm is a coefficient of variation of 5 % for a 100 mm bolt, but only 0.05 % for a 10 m beam.

## Confidence interval
Also: confidence intervals
An interval calculated from a sample by a method that gives intervals containing the true value in a stated share of repeated samples, such as 95 %.

Example: From 16 housings, the 95 % confidence interval for the day's mean bore is 24.9997 to 25.0083 mm.

Picture: term-confidence-intervals-20; says Nineteen of twenty 95% confidence intervals contain the true mean of 50, and the dashed interval falls entirely below it.; credit Drawn by a program from calculated values

## Confidence level
Also: confidence levels
The share of samples whose interval would contain the true value, such as 95 %: 1 − α.

Example: With a confidence level of 90 %, about 90 of every 100 intervals made from repeated samples contain the true mean, and about 10 miss it.

Picture: term-confidence-intervals-20; says Nineteen of twenty 95% confidence intervals contain the true mean of 50, and the dashed interval falls entirely below it.; credit Drawn by a program from calculated values

## Continuous distribution
Also: continuous distributions, continuous random variable, continuous random variables
A model for a quantity that can take any value in a range, such as a length or a time; probabilities are areas under its density.

Example: The length of a cut pipe has a continuous distribution, because it can be 2.001 m, 2.0013 m or any value between; the number of pipes cut in a day does not.

Picture: term-density-and-cumulative; says A dashed line at z = 1 connects the shaded area of 0.841 under the normal density to the point (1, 0.841) on the cumulative curve.; credit Drawn by a program from calculated values

## Correlation
Also: correlation coefficient, Pearson correlation
A number from −1 to 1 that says how closely two measurements follow a straight line together; it does not say that one causes the other.

Example: The length and the weight of bars cut from the same steel rod have a correlation close to 1, because longer bars weigh more in nearly the same proportion.

Picture: term-correlation-panels; says Four sets of 40 points show correlations of 0.95, 0.50, 0.00, and −0.90 in reading order.; credit Drawn by a program from calculated values

## Critical value
Also: critical values
The value of z, t or another distribution that cuts off a chosen tail area. In a test it marks the edge of the rejection region for α; in a confidence interval it multiplies the standard error.

Example: For a two-sided z-test at α = 0.05 the critical values are −1.960 and 1.960, so z = 2.3 is in the rejection region; a 95 % z interval uses the same 1.960.

Picture: term-alpha-beta-power; says At the critical value 1.645, the null curve shows Type I error on the right and the alternative curve shows Type II error on the left and power on the right.; credit Drawn by a program from calculated values

## Cumulative distribution function
Also: CDF
The probability that a random variable is at most x, P(X ≤ x), for every x.

Example: For one roll of a fair die, the cumulative distribution function at 4 is P(X ≤ 4) = 4/6 = 0.667.

Picture: term-density-and-cumulative; says A dashed line at z = 1 connects the shaded area of 0.841 under the normal density to the point (1, 0.841) on the cumulative curve.; credit Drawn by a program from calculated values

## Degrees of freedom
Also: df
The number of values free to vary once the estimates in a statistic are fixed, such as n − 1 for a sample variance; it picks which t, χ² or F distribution to use.

Example: The sample variance of 12 rod lengths has 11 degrees of freedom: the distances from the mean add to zero, so 11 of them fix the last one.

Picture: term-t-and-normal; says The t curve with 2 degrees of freedom has a lower peak and heavier tails than the t curve with 10 degrees of freedom and the standard normal curve.; credit Drawn by a program from calculated values

## Discrete distribution
Also: discrete distributions, discrete random variable, discrete random variables
A model for a count, such as defects in a batch, that gives the probability of each value.

Example: The number of rainy days next weekend can be 0, 1 or 2; the probabilities 0.5, 0.3 and 0.2 make a valid discrete distribution, because none is negative and they add to 1.

Picture: term-binomial-and-poisson; says On the same probability scale, the binomial bars peak at 3 and the Poisson bars peak equally at 2 and 3.; credit Drawn by a program from calculated values

## Effect size
How big a difference is, apart from whether it is statistically significant: the difference in means itself, or Cohen's d (the difference divided by the standard deviation).

Example: If a new nozzle cuts the mean cycle time from 60 to 57 seconds, the effect size is 3 seconds, whether p is 0.04 or 0.0001.

## Expected value
Also: expected values
The long-run average of a random variable, the population mean. For a discrete variable, multiply each value by its probability and add; for a continuous one, integrate x times the density.

Example: A raffle ticket that wins $100 with probability 0.02, and nothing otherwise, has an expected value of $2, although no ticket pays $2.

## Exponential distribution
The continuous distribution of the time between events of a Poisson process (independent events at a constant average rate λ), with mean 1/λ; it has no memory.

Example: If power cuts come at random and independently, at a steady average of one in 50 days, the wait for the next one follows an exponential distribution, and it is 10 days or less with probability 0.181.

## F-test
Also: F test, F statistic
A test that compares two variances (or, in ANOVA and regression, two mean squares) by their ratio.

Example: If 16 shafts from one lathe have a variance of 0.0009 mm² and 16 from another have 0.0003 mm², an F-test compares them with F = 3.0 on 15 and 15 degrees of freedom.

Picture: term-anova-spread; says Brackets compare the range of eight observations in group A with the distance between the lowest and highest group means, and a dashed line marks the overall mean.; credit Drawn by a program from calculated values

## Factorial design
Also: factorial designs, factorial experiment
An experiment that runs every combination of the levels of two or more factors, so their interactions can be seen.

Example: Two temperatures, two pressures and two times make a factorial design of 2 × 2 × 2 = 8 combinations.

Picture: term-interaction-lines; says As factor A goes from low to high, the two levels of factor B give parallel lines without interaction and crossing lines with interaction.; credit Drawn by a program from calculated values

## Histogram
Also: histograms
A bar chart of how many values fall in each of a row of equal bins: the shape of the data.

Example: A histogram of 20 cycle times, with a bar for every 2 seconds, shows that most cycles take between 42 and 46 seconds.

Picture: term-histogram-shapes; says Three histograms show a long right tail, a symmetric peak, and two distinct peaks.; credit Drawn by a program from calculated values

## Hypothesis test
Also: hypothesis tests, hypothesis testing, significance test
A rule for deciding, from a sample, whether the data are strong enough evidence against a null hypothesis.

Example: To check whether a machine is still centered on 25.000 mm, an engineer measures 16 parts and does a hypothesis test on their mean.

Picture: term-p-value-area; says Under the null hypothesis, the shaded area to the right of z = 1.8 gives a one-sided p-value of 0.036.; credit Drawn by a program from calculated values

## Independent events
Two events where knowing one happened does not change the probability of the other: P(A and B) = P(A)·P(B).

Example: Two tosses of a fair coin are independent events, so the chance of two heads is 0.5 × 0.5 = 0.25.

## Interquartile range
Also: IQR
The spread of the middle half of the data: the third quartile minus the first.

Example: If the first quartile is 80 mm and the third is 90 mm, the interquartile range is 10 mm.

Picture: term-box-plot-parts; says The box spans 15 to 21 with a median of 18, whiskers at 12 and 23, and one outlier at 34.; credit Drawn by a program from calculated values

## Kurtosis
How heavy the tails of a distribution are compared with a normal distribution.

Example: Travel times on a road that is now and then blocked by a crash have a high kurtosis: more trips are far from the mean than a normal distribution would give.

## Least squares
Also: least-squares, ordinary least squares, OLS
The way regression chooses its line: the one that makes the sum of the squared residuals as small as possible.

Example: For the same five points, one line has squared misses that add to 2.00 and another has 1.10; least squares chooses the line with the smallest possible sum.

Picture: term-regression-bands; says A rising least-squares line with R² = 0.953 runs through 15 points, with one vertical residual and a 95% confidence band inside a wider 95% prediction band.; credit Drawn by a program from calculated values

## Level of significance
Also: significance level
The probability of a Type I error that a test allows, often 0.05; reject the null hypothesis when the p-value is below it.

Example: With a level of significance of 0.05, a p-value of 0.0639 is not small enough to reject the null hypothesis.

Picture: term-alpha-beta-power; says At the critical value 1.645, the null curve shows Type I error on the right and the alternative curve shows Type II error on the left and power on the right.; credit Drawn by a program from calculated values

## Margin of error
The half-width of a confidence interval: how far the estimate may be from the true value at the stated confidence.

Example: If the mean travel time is 48 minutes and the confidence interval is 45 to 51 minutes, the margin of error is 3 minutes.

Picture: term-confidence-intervals-20; says Nineteen of twenty 95% confidence intervals contain the true mean of 50, and the dashed interval falls entirely below it.; credit Drawn by a program from calculated values

## Sample mean
Also: sample means, arithmetic mean, average
The sum of the values divided by how many there are; the balance point of the data.

Example: Five cars stayed 40, 55, 60, 70 and 75 minutes in a parking garage; their sample mean is 300 / 5 = 60 minutes.

Picture: term-mean-median-mode-skew; says On a right-skewed lognormal curve the mode is 0.70, the median is 1.00, and the mean is 1.20.; credit Drawn by a program from calculated values

## Median
Also: medians
The middle value when the data are in order (the average of the two middle values for an even count); at least half the data are at or below it, and at least half are at or above it.

Example: For repair times of 2, 3, 3, 4 and 28 hours the median is 3 hours, while the mean is 8 hours.

Picture: term-box-plot-parts; says The box spans 15 to 21 with a median of 18, whiskers at 12 and 23, and one outlier at 34.; credit Drawn by a program from calculated values

## Mode
The value, or the bin, that occurs most often.

Example: If a shift records 14 scratches, 6 dents and 3 cracks, the mode of the defect types is "scratch".

Picture: term-mean-median-mode-skew; says On a right-skewed lognormal curve the mode is 0.70, the median is 1.00, and the mean is 1.20.; credit Drawn by a program from calculated values

## Multiple regression
Also: multiple linear regression
A regression with two or more predictors, each with its own coefficient.

Example: A model that predicts the noise of a fan from its speed and its blade angle, each with its own coefficient, is a multiple regression.

## Nonparametric test
Also: nonparametric tests, nonparametric
A test that does not assume that the population follows a named family of distributions, such as the normal. It usually works with ranks or signs (Mann–Whitney, Wilcoxon, Kruskal–Wallis).

Example: To compare the skewed repair costs of 7 pumps with those of 9 others, a nonparametric test such as Mann–Whitney ranks all 16 costs and works with the ranks.

## Normal distribution
Also: normal distributions, Gaussian distribution, bell curve
The symmetric, bell-shaped continuous distribution set by its mean μ and standard deviation σ; about 95 % of its values lie within 2σ of μ.

Example: Fill volumes with a mean of 500 mL and a standard deviation of 4 mL follow a normal distribution, so about 95 % of the bottles hold 492 to 508 mL.

Picture: term-normal-rule; says The shaded normal curve contains about 68%, 95%, and 99.7% of its area within one, two, and three standard deviations of the mean, respectively.; credit Drawn by a program from calculated values

## Null hypothesis
Also: null hypotheses, H0
The claim of no effect or no difference that a test assumes and tries to find evidence against.

Example: For a machine set to 25.000 mm, the null hypothesis is that the mean is still 25.000 mm.

Picture: term-p-value-area; says Under the null hypothesis, the shaded area to the right of z = 1.8 gives a one-sided p-value of 0.036.; credit Drawn by a program from calculated values

## Outlier
Also: outliers
A value far from the rest of the data, often taken as one beyond 1.5 IQR outside the quartiles. Check it before you remove it.

Example: Among wheel nuts tightened to about 120 N·m, one at 104.5 N·m is an outlier, and someone should look at that wheel.

Picture: term-box-plot-parts; says The box spans 15 to 21 with a median of 18, whiskers at 12 and 23, and one outlier at 34.; credit Drawn by a program from calculated values

## p-value
Also: p-values, p value, p values
The probability, if the null hypothesis were true, of a result at least as extreme as the one observed. A small p-value says the data would be unusual if the null hypothesis were true.

Example: A p-value of 0.0639 means that, if the machine were on target, a result at least this far off would still come up about 6 times in 100.

Picture: term-p-value-area; says Under the null hypothesis, the shaded area to the right of z = 1.8 gives a one-sided p-value of 0.036.; credit Drawn by a program from calculated values

## Paired samples
Also: paired data, paired t-test, paired t test
Two samples in which each value of one belongs with one value of the other: the same unit measured twice, two matched units, or a natural pair. Analyze the differences, not two separate samples.

Example: Twelve filters weighed before and after use give paired samples, so the test looks at the 12 differences in mass.

## Parameter
Also: parameters
A number that describes a whole population, such as μ or σ; it is estimated from a sample by a statistic.

Example: The mean strength of all the concrete in a deck, μ, is a parameter: nobody can test every cubic meter, so it is estimated.

Picture: term-confidence-intervals-20; says Nineteen of twenty 95% confidence intervals contain the true mean of 50, and the dashed interval falls entirely below it.; credit Drawn by a program from calculated values

## Percentile
Also: percentiles, quantile, quantiles
The value below which a stated share of the data lie: the 90th percentile has 90 % of the data below it.

Example: If the 95th percentile of the response times is 1.8 seconds, 95 of every 100 requests are answered faster than that.

Picture: term-box-plot-parts; says The box spans 15 to 21 with a median of 18, whiskers at 12 and 23, and one outlier at 34.; credit Drawn by a program from calculated values

## Poisson distribution
The discrete distribution of the number of events in a fixed interval when they happen independently at a steady rate. Its mean and its variance are both λ, the average number in that interval (the rate times the length of the interval).

Example: Calls to a help desk that come at random, 3 an hour on average, follow a Poisson distribution; an hour with no call has probability 0.0498.

Picture: term-binomial-and-poisson; says On the same probability scale, the binomial bars peak at 3 and the Poisson bars peak equally at 2 and 3.; credit Drawn by a program from calculated values

## Binomial distribution
The discrete distribution of the number of successes in n independent trials, each with the same probability p.

Example: The number of faulty chips among 20, when each has a 5 % chance of being faulty, follows a binomial distribution with a mean of 1.

Picture: term-binomial-and-poisson; says On the same probability scale, the binomial bars peak at 3 and the Poisson bars peak equally at 2 and 3.; credit Drawn by a program from calculated values

## Population
Also: populations
Every unit the question is about, such as every bolt a machine will make; usually too many to measure, so a sample is taken.

Example: To judge a shipment of 10,000 bolts, the population is all 10,000, not only the ones that were tested.

## Power of a test
Also: statistical power
The probability that a test rejects a false null hypothesis: 1 − β. It grows with the sample size and the size of the effect.

Example: If the power of a test is 0.80 for a shift of 5 kPa, the test would find a true shift of that size in about 80 of every 100 repeated studies.

Picture: term-alpha-beta-power; says At the critical value 1.645, the null curve shows Type I error on the right and the alternative curve shows Type II error on the left and power on the right.; credit Drawn by a program from calculated values

## Prediction interval
Also: prediction intervals
A range that will contain one new observation with a stated probability; wider than the confidence interval for the mean.

Example: For one new pump at 50 % load, a line may give a 95 % prediction interval of 35 to 45 kW, while the confidence interval for the mean of such pumps is only 39 to 41 kW.

Picture: term-regression-bands; says A rising least-squares line with R² = 0.953 runs through 15 points, with one vertical residual and a 95% confidence band inside a wider 95% prediction band.; credit Drawn by a program from calculated values

## Probability density function
Also: density function
The curve of a continuous distribution; the probability of a range is the area under it.

Example: If a drying time is equally likely anywhere from 0 to 5 hours, its probability density function is flat at 0.2 per hour, and the area over the first 2 hours is 0.4.

Picture: term-density-and-cumulative; says A dashed line at z = 1 connects the shaded area of 0.841 under the normal density to the point (1, 0.841) on the cumulative curve.; credit Drawn by a program from calculated values

## Random variable
Also: random variables
A quantity whose value is set by chance, such as the number of defects or a lifetime.

Example: The number of faulty chips in a sample of 20 is a random variable: it can be 0, 1, 2 and so on, and chance decides which.

## Regression
Also: linear regression, simple linear regression, regression line
A model that predicts a response from one or more predictors. A linear regression is usually fitted by least squares, and a logistic regression by maximum likelihood.

Example: A regression of a spring's length on its load gives length = 60 + 0.25 × load, in mm and N, so the predicted length at 20 N is 65 mm.

Picture: term-regression-bands; says A rising least-squares line with R² = 0.953 runs through 15 points, with one vertical residual and a 95% confidence band inside a wider 95% prediction band.; credit Drawn by a program from calculated values

## Residual
Also: residuals
An observed value minus the value the model predicts for it. Their pattern shows whether the model fits.

Example: A line predicts that a fan draws 18.2 kW, and it is measured at 17.5 kW, so the residual is 17.5 − 18.2 = −0.7 kW.

Picture: term-regression-bands; says A rising least-squares line with R² = 0.953 runs through 15 points, with one vertical residual and a 95% confidence band inside a wider 95% prediction band.; credit Drawn by a program from calculated values

## Sample
Also: samples
The units actually measured, chosen from the population; a statistic from it estimates the population's parameter.

Example: Twenty cylinders cast while a bridge deck is poured are a sample of the concrete in the whole deck.

## Sampling distribution
Also: sampling distributions
The distribution of a statistic, such as the sample mean, over all the samples that could be taken.

Example: Weigh 5 apples from a large crate and write down their mean; the means of all the samples of 5 that you could take form the sampling distribution of the mean.

Picture: term-central-limit; says As sample size increases from 5 to 30, the means of exponential observations cluster more tightly around 1 and form a nearly bell-shaped distribution.; credit Drawn by a program from calculated values

## Skewness
Also: skew, skewed
How lopsided a distribution is; it is named by its long tail (right-skewed has the long tail to the right).

Example: Repair times usually have positive skewness: most repairs are quick, and a few take very long.

Picture: term-histogram-shapes; says Three histograms show a long right tail, a symmetric peak, and two distinct peaks.; credit Drawn by a program from calculated values

## Standard deviation
Also: standard deviations, sample standard deviation, SD
The typical distance of the values from their mean, in the data's own units: the square root of the variance.

Example: Slumps of 75, 80, 85, 90 and 95 mm have a mean of 85 mm and a standard deviation of 7.91 mm.

Picture: term-normal-rule; says The shaded normal curve contains about 68%, 95%, and 99.7% of its area within one, two, and three standard deviations of the mean, respectively.; credit Drawn by a program from calculated values

## Standard error
Also: standard errors, SE
The standard deviation of a statistic over repeated samples, such as σ/√n for the mean of n independent values: how much the estimate wobbles.

Example: If single temperature readings have σ = 6 °C, the mean of 36 independent readings has a standard error of 6/√36 = 1 °C.

Picture: term-central-limit; says As sample size increases from 5 to 30, the means of exponential observations cluster more tightly around 1 and form a nearly bell-shaped distribution.; credit Drawn by a program from calculated values

## Statistic
Also: sample statistic
A number calculated from a sample, such as x̄ or s, used to estimate a population parameter.

Example: The mean of 20 tested cylinders, x̄ = 32.3 MPa, is a statistic; another 20 cylinders would give a slightly different one.

## t-distribution
Also: t distribution, Student's t
The bell-shaped distribution, wider than the normal, used when σ is estimated by s; its shape depends on the degrees of freedom.

Example: A 95 % interval from 7 readings and their own s uses the t-distribution with 6 degrees of freedom: its critical value is 2.447, not the normal curve's 1.960.

Picture: term-t-and-normal; says The t curve with 2 degrees of freedom has a lower peak and heavier tails than the t curve with 10 degrees of freedom and the standard normal curve.; credit Drawn by a program from calculated values

## t-test
Also: t-tests, t test, t tests
A test that measures how far an estimate, such as a mean, a difference of means or a regression slope, is from its value under the null hypothesis, in standard errors. It uses the t-distribution because σ is estimated from the data.

Example: To compare the mean life of 8 belts from one maker with 8 from another, when σ is not known, an engineer uses a two-sample t-test.

## Test statistic
Also: test statistics
The number a test calculates from the sample (z, t, χ², F) and compares with its distribution.

Example: A mean 0.004 mm above target with a standard error of 0.002 mm gives a test statistic of t = 2.00.

Picture: term-p-value-area; says Under the null hypothesis, the shaded area to the right of z = 1.8 gives a one-sided p-value of 0.036.; credit Drawn by a program from calculated values

## Type I error
Also: Type I errors
Rejecting a null hypothesis that is true: a false alarm. Its probability is α, the level you chose (close to α when the test uses an approximation).

Example: A water filter works as it should, but a test says that it does not, and the crew replaces it for nothing: that is a Type I error.

Picture: term-alpha-beta-power; says At the critical value 1.645, the null curve shows Type I error on the right and the alternative curve shows Type II error on the left and power on the right.; credit Drawn by a program from calculated values

## Type II error
Also: Type II errors
Failing to reject a null hypothesis that is false: a missed effect. Its probability is β.

Example: A batch of bricks is too weak, but the test does not show it, and the bricks go to the building site: that is a Type II error.

Picture: term-alpha-beta-power; says At the critical value 1.645, the null curve shows Type I error on the right and the alternative curve shows Type II error on the left and power on the right.; credit Drawn by a program from calculated values

## Uniform distribution
A distribution that is flat over a range: intervals of the same length inside the range have the same probability.

Example: A leak that is equally likely anywhere along a 6 m pipe has a uniform distribution, so the chance that it is in the first 1.5 m is 0.25.

## Variance
Also: variances, sample variance
The average squared distance of the values from their mean (dividing by n − 1 for a sample): the square of the standard deviation.

Example: Slumps of 75, 80, 85, 90 and 95 mm have a variance of 62.5 mm²; its square root, 7.91 mm, is the standard deviation.

## Weibull distribution
The flexible continuous distribution of lifetimes and strengths, set by a shape β and a scale η; used in reliability.

Example: If the life of a saw blade follows a Weibull distribution with β = 2.5 and η = 40 hours, 63.2 % of the blades are worn out by 40 hours.

## z-score
Also: z-scores, z score, standardized value
How many standard deviations a value is from the mean: (x − μ)/σ.

Example: When the mean is 500 mL and the standard deviation is 4 mL, a bottle with 492 mL has a z-score of −2.

Picture: term-normal-rule; says The shaded normal curve contains about 68%, 95%, and 99.7% of its area within one, two, and three standard deviations of the mean, respectively.; credit Drawn by a program from calculated values

## Econometrics
Regression and the other methods of statistics applied to economic data, which are usually observational rather than from experiments.

Example: Using the wages and years of schooling of 5,000 workers to estimate how much pay goes up with a year of school is econometrics.

## Price elasticity of demand
Also: elasticity, elasticities, price elasticity
The percentage change in the quantity bought for a 1 % change in price; the slope of a log–log regression of quantity on price. Below −1 is elastic, between −1 and 0 inelastic.

Example: If a 1 % higher bus fare loses 0.3 % of the passengers, the price elasticity of demand is −0.3, which is inelastic.

## Omitted-variable bias
Also: omitted variable, omitted variables
The bias in a regression slope when a variable that affects y and moves with x is left out of the model, so x gets the credit for it.

Example: A regression of house price on the number of bathrooms alone has omitted-variable bias: bigger houses have more bathrooms, so the bathrooms get the credit for size.

## Time series
A quantity measured at regular times (monthly sales, yearly rainfall), usually made of a trend, a seasonal pattern and noise.

Example: The number of passengers at an airport in each month from 2015 to 2024 is a time series with 120 values.

## Seasonality
Also: seasonal pattern, seasonal index
A pattern in a time series that repeats every year, such as more heating in winter.

Example: A swimming pool that sells twice as many tickets every July as every April shows seasonality.

## Moving average
Also: moving averages
The average of the last k values of a time series, recalculated each period; it smooths out noise and, with k a full year, the season.

Example: For weekly sales of 90, 110, 100 and 120, the four-week moving average is 105.

## Exponential smoothing
A forecast whose level is a weighted average of the newest value and the previous level, Lₜ = α yₜ + (1 − α) Lₜ₋₁.

Example: With α = 0.5, an old level of 100 and a new value of 150, exponential smoothing gives the new level 0.5 × 150 + 0.5 × 100 = 125.

## Price index
Also: consumer price index, CPI
The cost of a fixed basket of goods and services relative to a base period set to 100; its percentage change is inflation.

Example: If a basket of goods cost $400 in the base year and costs $460 now, the price index is 115.

## Inflation
Also: inflation rate
The percentage rise in a price index over a period, usually a year.

Example: If a price index goes from 115.0 to 118.0 in a year, inflation is 3.0 / 115.0 = 2.6 %.

## Taylor rule
A description of a central bank's policy rate as a linear function of inflation and the output gap, i = 1 + 1.5π + 0.5y in Taylor's 1993 form.

Example: With inflation at 3 % and output 1 % below its potential, the Taylor rule gives 1 + 1.5 × 3 − 0.5 × 1 = 5.0 %.

## Output gap
How far an economy's output is above or below its sustainable (potential) level, as a percentage of potential output.

Example: If an economy could produce $500 billion a year without strain and produces $490 billion, its output gap is −2 %.

## Value at Risk
Also: VaR
The loss that will not be exceeded with a stated probability over a stated time; the lower quantile of the change in value, read as a loss.

Example: A one-day 99 % Value at Risk of $2 million means that a loss larger than $2 million is expected on about one day in 100.

## Expected shortfall
The average loss on the bad days beyond the Value at Risk.

Example: If the five days worse than the Value at Risk lost 3, 3, 4, 5 and 10 million dollars, the expected shortfall is estimated as their mean, $5 million.

## Diversification
Lowering a portfolio's risk by holding assets that do not always move together, so some of their ups and downs cancel.

Example: A farmer who grows wheat, apples and potatoes uses diversification: a year that is bad for one crop is often not bad for all three.

## Beta (finance)
Also: CAPM beta, market beta
The slope of the regression of an asset's excess return on the market's: how much it moves when the market moves 1 %.

Example: A stock with a beta of 0.5 is expected to fall by about 2 % from market movement when the market's excess return is −4 %.

## Capital asset pricing model
Also: CAPM
The model in which an asset's expected excess return is its beta times the market's expected excess return.

Example: If the market's expected excess return is 6 % a year, the capital asset pricing model gives a stock with a beta of 1.5 an expected excess return of 9 %.

## Conversion rate
Also: conversion rates
The share of visitors or customers who take the action wanted, such as buying.

Example: If 45 of 1,500 visitors to a web shop buy something, the conversion rate is 3 %.

## A/B test
Also: A/B tests, A/B testing
An experiment that decides at random which of two versions (A or B) each customer sees, and compares an outcome between the two groups, often with a test of two proportions.

Example: In an A/B test, half of an app's users, chosen at random, see a green button and half see a blue one, and the shares that press it are compared.

## Clinical trial
Also: clinical trials, randomized trial
A planned study that gives people a treatment and measures what it does to their health. In a randomized trial, chance decides who gets the treatment and who is in the control group.

Example: In a clinical trial of a migraine tablet, 300 patients are put into two groups of 150 at random, and one group gets a placebo.

## Randomization
Also: randomized
Assigning units to groups by chance, so the groups differ only by chance in everything except the treatment.

Example: With randomization, a computer's random numbers decide which of two dressings each patient gets, and the nurse has no say in it.

## Blinding
Also: double-blind, single-blind
Keeping patients (and in a double-blind trial their doctors and assessors) from knowing which treatment each patient gets.

Example: With blinding, the doctor who measures how well the skin has healed does not know which cream the patient used.

## Placebo
A dummy treatment given to a control group, so that the comparison is not distorted by expectations.

Example: A tablet with the same look and taste as the medicine, but with no active substance, is a placebo.

## Number needed to treat
Also: NNT
The number of patients who must be treated for one more to benefit: 1 divided by the absolute risk difference.

Example: If a drug lowers the risk of a heart attack from 5 % to 4 %, the number needed to treat is 1 / 0.01 = 100.

## Prevalence
The share of a population that has a condition at a given time.

Example: If 90 of 1,500 students have asthma today, the prevalence is 6 %.

## Incidence
The share of people free of a condition who develop it over a stated period.

Example: If 20 of 800 healthy workers develop a skin rash during a year, the incidence is 2.5 % a year.

## Relative risk
Also: risk ratio
The risk of a disease among the exposed divided by the risk among the unexposed.

Example: If 9 % of night workers and 5 % of day workers develop an ulcer, the relative risk for night work is 1.8.

## Odds ratio
Also: odds ratios
The odds of disease among the exposed divided by the odds among the unexposed, (a·d)/(b·c) in a 2 × 2 table; close to the relative risk for a rare disease.

Example: If 20 of 100 exposed people and 10 of 100 others fall ill, the odds ratio is (20 × 90) / (80 × 10) = 2.25, while the relative risk is 2.

## Cohort study
Also: cohort studies, cohort
An observational study that follows exposed and unexposed people forward in time and counts who develops the disease.

Example: A cohort study follows 2,000 welders and 2,000 office workers for 15 years, and counts who develops lung disease.

## Case-control study
Also: case-control studies
An observational study that compares the past exposure of people with a disease (cases) and similar people without it (controls).

Example: A case-control study asks 100 people with a rare eye disease and 200 without it whether they ever worked with a laser.

## Confounder
Also: confounding, confounders
A third variable that affects the outcome and goes together with the exposure, but is not a result of it. It can make an association look stronger or weaker than it is.

Example: Children with bigger feet read better; age is a confounder, because older children have bigger feet and have had more years of reading.

Picture: term-simpsons-paradox; says Each group of ten points slopes upward, while the dashed line fitted to all thirty points slopes downward.; credit Drawn by a program from calculated values

## Sensitivity
The share of people with a condition whom a test correctly flags as positive.

Example: If a test is positive for 45 of 50 patients who have the infection, its sensitivity is 90 %.

Picture: term-confusion-matrix; says The table shows 80 true positives, 20 false negatives, 30 false positives, and 170 true negatives, yielding sensitivity of 0.80, specificity of 0.85, and precision of 0.73.; credit Drawn by a program from calculated values

## Specificity
The share of people without a condition whom a test correctly clears as negative.

Example: If a test is negative for 190 of 200 people who do not have the infection, its specificity is 95 %.

Picture: term-confusion-matrix; says The table shows 80 true positives, 20 false negatives, 30 false positives, and 170 true negatives, yielding sensitivity of 0.80, specificity of 0.85, and precision of 0.73.; credit Drawn by a program from calculated values

## Positive predictive value
Also: PPV, predictive value
The probability that a person with a positive test has the condition; it depends on the prevalence (Bayes' rule).

Example: If 60 people test positive and 45 of them have the infection, the positive predictive value is 45 / 60 = 75 %.

Picture: term-confusion-matrix; says The table shows 80 true positives, 20 false negatives, 30 false positives, and 170 true negatives, yielding sensitivity of 0.80, specificity of 0.85, and precision of 0.73.; credit Drawn by a program from calculated values

## ROC curve
Also: ROC, area under the ROC curve, AUC
A plot of sensitivity against 1 − specificity for every cut-off of a test; the area under it measures how well the test separates the groups.

Example: A cut-off that finds 80 % of the sick people and flags 10 % of the healthy ones is the point (0.10, 0.80) on the ROC curve.

## Survival function
Also: survival curve
S(t) = P(T > t), the share still free of the event at time t.

Example: If 80 % of the pacemaker batteries still work after 5 years, the survival function there is S(5) = 0.80.

Picture: term-survival-curves; says The estimated surviving share reaches zero for B at month 20 and remains at 0.40 for A at month 24, with ticks showing censoring.; credit Drawn by a program from calculated values

## Hazard
Also: hazard rate
The rate at which the event happens at time t among those who have not yet had it.

Example: The hazard of a tire rises with use: among tires still on the road, the worn ones fail at a higher rate than the new ones.

## Censoring
Also: censored
Knowing only part of a value: that a time to an event is longer than the follow-up (the study ended or the subject left first), or, for a value below a detection limit, only that it is smaller.

Example: A patient who moves away after 14 months without a relapse has a time of 14+ months; this is censoring, because the time to relapse is only known to be longer.

Picture: term-survival-curves; says The estimated surviving share reaches zero for B at month 20 and remains at 0.40 for A at month 24, with ticks showing censoring.; credit Drawn by a program from calculated values

## Kaplan–Meier estimate
Also: Kaplan–Meier, Kaplan-Meier
The step-shaped estimate of a survival function from data with censoring, multiplying (1 − events/at risk) at each event time.

Example: If 1 of 5 patients at risk relapses at the first event, the Kaplan–Meier estimate drops from 1 to 0.80; if 1 of the remaining 4 relapses next, it drops to 0.60.

Picture: term-survival-curves; says The estimated surviving share reaches zero for B at month 20 and remains at 0.40 for A at month 24, with ticks showing censoring.; credit Drawn by a program from calculated values

## Hardy–Weinberg equilibrium
Also: Hardy–Weinberg, Hardy-Weinberg
The genotype proportions p², 2pq and q² expected for a gene with allele frequencies p and q in a randomly mating population.

Example: If the frequency of allele A is 0.7, Hardy–Weinberg equilibrium predicts 49 % AA, 42 % Aa and 9 % aa.

## False discovery rate
Also: FDR, Benjamini–Hochberg
The expected share of false positives among the results declared significant; the Benjamini–Hochberg procedure keeps it below a chosen level when the tests are independent.

Example: If a method holds the false discovery rate at 5 % and reports 200 genes, at most about 10 of them are expected to be false, on average.

## LD50
Also: EC50, median lethal dose
The dose (LD50) or concentration (EC50) at which half of those exposed respond; 10^(−b₀/b₁) from a logit line on log dose.

Example: If half of the rats die at a dose of 300 mg per kg of body weight, the LD50 is 300 mg/kg.

## Logit
Also: logits, log-odds
ln(p/(1 − p)), which turns a probability between 0 and 1 into a number on the whole line.

Example: For a share of 0.80, the logit is ln(0.80 / 0.20) = 1.39; for 0.20 it is −1.39, and for 0.50 it is 0.

## Annual maximum
Also: annual maxima, annual peak, annual peaks
The largest value of a quantity (flow, rainfall) in each year; the data of a frequency analysis.

Example: If the highest flows of the storms in one year were 120, 310 and 95 m³/s, the annual maximum for that year is 310 m³/s.

## Exceedance probability
The chance that a year's maximum exceeds a given value, P(X > x); the reciprocal of the return period.

Example: If a flow of 500 m³/s has an exceedance probability of 0.02, there is a 2 % chance in any year that the largest flow is above it.

## Return period
Also: recurrence interval, 100-year flood
The average time between exceedances of a value, T = 1/p for annual exceedance probability p; the 100-year flood has a 1 % chance every year.

Example: A rainfall with a 1 in 5 chance of being exceeded in any year has a return period of 5 years, but it can still be exceeded two years in a row.

## Frequency factor
Also: frequency factors
K_T in Q_T = x̄ + K_T·s, which turns the mean and standard deviation of annual maxima into the T-year value for a chosen distribution.

Example: With a mean of 60 mm, a standard deviation of 18 mm and a Gumbel frequency factor of 2.592, the 50-year rainfall is 60 + 2.592 × 18 = 106.7 mm.

## Gumbel distribution
Also: Gumbel, extreme value type I
A distribution of annual maxima often used for floods and rainfall, with K₁₀₀ = 3.137.

Example: With yearly maxima that have a mean of 40 mm and a standard deviation of 10 mm, the Gumbel distribution gives a 25-year value of 40 + 2.044 × 10 = 60.4 mm.

## Log-Pearson Type III
Also: log-Pearson III, LP3
The distribution of flood peaks whose logarithms follow a Pearson Type III distribution; the US standard for flood frequency (Bulletin 17C).

Example: To use log-Pearson Type III, an engineer takes the logarithm of each year's peak flow, and then finds the mean, the standard deviation and the skew of the logarithms.

## Mann–Kendall test
Also: Mann–Kendall, Mann-Kendall
A test for a trend that counts rising and falling pairs of values over time, S = Σ sign(xⱼ − xᵢ), without assuming normality.

Example: For the yearly values 2, 4 and 3, two pairs rise and one falls, so the Mann–Kendall test starts from S = 2 − 1 = 1.

## Sen's slope
The median of the slopes between every pair of points in a series; a trend estimate robust to unusual values.

Example: For the yearly values 1, 2 and 9, the slopes between the pairs are 1, 7 and 4, so Sen's slope is their median, 4 a year.

## Stationarity
Also: stationary
The assumption that a quantity's distribution does not change over time.

Example: A pump's vibration readings show stationarity while their distribution stays the same from week to week; a slow rise as a bearing wears breaks it.

## Lognormal distribution
Also: lognormal, log-normal
A distribution whose logarithm is normal; positive and right-skewed, typical of concentrations and flood peaks.

Example: Grain sizes in crushed rock often follow a lognormal distribution: most grains are small, a few are large, and a histogram of their logarithms is close to a bell.

## Geometric mean
The exponential of the mean of the logarithms; the median of a lognormal distribution.

Example: The geometric mean of 2, 4 and 32 µg/L is (2 × 4 × 32)^(1/3) = 6.35 µg/L, while the arithmetic mean is 12.7 µg/L.

## Detection limit
Also: detection limits, censored value
The lowest concentration a laboratory can measure reliably; values below it are reported as "less than" the limit.

Example: If a laboratory's detection limit for lead is 1 µg/L, a sample with less than that is reported as "< 1 µg/L" and not as 0.

## Inverse distance weighting
Also: IDW
Interpolation as a weighted average of measured values with weights 1/d², so nearer points count more.

Example: With inverse distance weighting, a borehole 0.5 km away gets the weight 1 / 0.5² = 4, and one 2 km away gets 1 / 2² = 0.25.

## Variogram
Also: semivariance, semivariogram
The semivariance γ(h) of a spatial quantity plotted against separation distance h; its nugget, sill and range describe how alike nearby places are.

Example: A variogram of rainfall can show that gauges 2 km apart differ little, while gauges 50 km apart differ as much as any two gauges in the state.

## Nugget
The variogram's value as the distance goes to zero: measurement error and very short-range variation.

Example: If a variogram's line meets the vertical axis at 0.5 m², the nugget is 0.5 m².

## Kriging
Spatial interpolation with weights chosen from a fitted variogram, giving an estimate at every point and a measure of how uncertain it is.

Example: Kriging of 40 soil samples gives a map of the copper in a field, and a second map of how uncertain each estimate is.

## Gutenberg–Richter law
Also: Gutenberg–Richter, b-value
log₁₀ N = a − b M: the yearly number of earthquakes of at least magnitude M falls tenfold for each magnitude when b = 1.

Example: By the Gutenberg–Richter law with b = 1, a region with 50 earthquakes a year of magnitude 4 or more has about 5 a year of magnitude 5 or more.

## Mark–recapture
Also: capture–recapture, Lincoln–Petersen
Estimating a population size by marking animals, recatching a sample and counting the marked ones: N̂ = M·C/R.

Example: If 40 beetles are marked, and 10 of the 50 caught a week later have a mark, mark–recapture estimates 40 × 50 / 10 = 200 beetles.

## Shannon index
Also: Shannon diversity, diversity index
H = −Σ pᵢ ln pᵢ, a measure of species diversity that grows with the number of species and their evenness.

Example: Four species in equal numbers give a Shannon index of ln 4 = 1.39; if one species has 85 % of the animals and the others 5 % each, it is 0.59.

## Nonresponse bias
Also: nonresponse
The error when the people who answer a survey differ from those who do not; a larger sample does not remove it.

Example: If busy people seldom answer a survey about free time, nonresponse bias makes the average free time look too high.

## Stratified sample
Also: stratified sampling, stratification
A sample taken separately from groups (strata) of the population, so that each group is represented.

Example: To ask 200 of a college's students, a stratified sample takes 50 at random from each of the four years.

## Weighting
Also: survey weights, weighted
Counting some survey answers more than others so the sample's mix of groups matches the population's.

Example: If men are half of the town but 40 % of the replies, weighting counts each man's answer 0.50 / 0.40 = 1.25 times.

## Likert scale
Also: Likert item, Likert items, Likert
A survey question with ordered answers (strongly disagree to strongly agree); several items are added into a scale score.

Example: "The instructions were clear", answered from 1 (strongly disagree) to 5 (strongly agree), is one item of a Likert scale.

## Cronbach's alpha
Also: Cronbach alpha, internal consistency
A measure of how consistently the items of a scale measure the same thing; α = k/(k − 1)(1 − Σsᵢ²/s_total²).

Example: Three items with variances that add to 3.0 and totals with a variance of 6.0 give a Cronbach's alpha of 3/2 × (1 − 3.0 / 6.0) = 0.75.

## Reliability
Also: test–retest reliability
For a part, the probability that it is still working at a given age, R(t) = P(T > t). For a measurement, how consistently it gives the same result for the same thing.

Example: For a measurement: five judges who give the same dive 7.5, 7.5, 7.0, 7.5 and 7.5 show good reliability. For a part: a pump with a reliability of 0.95 at 1,000 hours is still running then in about 95 of 100 cases.

## Validity
How well a measure measures what it claims to: content, criterion and construct validity.

Example: A driving test done only on paper has weak validity: it measures what people know about driving, not how they drive.

## Ceiling effect
Also: floor effect
Many scores at the top (or bottom) of a scale, so it cannot show further change for them.

Example: If most guests give a hotel 10 out of 10, a ceiling effect hides whether the new breakfast made them happier.

## Cohen's d
Also: standardized mean difference
The difference between two means in units of their pooled standard deviation; about 0.2 small, 0.5 medium, 0.8 large.

Example: Two glues with mean strengths of 52 and 50 N and a pooled standard deviation of 4 N have a Cohen's d of 2 / 4 = 0.5.

## Reverse causation
The association that arises because the supposed effect actually causes the supposed cause.

Example: People who use a cane fall more often; that is probably reverse causation, because falls lead people to use a cane.

## Simpson's paradox
An association that appears in every group but reverses (or vanishes) when the groups are combined, because their mix differs.

Example: A new recipe scores better than the old one with trained cooks and with beginners but worse in total, because mostly beginners tried it: Simpson's paradox.

Picture: term-simpsons-paradox; says Each group of ten points slopes upward, while the dashed line fitted to all thirty points slopes downward.; credit Drawn by a program from calculated values

## Norm group
Also: norms, norming
The large reference group whose scores give the mean and standard deviation against which later scores are compared.

Example: The norm group of a hand-strength test may be 2,000 healthy adults aged 20 to 40, so it says little about a child's score.

## Standard score
Also: standard scores, T-score
A score rescaled from a z-score to a fixed mean and standard deviation, such as 100 and 15, or 50 and 10 (T-scores).

Example: A z-score of 0.5 becomes a standard score of 55 on a scale with mean 50 and standard deviation 10.

## Standard error of measurement
Also: SEM
How far an observed test score may be from the person's true score: SD √(1 − reliability).

Example: With a standard deviation of 10 and a reliability of 0.84, the standard error of measurement is 10 × √0.16 = 4 points.

## Factor analysis
A method that finds a few underlying factors explaining the correlations among many items or tests.

Example: A factor analysis of 20 questions about a job may find two factors, such as pay and the people at work.

## Replication crisis
Also: replication, reproducibility
The finding, from repeating published studies, that many results in psychology and other fields do not hold up.

Example: In the replication crisis, researchers repeated 100 published psychology experiments and found a significant effect again in fewer than half.

## p-hacking
Also: p hacking
Trying many analyses (outcomes, exclusions, covariates, stopping times) and reporting the one with p < 0.05, which inflates false positives.

Example: Testing a diet on weight, sleep, mood and blood pressure, and reporting only the one with p < 0.05, is p-hacking.

## Preregistration
Also: preregistered
Publishing a study's hypotheses, sample size and analysis before collecting the data.

Example: In a preregistration, a team writes down that it will test 80 people on one memory score with a two-sided t-test, before anyone is tested.

## Publication bias
Also: file-drawer problem
The tendency for significant results to be published and non-significant ones not, which biases the published record.

Example: If ten studies of a vitamin find nothing and only the one that found something is printed, publication bias makes the vitamin look useful.

## Overfitting
Also: overfit, overfits
A model fitting the noise of its training data, so it predicts new data worse than a simpler model would.

Example: A curve that passes through all ten points of a noisy calibration, and swings wildly between them, is a case of overfitting.

## Training set
Also: training data, test set, test data
The data a model is fitted to; the test set is data kept back to measure how well it predicts.

Example: Of 60 pump tests, 45 drawn at random are the training set that the model is fitted to; the other 15 show how well it predicts.

## Cross-validation
Also: k-fold cross-validation, leave-one-out
Estimating a model's prediction error by fitting it on part of the data and predicting the rest, in turn, over several splits.

Example: With 50 rows and 5 folds, cross-validation fits the model 5 times, each time to 40 rows, and predicts the 10 rows it left out.

## Root mean squared error
Also: RMSE
The square root of the mean squared difference between predicted and actual values.

Example: If four predicted delivery times miss by 3, −1, 2 and −2 minutes, the root mean squared error is √(18 / 4) = 2.12 minutes.

## Data leakage
Also: leakage
Information about the outcome or the test cases slipping into a model's training, so its test error looks better than reality.

Example: Predicting whether a machine will fail from a column "repair cost" is data leakage: the cost is known only after the failure.

## Confusion matrix
The table of a classifier's predictions against the actual classes: true and false positives and negatives.

Example: A confusion matrix for 100 photos may show 18 cats found, 2 cats missed, 5 dogs called cats and 75 dogs called dogs.

Picture: term-confusion-matrix; says The table shows 80 true positives, 20 false negatives, 30 false positives, and 170 true negatives, yielding sensitivity of 0.80, specificity of 0.85, and precision of 0.73.; credit Drawn by a program from calculated values

## Precision (classification)
Also: positive predictive value of a classifier
The share of the cases a classifier flags that are really positive, TP/(TP + FP).

Example: If a scanner flags 25 bags and 5 of them hold a forbidden item, its precision is 5 / 25 = 0.20.

Picture: term-confusion-matrix; says The table shows 80 true positives, 20 false negatives, 30 false positives, and 170 true negatives, yielding sensitivity of 0.80, specificity of 0.85, and precision of 0.73.; credit Drawn by a program from calculated values

## Recall (classification)
Also: recall of a classifier
The share of the real positives a classifier catches, TP/(TP + FN); sensitivity.

Example: If 8 bags hold a forbidden item and a scanner flags 6 of them, its recall is 6 / 8 = 0.75.

Picture: term-confusion-matrix; says The table shows 80 true positives, 20 false negatives, 30 false positives, and 170 true negatives, yielding sensitivity of 0.80, specificity of 0.85, and precision of 0.73.; credit Drawn by a program from calculated values

## F1 score
The harmonic mean of precision and recall, 2PR/(P + R).

Example: A spam filter with a precision of 0.80 and a recall of 0.60 has an F1 score of 0.69, a little below the plain average of 0.70.

## Class imbalance
Also: imbalanced classes
One class being much rarer than the other, which makes accuracy a misleading measure.

Example: With 3 failed parts among 10,000, the class imbalance is so strong that calling every part good is right 99.97 % of the time.

## Logistic regression
A regression for a yes/no outcome that models the log-odds as a linear function of the predictors; also a classifier.

Example: Logistic regression can estimate the chance that a patient is readmitted, a yes or no result, from age and blood pressure.

## Practical significance
Whether a difference is large enough to matter, as against whether it is statistically significant.

Example: A new route saves 4 seconds on a 40-minute trip; with thousands of trips that can be statistically significant, but it has no practical significance for the passengers.

## Naive Bayes
A classifier that multiplies the prior odds by each feature's likelihood ratio, assuming the features are independent within each class.

Example: A naive Bayes filter multiplies the prior odds of spam by one ratio for "winner" and another for "free", as if the two words were independent.

## Likelihood ratio
Also: likelihood ratios
P(evidence | one class)/P(evidence | the other): how many times more likely the evidence is under one class.

Example: If a cough is in 60 % of patients with an illness and in 20 % of those without it, its likelihood ratio is 0.60 / 0.20 = 3.

## Prior probability
Also: posterior probability
The probability before the evidence (prior) and after it (posterior), linked by Bayes' rule.

Example: If 1 % of parts are faulty, the prior probability of a fault is 0.01; after an alarm from a test that flags 95 % of faulty parts and 4 % of good ones, it is 0.19.

## Anomaly
Also: anomalies
A value away from what is usual. In climate work, how far a temperature is from its long-term average for that place and time of year; in data science, a case that does not fit the pattern of the rest.

Example: If the average July in a town is 24.0 °C and this July was 25.2 °C, this July has an anomaly of +1.2 °C.

## Anomaly detection
Finding cases that do not fit the pattern of the rest: outliers in the data's terms.

Example: In anomaly detection, a program watches a pump's vibration and marks the one hour in which it is five times its usual value.

## k-means
Also: k-means clustering
Clustering that assigns each point to the nearest of k centers and moves each center to the mean of its points, repeatedly.

Example: With k = 3, k-means can sort the houses of a city into three groups by floor area and age, once both are standardized.

## Availability
The share of time a system works: MTBF/(MTBF + MTTR).

Example: A printer that runs 95 hours between failures and takes 5 hours to repair has an availability of 95 / (95 + 5) = 0.95.

## Benchmark
Also: benchmarking, benchmarks
Measuring a system's performance on a fixed task, repeated so the result has a confidence interval.

Example: A benchmark sorts the same million numbers 30 times and reports the mean time with its confidence interval.

## Sabermetrics
The statistical analysis of baseball, judging players and strategies by the numbers that go with scoring and winning.

Example: Sabermetrics asks whether a stolen base adds enough runs to be worth the risk of an out.

## On-base percentage
Also: OBP
The share of plate appearances in which a batter reaches base by a hit, a walk or being hit by a pitch.

Example: With 100 hits, 40 walks and 5 hit-by-pitches in 400 at-bats and 5 sacrifice flies, the on-base percentage is 145 / 450 = .322.

## Batting average
Also: AVG
A batter's hits divided by at-bats; it ignores walks.

Example: A player with 100 hits in 400 at-bats has a batting average of .250, however often the player walks.

## Regression to the mean
Also: regression toward the mean
The tendency of an extreme result, partly due to luck, to be followed by one closer to the average.

Example: A student with the best score of the class on one test will often be a little lower on the next: regression to the mean.

## Pythagorean expectation
Also: Pythagorean formula
A team's expected win share from points scored (RS) and allowed (RA): RS^k/(RS^k + RA^k).

Example: With k = 2, a team that scores 600 runs and allows 600 has a Pythagorean expectation of 0.500, or 81 wins in 162 games.

## Elo rating
Also: Elo, Elo ratings
A rating system in which the rating difference gives each side's expected score, and ratings move toward each result.

Example: With K = 20, a player who beats an opponent with the same Elo rating gains 20 × (1 − 0.5) = 10 points.

## Win probability
The chance that a team wins from a given score and time left, from a model of the rest of the game.

Example: In a normal model, a tied game between equal teams gives each a win probability of 0.50, whatever time is left.

## Hot hand
The idea that a player who has just succeeded is more likely to succeed on the next attempt; after the 2018 correction there is modest evidence for it.

Example: If a 40 % shooter really had a hot hand, the shooter might make 50 % of the shots that follow three makes.

## Runs test
Also: Wald–Wolfowitz runs test
A test of whether a sequence has too few or too many runs (stretches of like outcomes) for independent trials.

Example: The sequence win, win, loss, loss, loss, win has 3 runs; a runs test asks whether that is fewer or more than chance gives.

## Decimal odds
The total returned per unit staked if an outcome happens; their reciprocal is the implied probability.

Example: At decimal odds of 4.00, a $5 stake returns $20 in total if the outcome happens, a profit of $15.

## Implied probability
The probability an offered price implies, 1/(decimal odds); the implied probabilities of all outcomes add to more than 1.

Example: Decimal odds of 4.00 give an implied probability of 1 / 4.00 = 0.25.

## Bookmaker's margin
Also: overround, vig
The amount by which the implied probabilities of all outcomes exceed 1. Because of it, the expected value of a stake is usually negative.

Example: Two outcomes at decimal odds of 1.90 each have implied probabilities that add to 1.053, so the bookmaker's margin is 5.3 %.

## Typical error
The noise in one measurement of a test: the standard deviation of trial-to-trial differences divided by √2.

Example: If the differences between two weighings of the same people have a standard deviation of 0.6 kg, the typical error is 0.6 / √2 = 0.42 kg.

## Smallest worthwhile change
Also: SWC
The smallest change in a measure that matters in practice, often 0.2 × the between-athlete standard deviation.

Example: In a squad whose jump heights have a standard deviation of 6 cm, the smallest worthwhile change is about 0.2 × 6 = 1.2 cm.

## Indicator variable
Also: indicator variables, dummy variable, dummy variables
A column that is 1 for one category and 0 for another (flood coolant or dry, new electrode or old), so a category can go into a regression. Its coefficient is the difference between the categories at the same values of the other predictors, as long as it is in no interaction term. With one, the difference depends on the other predictor, and the coefficient gives it only where that predictor is 0.

Example: In a model of fuel use, the indicator variable Tire is 0 for summer tires and 1 for winter tires; a coefficient of 0.4 means winter tires use 0.4 L/100 km more at the same speed.

## Interaction term
Also: interaction terms
The product of two predictors in a regression, so the effect of one can depend on the level of the other: in b₁x₁ + b₂x₂ + b₃x₁x₂ the slope of x₁ is b₁ + b₃x₂.

Example: If a model of motor current has the interaction term 0.02·Speed·Load, each extra kilogram of load makes the current rise 0.02 A faster for each m/s of speed.

Picture: term-interaction-lines; says As factor A goes from low to high, the two levels of factor B give parallel lines without interaction and crossing lines with interaction.; credit Drawn by a program from calculated values

## Partial F-test
Also: extra-sum-of-squares test
A test of whether a group of terms adds anything to a regression: how much leaving them out raises the error sum of squares, per term, against the full model's error mean square.

Example: Leaving two terms out raises SS error from 40 to 64, and the full model's MS error is 2.0, so the partial F-test gives F = (24 / 2) / 2.0 = 6.0.

## Polynomial regression
A regression on x, x², and higher powers, to follow a curve with a peak or a valley. It is still fitted by ordinary least squares, because it is linear in its coefficients.

Example: A pump is most efficient at a middle flow, so polynomial regression with flow and flow² can follow the rise and the fall of its efficiency.

## Nonlinear regression
Also: nonlinear least squares
Fitting a curve whose parameters do not enter as plain multipliers, such as y = a(1 − e^(−bx)), by searching for the parameter values that make the sum of squared residuals smallest.

Example: Nonlinear regression fits V = a(1 − e^(−bt)) to the voltage of a charging capacitor; a is the final voltage and 1/b is the time constant.

## Main effect
Also: main effects
In a factorial experiment, how the mean response changes with one factor's level, averaged over the other factors. With two levels, it is the mean at the high level minus the mean at the low level.

Example: If the yield averages 82 % at high pressure and 75 % at low pressure, over all the temperatures tested, the main effect of pressure is 7 percentage points.

Picture: term-interaction-lines; says As factor A goes from low to high, the two levels of factor B give parallel lines without interaction and crossing lines with interaction.; credit Drawn by a program from calculated values

## Coded variable
Also: coded variables, coded units
A factor's setting rescaled so its low level is −1 and its high level +1 (or, around a center, (setting − center)/half-range), so effects and coefficients of different factors can be compared.

Example: For an oven run at 160 °C and 200 °C, the coded variable is (Temperature − 180)/20, so 190 °C becomes +0.5.

Picture: term-response-surface; says Nine circles mark the central composite design, and a diamond marks the maximum at coded coordinates (0.273, 0.091) just above and to the right of the center.; credit Drawn by a program from calculated values

## Lenth's method
A way to judge the effects of an unreplicated factorial with no error degrees of freedom: a pseudo standard error is worked out from the many small effects, and an effect whose size, plus or minus, is larger than the margin of error it gives is judged active.

Example: A 2³ experiment run once gives the effects 0.2, −0.4, 0.3, 8.0, −0.5, 5.1 and 0.1; Lenth's method gives a margin of error of 1.69, so 8.0 and 5.1 are judged active.

## Fractional factorial design
Also: fractional factorial, fractional factorials, half fraction
A planned part (a half, a quarter …) of a two-level factorial's runs, chosen by generators, that estimates the main effects and low-order interactions at the price of aliasing some effects with others, ideally with higher-order interactions.

Example: Seven factors at two levels have 128 combinations; a fractional factorial design can screen them in 16 planned runs.

## Defining relation
The words (products of factor letters) whose column is +1 (or −1) in every run of a fractional factorial, such as I = ABCD. Multiplying an effect by them gives its aliases.

Example: A half fraction of six factors built with F = ABCDE has the defining relation I = ABCDEF.

## Alias
Also: aliases, aliased
Two effects a fractional factorial cannot tell apart because their columns are the same, or the same with every sign reversed: if A = BCD, the estimate of A is really A plus BCD, and if A = −BCD, it is A minus BCD.

Example: In a half fraction with I = ABCDEF, the alias of AB is CDEF, so the estimate labeled AB is really AB + CDEF.

## Resolution
The length of the shortest word in a fraction's defining relation. Resolution III aliases main effects with two-factor interactions; IV keeps them clear of each other; V keeps two-factor interactions clear too.

Example: A half fraction with I = ABCDEF has resolution VI: its main effects are aliased with five-factor interactions, which are usually negligible.

## Response surface
Also: response surfaces, response surface methodology
A model of the response as a curved surface over two or more factors, usually second order, fitted near the best settings to locate the optimum.

Example: Hardness fitted from temperature, time, their squares and their product is a response surface, and its contour plot shows where the hardness peaks.

Picture: term-response-surface; says Nine circles mark the central composite design, and a diamond marks the maximum at coded coordinates (0.273, 0.091) just above and to the right of the center.; credit Drawn by a program from calculated values

## Stationary point
The settings where a fitted curve or surface is flat (every slope zero): a maximum, a minimum or a saddle point, told apart by the signs of the eigenvalues of B (the matrix of second-order coefficients, with half of each product's coefficient off the diagonal). If an eigenvalue is 0, there may be no such point, or a whole line of them.

Example: The curve ŷ = 20 + 12x − 1.5x² has slope 12 − 3x, so its stationary point is x = 4, a maximum where ŷ = 44.

Picture: term-response-surface; says Nine circles mark the central composite design, and a diamond marks the maximum at coded coordinates (0.273, 0.091) just above and to the right of the center.; credit Drawn by a program from calculated values

## Central composite design
A response-surface design: a two-level factorial, axial runs on each factor's axis at ±α, and several center runs, so all the terms of a second-order model can be estimated.

Example: For three factors, a central composite design with 8 corner runs, 6 axial runs and 6 center runs has 20 runs.

Picture: term-response-surface; says Nine circles mark the central composite design, and a diamond marks the maximum at coded coordinates (0.273, 0.091) just above and to the right of the center.; credit Drawn by a program from calculated values

## Covariance
Also: covariances
How two variables vary together: the average product of their deviations from their means (divided by n − 1 for a sample). Positive when they rise together. Its unit is the product of the two units; dividing by both standard deviations gives the correlation.

Example: For a set of pipes, the covariance of length and mass is 0.8 kg·m; in centimeters and kilograms it is 80 kg·cm, although the pipes are the same.

## Covariance matrix
Also: covariance matrices, variance-covariance matrix
A square table for several variables, with each variable's variance on the diagonal and the covariance of each pair off the diagonal.

Example: For the speed, the current and the temperature of a motor, the covariance matrix has 3 rows and 3 columns: three variances and three different covariances, each written twice.

## Bivariate normal distribution
Also: bivariate normal
A model for two measurements together, with two means, two standard deviations and a correlation. Pairs of equal density lie on ellipses, and each measurement on its own is normal.

Example: The left and right wheel loads of trucks of one type may follow a bivariate normal distribution with a positive correlation: each load is about normal, and a heavy truck usually loads both wheels more.

## Mahalanobis distance
Also: Mahalanobis distances
How far an item is from the center of a group when the spread and the correlations of its measurements are taken into account. With one variable it is the size of the z-score.

Example: A person 190 cm tall who weighs 55 kg has a large Mahalanobis distance from a group of adults, although each number alone is found in the group.

## Principal component
Also: principal components, first principal component
A weighted sum of several variables, uncorrelated with the other components. The first one is chosen to have the largest variance possible for weights whose squares add to 1.

Example: For twelve temperatures in one furnace, the first principal component may rise and fall with their average, since the whole furnace warms and cools together.

## Control chart
Also: control charts, X-bar chart, R chart, p chart, individuals chart
A plot of a process in time order with a center line and control limits, used to tell common-cause variation from special causes.

Example: A bakery plots the mean mass of five loaves every half hour on a control chart, and checks the oven only when the chart signals.

## Common-cause variation
Also: common-cause
The scatter a stable process always has, from many small influences. Only a change of the process itself reduces it.

Example: On a day with no accidents and no rain, a bus still takes between 24 and 28 minutes; that is common-cause variation.

## Special-cause variation
Also: special cause, special causes
Variation from something that is not always present, such as a broken tool or a new batch. A control chart is used to detect it, so that the cause can be found and removed.

Example: A bus that takes 55 minutes because a bridge is closed shows special-cause variation.

## Control limits
Also: control limit, upper control limit, lower control limit
Lines on a control chart, usually three standard errors from the center line, calculated from data of a stable period. They say what the process does, not what the customer needs.

Example: The daily water use of a plant has been stable for a month, and its data give control limits of 410 and 470 m³; a day at 495 m³ calls for a search for a leak.

## Western Electric rules
Rules for reading a control chart that signal on patterns as well as on a point beyond a limit: 2 of 3 points beyond 2σ, 4 of 5 beyond 1σ, or 8 in a row, each on one side of the center line.

Example: Eight daily readings in a row are above the center line, all of them inside the limits; by the Western Electric rules this is a signal.

## Specification limits
Also: specification limit
The smallest and largest value accepted for a single part. They come from the design or the customer, not from the data.

Example: A drawing says 40.0 ± 0.2 mm, so the specification limits are 39.8 and 40.2 mm, whichever machine makes the part.

## Process capability
Also: Cpk, capability index
How well the spread of a stable process fits inside its specification limits. Cp compares the widths; Cpk also counts how far the mean is from the center.

Example: The specification is 12 g wide and the standard deviation of a stable process is 1.5 g, so its process capability is Cp = 12/(6 × 1.5) = 1.33.

## System reliability
The probability that a whole system works without failure for a stated time, found from the reliabilities of its parts and the way the system needs them.

Example: A flashlight needs its battery (0.98) and its lamp (0.99) for a night, so its system reliability is 0.98 × 0.99 = 0.970 if they fail independently.

## Redundancy
More parts than the task needs, so the system still works when one fails. It helps most when the parts fail independently.

Example: A truck with two wheels on each side of an axle can often reach a workshop after one tire fails; that is redundancy.

## k-out-of-n system
Also: k-out-of-n group, k out of n
A system of n parts that works when at least k of them work. Series (k = n) and parallel (k = 1) are its two extremes.

Example: A bridge held by six cables that is safe with any five of them is a 5-out-of-6 system.

## Mean time between failures
Also: MTBF
The average working time from one failure to the next of a part that is repaired. For a constant failure rate λ it is 1/λ, and only about 37 % of such parts work that long without a failure.

Example: A copier ran 6000 hours in all and failed 4 times, so its estimated mean time between failures is 1500 hours.

## Common-cause failure
Also: common-cause failures
One event that disables several redundant parts at once, such as the loss of a shared power supply, so their failures are not independent.

Example: Two servers back each other up, but both stand in one room, and a failed air conditioner stops both: a common-cause failure.

## Standard uncertainty
Also: standard uncertainties
The uncertainty of a measured or calculated value, given as a standard deviation.

Example: Nine weighings of a sample have a standard deviation of 0.6 mg, so the standard uncertainty of their mean is 0.6/√9 = 0.2 mg.

## Uncertainty propagation
Also: propagation of uncertainty, propagation of error
Finding the uncertainty of a calculated result from the uncertainties of its inputs, to first order by weighting each with the partial derivative of the result.

Example: The side of a square plate is known to 1 %; uncertainty propagation gives 2 % for its area.

## Uncertainty budget
Also: uncertainty budgets
A table of what each input contributes to the variance of a result. It shows which measurement to improve first.

Example: In an uncertainty budget for a flow rate, the stopwatch gives 5 % of the variance and the tank level 95 %, so a better stopwatch would be wasted money.

## Stochastic process
Also: stochastic processes
A collection of random variables, one for each time, that describes a system which chance moves as time passes.

Example: The number of trucks waiting at a gate at each minute of a day is a stochastic process: chance changes it from minute to minute.

## Markov chain
Also: Markov chains
A system that moves among a set of states in steps, where the probability of the next state depends only on the present state and not on how the system got there.

Example: A traffic light camera that is on or off each hour is a Markov chain if its chance of being on next hour depends only on whether it is on or off now, and not on how long it has been so.

## Transition matrix
Also: transition matrices
The table of the probabilities of going from each state (its rows) to each state (its columns) in one step. Each row adds to 1.

Example: A printer that jams with probability 0.05 and is cleared with probability 0.45 in an hour has the transition matrix with rows 0.95, 0.05 and 0.45, 0.55.

## Steady state
Also: steady-state
The state probabilities that one more step of a Markov chain does not change. When every state can be reached from every other, they are also the long-run shares of the steps spent in each state.

Example: A printer that jams with probability 0.05 and is cleared with probability 0.45 in an hour has the steady state 0.90 ready and 0.10 jammed.

## Absorbing state
Also: absorbing states
A state of a Markov chain that is never left once it is entered.

Example: For a light bulb that is not replaced, burned out is an absorbing state.

## Mean return time
The average number of steps from one visit to a state to the next one. When every state can be reached from every other, it is 1 divided by the long-run share of the steps spent in that state.

Example: A machine that is under repair on 4 % of the days in the long run has a mean return time of 1/0.04 = 25 days to the state under repair.

## Poisson process
Also: Poisson processes
A stream of events that come one at a time, at a constant average rate, and independently in intervals that do not overlap. The counts are Poisson and the times between events are exponential.

Example: Cosmic-ray hits on a detector at 2 per minute are close to a Poisson process: a 5-minute count is Poisson with mean 10, and the mean gap is half a minute.

## Memoryless property
Also: memoryless
The property of an exponential (or geometric) waiting time that the time already waited does not change the distribution of the time still to wait.

Example: If calls come at random every 10 minutes on average and none has come for 25 minutes, the memoryless property says that the mean time still to wait is 10 minutes.

## Thinning
Also: thinned
Keeping each event of a stream with the same probability, independently of the other events and of when they happen. A thinned Poisson process is a Poisson process with its rate multiplied by that probability.

Example: If 12 cars an hour pass a gate as a Poisson process and each is electric with probability 0.25, whatever the time and the other cars, thinning gives electric cars as a Poisson process at 3 an hour.

## Random walk
Also: random walks
The running sum of independent random steps. When all the steps have the same standard deviation, that of the sum grows with the square root of the number of steps.

Example: A surveyor's rounding errors are +1 mm or −1 mm with equal chance, independent of each other. They add up to a random walk: after 25 readings the standard deviation of the total is 5 mm.

## Wiener process
Also: Wiener processes, Brownian motion
A continuous random path that starts at 0, whose changes over intervals that do not overlap are independent and normal, with mean 0 and variance equal to the length of the interval. It is the limit of a random walk with very many very small steps.

Example: A Wiener process has standard deviation 1 at time 1 and 3 at time 9.

## Independent increments
Also: independent increment
The property of a process that its changes over time intervals that do not overlap are independent of each other.

Example: If the rain on each day says nothing about the rain on the other days, the total rainfall since the start of the week has independent increments from day to day.

## Drift rate
The mean change of a process in a unit of time: the trend that is left when the noise averages out.

Example: If scales read 0.3 g more each month on average, the drift rate of their error is 0.3 g per month.

## Stochastic differential equation
Also: stochastic differential equations
An equation for how a system changes in a very short time, with a part that the state decides and a part that a Wiener process adds.

Example: dV = 2(5 − V) dt + 0.1 dW is a stochastic differential equation for a voltage that is pulled toward 5 V while noise moves it.

## Euler–Maruyama method
Also: Euler–Maruyama
A way to simulate a stochastic differential equation in small time steps Δt: each step adds the drift times Δt and the noise size times √Δt times a new standard normal number.

Example: With drift 3 per hour, noise 2 per √hour, Δt = 0.01 hour and the normal number 0.5, one step of the Euler–Maruyama method adds 0.03 + 2 × 0.1 × 0.5 = 0.13.

## Geometric Brownian motion
A process whose growth and noise are both in proportion to its size, so that its logarithm is a Wiener process with drift. At a fixed time it is lognormal, with its mean above its median.

Example: The price of steel can be modeled as geometric Brownian motion: a change of 5 % is then as likely at 500 dollars a ton as at 900.

## Mean-reverting process
Also: mean-reverting, Ornstein–Uhlenbeck process
A process that is pulled back toward a level, more strongly the further away it is, while noise moves it. Its spread settles at a fixed size.

Example: The speed of a car on cruise control is close to a mean-reverting process: hills and wind push it off 100 km/h, and the control brings it back.

## Bayesian inference
Learning about an unknown parameter by starting from a prior distribution and updating it with data by Bayes' rule. The result is a posterior distribution.

Example: A lab knows from earlier meters that the drift is usually small; Bayesian inference combines that knowledge with five readings of a new meter.

## Prior distribution
Also: prior distributions
The probability distribution that describes what is known about a parameter before the data are used.

Example: Before any test of a new pump, records of similar pumps suggest about 2 failures a year; Gamma(4, 2) is a prior distribution that says so.

Picture: m18-bayes-update; says Three curves over the defect rate p. The posterior is the narrowest, and its peak lies between the peaks of the likelihood and the prior.; credit Drawn by Claude in Python

## Posterior distribution
Also: posterior distributions
The probability distribution of a parameter after the data are used: the prior multiplied by the likelihood, divided by the total so that it adds to 1.

Example: With a Beta(1, 9) prior and 2 faulty sensors in 10, the posterior distribution is Beta(3, 17), with mean 0.15.

Picture: m18-bayes-update; says Three curves over the defect rate p. The posterior is the narrowest, and its peak lies between the peaks of the likelihood and the prior.; credit Drawn by Claude in Python

## Likelihood function
Also: likelihood functions
The probability (or density) of the observed data, read as a function of the parameter. It is not a probability distribution of the parameter.

Example: For 3 heads in 10 flips, the likelihood function is 120p³(1 − p)⁷; it is 0.117 at p = 0.5 and highest, 0.267, at p = 0.3.

Picture: m18-bayes-update; says Three curves over the defect rate p. The posterior is the narrowest, and its peak lies between the peaks of the likelihood and the prior.; credit Drawn by Claude in Python

## Conjugate prior
Also: conjugate priors
A prior whose posterior is the same kind of distribution with new parameters, so the update is simple arithmetic. A beta prior for a proportion is one.

Example: A Beta(2, 8) prior and 1 success in 5 trials give Beta(3, 12) by adding counts; no integral is needed, because the beta is a conjugate prior for a proportion.

## Beta distribution
Also: beta distributions
A continuous distribution on 0 to 1 with two shape parameters a and b and mean a/(a + b). It is often used as the prior for a proportion.

Example: The beta distribution Beta(8, 2) has mean 0.8 and puts most of its probability between 0.5 and 1; it could describe a success rate that is probably high.

## Gamma distribution
Also: gamma distributions
A continuous distribution above 0 with a shape a and a rate b, and mean a/b. It is often used as the prior for the rate of a Poisson count.

Example: The gamma distribution with shape 9 and rate 3 has mean 3 and standard deviation 1; it could describe a rate of about 3 calls an hour.

## Credible interval
Also: credible intervals
An interval that holds a stated share of the posterior probability, such as 95 %. It is a statement about the parameter, given the model, the prior and the data.

Example: If the posterior for a mean length is normal with mean 40.0 mm and standard deviation 0.1 mm, the 95 % credible interval is 39.8 to 40.2 mm.

Picture: m18-pump-trips; says The prior curve is wide and the posterior curve is narrower, with its middle 95 % shaded from 1.6 to 3.6 trips a month.; credit Drawn by Claude in Python

## Maximum likelihood
Also: maximum-likelihood
A way to estimate parameters: take the values that make the likelihood of the observed data largest.

Example: Four lamps last 900, 1100, 1300 and 700 hours; for an exponential life, maximum likelihood gives a failure rate of 4/4000 = 0.001 per hour.

Picture: m18-loglikelihood; says Two log-likelihood curves with the same peak. The curve for 50 relays falls steeply on both sides, and the curve for 5 relays is much flatter.; credit Drawn by Claude in Python

## Log-likelihood
The natural logarithm of the likelihood function. It is a sum in place of a product, and it peaks at the same parameter value.

Example: Three independent readings with densities 0.1, 0.2 and 0.05 have likelihood 0.001 and log-likelihood ln 0.001 = −6.91.

Picture: m18-loglikelihood; says Two log-likelihood curves with the same peak. The curve for 50 relays falls steeply on both sides, and the curve for 5 relays is much flatter.; credit Drawn by Claude in Python

## Observed information
Minus the second derivative of the log-likelihood at its peak: how sharp the peak is. One over its square root is an approximate standard error.

Example: If the log-likelihood of a mean has second derivative −25 at its peak, the observed information is 25 and the standard error is 1/√25 = 0.2.

Picture: m18-loglikelihood; says Two log-likelihood curves with the same peak. The curve for 50 relays falls steeply on both sides, and the curve for 5 relays is much flatter.; credit Drawn by Claude in Python

## Monte Carlo simulation
Also: Monte Carlo method, Monte Carlo
Estimating a probability, a mean or another result by drawing random inputs many times and counting or averaging what happens.

Example: To find how often a bus misses a train, a Monte Carlo simulation draws a random travel time and a random departure 10 000 times and counts the misses.

Picture: m18-monte-carlo-error; says The running estimate of a failure probability wanders below 1000 draws and settles on the known answer as the draws grow.; credit Drawn by Claude in Python

## Random seed
The number that starts a computer's random-number formula. The same seed in the same program gives the same draws, so a result can be repeated.

Example: Two students start their simulations with the random seed 7 in the same program and get the same 1000 numbers.

## Tolerance stack
Also: tolerance stacks
The variation of a total length or a clearance that comes from adding the variations of the parts that make it up.

Example: Five washers of 2.00 mm, each with standard deviation 0.02 mm and independent, make a tolerance stack of 10.00 mm with standard deviation 0.02 × √5 = 0.045 mm.

## Bootstrap
Also: bootstrapping
A way to find the standard error or an interval of almost any statistic by drawing many new samples, with replacement, from the one sample you have. The values must be independent.

Example: A lab has 15 corrosion depths and wants an error for their median; the bootstrap draws thousands of new samples of 15 from those same depths.

Picture: m18-bootstrap-means; says A histogram of 10 000 bootstrap means, with dashed lines at 3.7 and 7.6 hours that mark the percentile interval.; credit Drawn by Claude in Python

## Resample
Also: resamples, resampling
A new sample of the same size, drawn with replacement from the values of the original sample.

Example: From the readings 4, 7 and 9, one resample is 7, 7, 4: three values, with the 7 drawn twice and the 9 not at all.

## Bootstrap standard error
Also: bootstrap standard errors
The standard deviation of a statistic over many resamples. It estimates how much the statistic would vary from one real sample to the next.

Example: If the medians of 2000 resamples have a standard deviation of 0.6 mm, the bootstrap standard error of the median is 0.6 mm.

Picture: m18-bootstrap-means; says A histogram of 10 000 bootstrap means, with dashed lines at 3.7 and 7.6 hours that mark the percentile interval.; credit Drawn by Claude in Python

## Percentile interval
Also: percentile intervals
A bootstrap interval made of percentiles of the resampled statistics: the 2.5th and the 97.5th for 95 %.

Example: Of 1000 bootstrap means in order, about 25 lie below 11.8 and 25 above 13.1, so the 95 % percentile interval is 11.8 to 13.1.

Picture: m18-bootstrap-means; says A histogram of 10 000 bootstrap means, with dashed lines at 3.7 and 7.6 hours that mark the percentile interval.; credit Drawn by Claude in Python
