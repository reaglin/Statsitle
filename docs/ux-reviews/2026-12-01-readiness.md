# UX review — the readiness round (2026-12-01)

Cognitive walkthrough + Nielsen heuristics (`ux-reviewer`, from source) of what changed in this round: W.8 (the path hides to the
left), W.11 (Fold the parts), the Go menu, W.10 (Send feedback about this page), W.12 (the Print tab), W.13 (the courses table on each
module page), W.14 (help stepping aside at 1280 × 720), and the help and 0.1 texts. **0 Critical, 3 Major, 9 Minor — all fixed or
answered below.**

## Major

| # | Finding | Fix |
|---|---|---|
| 1 | "Send _feedback…" on the My notes tab took Alt+F from the File menu | Now **Send feedbac_k…** (Alt+K) |
| 2 | Help stepping aside in a narrow window said nothing | A status line says so and points to the Help (F1) strip; the help panel's *Room on the screen* and 0.1 say it |
| 3 | F2 worked only with the focus inside the Course | F2 is bound on the window too: in the Course it hides or shows the path, in the Workbench the status line says to press Course first |

## Minor

| # | Finding | Fix |
|---|---|---|
| 4 | Fold the parts' status line said "PlusBook Tools and the modules only" | "PlusBook Tools, Start here and the book's parts, all folded"; its help text says "a part or module" |
| 5 | "(it stays open; …)" read as the parts staying open; three tooltips differed | One tooltip everywhere: "…so the list shows only the book's parts. The list stays on screen; to hide the whole list, use ◂ Hide menu or F2" |
| 6 | Go ▸ Fold the parts with the path hidden reported what "the path shows" | It says the parts are folded for when the path is shown (F2) |
| 7 | Help hid itself again after the learner opened it in a narrow window | Once the learner opens or hides help, the width no longer moves it while Statistics+ is open |
| 8 | With the path hidden, the "Not signed in" banner hides too | The Menu (F2) strip's tooltip adds "Not signed in: your progress is not kept (Learner ▸ Sign in)" |
| 9 | The feedback status line said the form opened even when the browser did not | It says the browser did not open and gives the address |
| 10 | Print placeholders said "on the Learn tab" for figures that may be on the Example tab | "(drawn in Statistics+)" |
| 11 | Printed "Work out" blanks gave no unit or precision; a data table with row names had an empty first heading | Each blank names its unit and the decimals the Exercise tab asks for; the heading is "Row" |
| 12 | The help calls the course "EGN3443, Probability and Statistics for Engineers" while the table uses the statewide guide's title | Not changed: the table's titles are the statewide guides' names (`docs/OUTCOMES.md` says so), and the site's *The courses it follows* names both; ⚠️ Ron may prefer a line under the table, which the Learning Core draws |

## Notes taken

- 0.1 now says **Menu (F2)** (as the strip), names the Go menu, and "Use the first four in order; My notes and Print whenever you like".
- Go ▸ Show or hide help's tooltip says it is the same as Help ▸ Help for this screen (F1).
- An orphaned doc comment in `MainWindow.Course.cs` was put back on its method.

## For Ron to judge by eye (the review cannot see the running window)

The Hide menu bar's lavender (#E4DCF4) against the path's (#F2EEFA), its hover and focus line; the Menu (F2) strip's width and rotated
words beside the Help (F1) strip; the feedback box's height on the My notes tab at 720 pixels; how long the Print tab takes to open for a
large module; the courses table at a narrow width. These are steps BA, BB, BC, BD and BE of the hand-test round 2026-12-01.
