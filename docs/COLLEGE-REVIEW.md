# Statistics+ college review

December 16, 2026 · Local branch `codex/college-review` · Starting commit `92e6107` · Content 0.1.0 · LearningCore 3.4.4

Added a catalog and course-page tab with Ctrl+7. Corrected duration totals and removed an ambiguous glossary alias. Modules 16–18 remain future outlines.

## Resources

The [catalog](resources.json) and [reading guide](RESOURCES.md) contain 25 entries. The app loads `content/egn3443/resources.json`. Update both JSON files together and regenerate the guide when adding sources. Checks use the readings attached to their covered lessons. This is a college course. Keep the Resources and Reference tabs distinct and omit K–12 Standards.

## Evidence

The solution built without warnings. Standard content validation and catalog verification passed. The targeted test run passed 12 tests. The resource panel probe checked whole-book results, filtering, item scope and module navigation using the built content. All 22 populated modules and 149 listed items returned resources. The quiz register contains 430 question records. These counts exclude unlisted packages and modules without items.

The workspace evidence is in `CODEX_REVIEW/College`. See `Statsitle.topics.csv`, `Statsitle.questions.csv`, `Statsitle.confirm` and `egn3443.png`. This pass checked the content structure, quiz data and selected teaching examples. It did not independently solve every question, reproduce every prior issue or test every window. Earlier review notes remain separate.

## Release checks

The strict check returned 23 findings. It flagged 22 draft modules, 0 shared example and exercise IDs, 0 outcomes missing from the module quiz and 1 quizzes with a possible answer-length cue. Preserve course review status until the remaining decisions are recorded.

<details>
<summary>Strict check details</summary>

```text
modules/00-start-here/module.md: module is still marked status: draft (release gate requires status: ready).
modules/01-statistics-for-engineers/module.md: module is still marked status: draft (release gate requires status: ready).
modules/02-descriptive/module.md: module is still marked status: draft (release gate requires status: ready).
modules/03-probability/module.md: module is still marked status: draft (release gate requires status: ready).
modules/04-discrete/module.md: module is still marked status: draft (release gate requires status: ready).
modules/05-continuous/module.md: module is still marked status: draft (release gate requires status: ready).
modules/06-sampling/module.md: module is still marked status: draft (release gate requires status: ready).
modules/07-estimation/module.md: module is still marked status: draft (release gate requires status: ready).
modules/08-hypothesis/module.md: module is still marked status: draft (release gate requires status: ready).
modules/09-two-sample/module.md: module is still marked status: draft (release gate requires status: ready).
modules/10-two-sample-testing/module.md: module is still marked status: draft (release gate requires status: ready).
modules/11-regression/module.md: module is still marked status: draft (release gate requires status: ready).
modules/12-multiple-regression/module.md: module is still marked status: draft (release gate requires status: ready).
modules/13-validating-regression/module.md: module is still marked status: draft (release gate requires status: ready).
modules/14-anova/module.md: module is still marked status: draft (release gate requires status: ready).
modules/15-advanced-regression/module.md: module is still marked status: draft (release gate requires status: ready).
modules/19-biology-medicine/module.md: module is still marked status: draft (release gate requires status: ready).
modules/20-business-economics/module.md: module is still marked status: draft (release gate requires status: ready).
modules/21-environmental-earth/module.md: module is still marked status: draft (release gate requires status: ready).
modules/22-social-sciences/module.md: module is still marked status: draft (release gate requires status: ready).
modules/23-data-science/module.md: module is still marked status: draft (release gate requires status: ready).
modules/24-sports/module.md: module is still marked status: draft (release gate requires status: ready).
quizzes/m1-check.json: longest-option bias detected (4/7 = 57% of check keys are strictly the longest option; limit is 50%).
```

</details>
