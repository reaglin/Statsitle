# Statistics+ — what is waiting for Ron

One list of everything that needs Ron (or a tester) before it moves on, newest first. Each item points to its plan row in
`docs/DEVELOPMENT-PLAN.md`; an item closes with Ron's words and the date. Started 2026-12-01 (the readiness round); the
older ⚠️ rows of phases 6–17 were passed in Ron's rounds 2026-11-23, 23b and 23c and are not repeated here.

## Open

| # | Since | What | Plan |
|---|---|---|---|
| 1 | 2026-12-01 | **Hand-test round 2026-12-01** (`docs/MANUAL-TESTING.md`, parts BA–BF) on `manual-test\Statistle.exe` 2.2.0: the path hiding to the left, Fold the parts, the Go menu, feedback about a page, the Print tab, the courses table on each module page, 1280 × 720 | RR.6, W.8, W.10–W.14 |
| 2 | 2026-12-01 | **The outcome mapping** (`docs/OUTCOMES.md`, *How the outcomes meet the statewide course guides*; written in `tools/outcome_guides.py`): EGN3443 and STA2023 mapped; is each judgment fair? The gaps (EGN3443 optional 3 advanced reliability, optional 5 Bayesian; thin: 4, 12, 13, 14) are left to the instructor and to Part II | W.13 |
| 3 | 2026-12-01 | **STA3032** (Probability and Statistics for Engineers, 5 schools) has no statewide guide: requested on floridacourserepo.com 2026-12-01. When it is published, add it to `tools/outcome_guides.py` | W.13 |
| 4 | 2026-12-01 | **Part II's pilot, Module 15 · Advanced Regression and Experimental Design** (D7), written after this round; Part II stays "in development" in the book and on the site until then | P.2 |
| 5 | 2026-12-01 | **No Store package yet**: after Ron confirms the book is ready, build 2.2.0's `.msixupload`, WACK, submit | RR.7 |
| 6 | 2026-11-11 | **Q15**: rename the GitHub repository `reaglin/Statsitle` to `Statistle` if wanted (GitHub redirects the old address; the local remote is then updated). Not a D4 default: left open | Q15 |
| 7 | 2026-11-24 | Try Help ▸ Check for a new version in the Store-installed copy | R.6 |

## Closed

| # | Closed | What | Ron's words |
|---|---|---|---|
| C1 | 2026-12-01 | Ron's decisions of 2026-12-01 that touch this book: **D3** (release with what is written, the rest "in development"), **D4** (accept every recorded default: Statistics+ has none in its plan to close), **D7** (Part II starts with Module 15, the pilot) | "Ron, 2026-12-01: accepted" (`PLUSBOOK-READINESS.md`) |
| C2 | 2026-12-01 | The portfolio CLAUDE.md's question on Statistle's privacy wording ("makes no network connections … checks for updates"): settled by F.3, the live privacy page's *Network use* section names Check for a new version, Help on the web and About's links | F.3 (live 2026-11-23) |
