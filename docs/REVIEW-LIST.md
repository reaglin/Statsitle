# Statistics+ — what is waiting for Ron

One list of everything that needs Ron (or a tester) before it moves on, newest first. Each item points to its plan row in
`docs/DEVELOPMENT-PLAN.md`; an item closes with Ron's words and the date. Started 2026-12-01 (the readiness round); the
older ⚠️ rows of phases 6–17 were passed in Ron's rounds 2026-11-23, 23b and 23c and are not repeated here.

## Open

| # | Since | What | Plan |
|---|---|---|---|
| 8 | 2026-12-30 | **4.0.0 on Learning Core 4.0.3**: hand-test round "4.0.0" (9 steps, 15 minutes; it replaces round 3.6.1). The question in step 9: is the Module 1 writing right for this book? The other modules follow it | X.1–X.10 |
| 6 | 2026-12-22 | **3.6.1 on Learning Core 3.6.6**: hand-test round "3.6.1" on `manual-test\Statistle.exe` (the picture, the Course button, quizzes, report totals); the 3.6.1.0 msixupload waits for this review. And a decision: move the Course to the core's `MarkdownView` (U.3)? | "3.6.1 on Learning Core 3.6.6" U.3, U.6 |
| 5b | 2026-12-19 | In active review: picture paired-windows, website question 1 (`docs/review-questions.json`). **Fair quiz answers**: 146 questions rebalanced so the longest option no longer gives the answer away (longest 130 → 52, glaring 57 → 0); read a module check if you wish | Quiz-fair, VIS-001-review |
| 5 | 2026-12-19 | **Astra review + Neon images**: the paired-windows picture on 10.2 with its films A/B paragraph, the Course button naming the lesson after Open in the Workbench, m2-check q10 rebalanced | plan "Astra review + Neon images (2026-12-19)" |
| 1 | 2026-12-01 | **Hand-test round 2026-12-01** (`docs/MANUAL-TESTING.md`, parts BA–BF) on `manual-test\Statistle.exe` 2.2.0: the path hiding to the left, Fold the parts, the Go menu, feedback about a page, the Print tab, the courses table on each module page, 1280 × 720 | RR.6, W.8, W.10–W.14 |
| 2 | 2026-12-01 | **The outcome mapping** (`docs/OUTCOMES.md`, *How the outcomes meet the statewide course guides*; written in `tools/outcome_guides.py`): EGN3443 and STA2023 mapped; is each judgment fair? The gaps (EGN3443 optional 3 advanced reliability, optional 5 Bayesian; thin: 4, 12, 13, 14) are left to the instructor and to Part II | W.13 |
| 3 | 2026-12-01 | **Hand-test round 2026-12-01b: Module 15** (`docs/MANUAL-TESTING.md`, parts CA–CF) on `manual-test\Statistle.exe` 2.2.0: Part II's pilot, Advanced Regression and Experimental Design, and its Workbench analyses (Nonlinear regression, Two-level factorial design; terms, the partial F-test and the stationary point in Multiple regression). Then: does Module 15 ship with 2.2.0? | P.2 |
| 4 | 2026-12-01 | **STA3032 mapped** (its guide published 2026-12-01): the third column of every module's courses table; is each judgment fair (`docs/OUTCOMES.md`, `tools/outcome_guides.py`, `EGN_TO_STA3032` and its exceptions)? | P.2d |
| 4a | 2026-12-01 | **The generated R of the new analyses has not been run** (no R on the building machine; said in 2.2.0's testers' notes): run `$env:STATISTLE_REQUIRE_R=1; dotnet test tests/Statistle.Tests --filter "FullyQualifiedName~CodeGenerationTests"` where R is installed | P.2a |
| 5 | 2026-12-01 | **WACK and upload 2.2.0.0**: `artifacts\Statistle_2.2.0.0_x64_bundle.msixupload` (78.3 MB, built 2026-12-01, family name checked) — elevated `packaging/run-wack.ps1`, then upload it in a new submission on Statistics+ in place of 2.1.0's package; Claude then enters the listing, screenshots (`resources/images/store/screenshots-2.2/`) and notes and submits. No add-ons | S.7, S.8 |
| 6 | 2026-11-11 | **Q15**: rename the GitHub repository `reaglin/Statsitle` to `Statistle` if wanted (GitHub redirects the old address; the local remote is then updated). Not a D4 default: left open | Q15 |
| 7 | 2026-11-24 | Try Help ▸ Check for a new version in the Store-installed copy | R.6 |

## Closed

| # | Closed | What | Ron's words |
|---|---|---|---|
| C1 | 2026-12-01 | Ron's decisions of 2026-12-01 that touch this book: **D3** (release with what is written, the rest "in development"), **D4** (accept every recorded default: Statistics+ has none in its plan to close), **D7** (Part II starts with Module 15, the pilot) | "Ron, 2026-12-01: accepted" (`PLUSBOOK-READINESS.md`) |
| C2 | 2026-12-01 | The portfolio CLAUDE.md's question on Statistle's privacy wording ("makes no network connections … checks for updates"): settled by F.3, the live privacy page's *Network use* section names Check for a new version, Help on the web and About's links | F.3 (live 2026-11-23) |
