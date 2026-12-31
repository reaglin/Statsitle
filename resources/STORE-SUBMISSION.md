# Statistics+ (Statistle) — Microsoft Store submission

Everything Partner Center asks for that is not listing copy. Listing text is in
`STORE-LISTING.md`; the privacy policy is `PRIVACY-POLICY.md`; licence text is
`TERMS-OF-USE.md`; the reserved identity is in `STORE-IDENTITY.md`; upload images are in
`images/store/`.

Modelled on SMADA's `resources/STORE-SUBMISSION.md` — the two apps are the same kind of
offline desktop calculator on the same Partner Center account, so most answers are identical.

## Where each item stands — 4.0.0, an update on Learning Core 4.0.5 (2026-12-31)

An update of the live 3.6.0 (Ron, 2026-12-31: Day 1 of the version 4 releases). Same identity; whole book free, no add-ons.

| Item | Status |
|---|---|
| Version | ☑ 4.0.0 (`StatistleVersion`; `AppxManifest.xml` 4.0.0.0; content manifest) |
| Every module in the v4 writing; `--v4` and strict 0 problems; fair quizzes; 834 tests pass | ☑ 2026-12-31 |
| Accuracy audit (Neon, Astra; every finding checked by Claude) | ☑ 2026-12-31: all 24 modules (16–18 after they were written the same day) |
| Listing copy and notes for certification | ☑ `STORE-LISTING.md`, and below |
| Screenshots | ☑ 2026-12-31: `resources/images/store/screenshots-4.0/` |
| `.msixupload` | ☑ 2026-12-31: `artifacts\store-4.0.0\Statistle_4.0.0.0_x64_bundle.msixupload` (102,592,188 bytes), with Modules 16–18 and About Outcomes; read back: identity, 4.0.0.0, all 896 content files the same as the book's, no debug files. 834 tests pass. (The 09:21 package without Modules 16–18 is in `artifacts\superseded\`.) |
| WACK, upload, the word to submit | ☑ 2026-12-31: Ron (WACK PASS 12:39, on the 11:57 package) |
| The rest of the submission | ☑ 2026-12-31: listing, What's new, 20 features, ten screenshots, testing information; read back after saving. **Submitted (Submission 5), in certification** |
| When it is live | ☐ site page, `apps.json`, tag `v4.0.0` |

## Where each item stands — 3.6.0, an update on Learning Core 3.6.3 (2026-12-18)

Ron, 2026-12-18: two PlusBook updates a day by download priority, Statistics+ first; a book's major.minor is its Learning Core's
(core 3.6.x → book **3.6.0**, package **3.6.0.0**). 2.1.0 is live (2026-11-24); **2.2.0 was submitted 2026-12-02 — ⚠️ check in
Partner Center whether it is live** (`RELEASES.md` still says in certification). 3.5.0 (2026-12-16, Learning Core 3.6.1) was never
packaged or submitted, so 3.6.0 carries everything since 2.2.0. Same identity `DeanEaglin.statistle`; whole book free, **no add-ons**.

| Item | Status |
|---|---|
| Version | ☑ 2026-12-18: **3.6.0** (`StatistleVersion`; `AppxManifest.xml` 3.6.0.0; content manifest version and minimumAppVersion 3.6.0) |
| Learning Core | ☑ 2026-12-18: **3.6.3** (Core, Wpf, Reports.Pdf). 3.6.2–3.6.3 changed only the core's `QuizView` and `PlusBookWindow` (quiz figures); Statistics+ has its own window and quiz view, so nothing in the book had to change |
| Tests and content checks | See plan T.2 (counts and date there) |
| `.msixupload` | See plan T.3: `artifacts\store\Statistle_3.6.0.0_x64_bundle.msixupload` |
| Listing copy | ☑ 2026-12-18: `STORE-LISTING.md` — What's new in 3.6, Every topic (the new tabs), two features, Privacy (the contributions read) |
| Screenshots | See plan T.4 |
| Privacy policy | ⚠️ `https://softwareplus.ai/statistle/privacy/` does not yet name the **contributions read** (the book reads `softwareplus.ai/statistle/contributions.json` when online; plan W.22 says "deployed with the release"). Add the section (as the other books') and deploy with the release |
| Certification notes | ☑ 2026-12-18: below, updated for 3.6.0 (the new tabs, the contributions read, the PlusBook-family paragraph) |
| WACK | ⚠️ **Ron**, elevated: `./packaging/run-wack.ps1 -Package artifacts\store\Statistle_3.6.0.0_x64.msixbundle` |
| Upload | ☑ 2026-12-18 by Ron: submission 4 on Statistics+ (9MV608S7M9X6), 3.6.0.0 validated |
| The rest of the submission | ☑ 2026-12-18 by Claude in Chrome on Ron's word: description, What's new, features 5 and 19, the ten screenshots replaced with `screenshots-3.6` (sizes checked) and captions 1, 2, 4 updated, Additional Testing Information replaced; **submitted for certification 2026-12-18** (submission 4) |

**Testers' notes for 3.6.0:** as for 2.2.0 below (the generated R of the newer analyses has never been run; REVIEW-LIST 4a). New since
2.2.0: Learn, Example, Laboratory, Exercise, Review in flow order with Next/Previous; the Laboratory is "–" in every item (the book has
none of its own; instructors may contribute); Review sums the item up; Resources; Feedback with Contribute…; Ctrl+3 Laboratory and
Ctrl+4 Exercise (swapped from 2.2's order), Ctrl+9 Print, Ctrl+Shift+F Feedback; Neon's splash. Ron's hand-test round "3.6.0" in
`docs/MANUAL-TESTING.md`.

## Where each item stands — 2.2.0, an update of the live 2.1.0 (plan phase S, 2026-12-01)

2.1.0 is live (tag `v2.1.0`). 2.2.0 is an ordinary update of the same product: same identity `DeanEaglin.statistle`, Product
name Statistics+, package version **2.2.0.0** (higher than the live 2.1.0.0; not 2.0.0, which the Store would refuse). The
whole book is free; **no add-ons** (nothing to create in Partner Center).

| Item | Status |
|---|---|
| Version | ✅ **2.2.0** (`StatistleVersion`; manifest 2.2.0.0; About and the feedback address say 2.2.0) |
| Learning Core | ✅ 1.40.1, the newest in `C:\nuget-local` (no AI Manager: Statistics+ has no AI) |
| Tests and content checks | See plan S.1 (counts and date there) |
| `.msixupload` | See plan S.2: `artifacts\Statistle_2.2.0.0_x64_bundle.msixupload`, its size and the family name checked against `DeanEaglin.statistle_xs303fgqvwdg8` |
| Listing copy | ✅ `STORE-LISTING.md` rewritten for 2.2.0 (Part II begun, the Print tab, the course tables, What's new in 2.2) |
| Screenshots | See plan S.3: `images/store/screenshots-2.2/`, the order and captions at the end of `STORE-LISTING.md` |
| Privacy policy | ✅ `https://softwareplus.ai/statistle/privacy/` (page feedback added 2026-12-01, RR.7); unchanged URL |
| Certification notes | ✅ Below, updated for 2.2.0 (Module 15, the Print tab) |
| WACK | ⚠️ **Ron**, elevated: `./packaging/run-wack.ps1` (it picks the newest `.msixbundle`, the 2.2.0 one) |
| Upload | ⚠️ **Ron**: a new submission on the product, Packages: remove 2.1.0's, upload 2.2.0's |
| The rest of the submission | ⚠️ **Claude**, after the upload: listing text, What's new, screenshots, certification notes; submit |

**Testers' notes for 2.2.0** (what is not yet checked, for Ron and testers): the **R** that the Workbench writes for the new
analyses (Nonlinear regression, Two-level factorial design, built terms and the partial F-test in Multiple regression) **has
never been run**: R is not installed on the building machine (`docs/REVIEW-LIST.md` 4a; run
`$env:STATISTLE_REQUIRE_R=1; dotnet test tests/Statistle.Tests --filter "FullyQualifiedName~CodeGenerationTests"` where R is
installed). The generated Python for them is run by the cross-check and agrees. Module 15 is Part II's pilot (status draft) and
waits for Ron's round 2026-12-01b (parts CA–CF); Modules 16–18 show "In development".

## Where each item stands — 2.1.0, the first release as Statistics+ (plan R.1–R.6)

1.0.0 is live (Store ID 9MV608S7M9X6, https://apps.microsoft.com/detail/9MV608S7M9X6, public). **2.0.0 was never
submitted**: Partner Center's submission 2 (a draft from 2026-11-12) holds `Statistle_2.0.0.0_x64_bundle.msixupload`. 2.1.0
replaces it in that same draft: its package version 2.1.0.0 is higher than both, so nothing clashes. 2.1.0 is an **update of
the same product**: same identity, Product name Statistics+.

| Item | Status |
|---|---|
| Name Statistics+ on this product | ✅ Moved by Ron 2026-11-12 (Manage app names) |
| Manifest | ✅ `DisplayName` and the tile's `ShortName` are Statistics+; identity unchanged; Version 2.1.0.0 |
| Version | ✅ **2.1.0** (`StatistleVersion`), higher than the live 1.0.0 and the draft's 2.0.0 |
| Privacy policy | ✅ `https://softwareplus.ai/statistle/privacy/`, with "Feedback you send" (live 2026-11-23, plan F.3) |
| `runFullTrust` justification and certification notes | ✅ Below, updated for 2.1.0 (Send feedback, the start screen's sections) |
| Store assets | ✅ The "+" icon, tiles and listing images from 2026-11-12 (unchanged) |
| Hand-test rounds 2026-11-23, 23b, 23c | ✅ Ron, 2026-11-23: *"Excellent work, tests well."* |
| Release build and tests | ✅ 2026-11-23: Release build, 752 tests green, the content validator clean |
| `.msixupload` | ✅ Built 2026-11-23: `artifacts\Statistle_2.1.0.0_x64_bundle.msixupload` (78.1 MB; 696 course files inside, Part III's Modules 19–24 among them); family name derived from the built manifest = `DeanEaglin.statistle_xs303fgqvwdg8`; the staged program starts as "Statistics+ — Untitled" (2.1.0.0) and closes |
| Listing copy | ✅ `STORE-LISTING.md`, rewritten for 2.1.0 (three parts, My notes, Glossary, Course Links, the new window, What's new) |
| Screenshots | ✅ 10 at 1600 × 1000 in `images/store/screenshots-2.1/` (the order is in `STORE-LISTING.md`) |
| WACK | ✅ Ron ran it 2026-11-23 on 2.1.0.0: **overall PASS, 23 of 24** (only Blocked executables, optional; `artifacts/wack-report.xml`) |
| Submit | ✅ **Submitted for certification 2026-11-23** (Partner Center submission 2): Ron uploaded the 2.1.0 package; Claude entered the listing (description, What's new, short description, 19 features, Developed by), the 10 screenshots in order and the certification notes, checked the privacy URL, deployed softwareplus.ai/statistle and submitted. The search keywords were left as they were in Partner Center |

## The Partner Center account

| | |
|---|---|
| Sign-in | ron.eaglin@gmail.com |
| Publisher display name | **Dean Eaglin** |
| Publisher ID | `CN=E88392BA-A722-4B3A-8372-04403A55AA63` — per account, the same as SMADA's |
| Other apps | https://apps.microsoft.com/search/publisher?name=Dean+Eaglin |

## Building the submission package

```powershell
./packaging/make-msixupload.ps1 `
    -IdentityName 'DeanEaglin.statistle' `
    -Publisher    'CN=E88392BA-A722-4B3A-8372-04403A55AA63'
```

Note the **lower-case `s`** in `DeanEaglin.statistle` — that is what was reserved, and the
identity cannot be changed after the product is created.

The package is deliberately **unsigned**: the Store re-signs every submission with the
certificate it issues and rejects one signed with a local certificate.

Output, in `artifacts/`:

| File | Upload |
|---|---|
| `Statistle_<version>_x64_bundle.msixupload` | **This is the file Partner Center wants** |
| `Statistle_<version>_x64.msixbundle` | Inside the upload; kept for WACK and sideload testing |
| `Statistle_<version>_x64.appxsym` | Inside the upload; symbols for crash reports |

Version comes from `StatistleVersion` in `Directory.Build.props`; the Store reserves the fourth
part, so it is forced to 0. **Every submission needs a higher version than the last.**

Verify a build by deriving its package family name from the built manifest — SHA-256 of the
UTF-16 publisher string, first 8 bytes, base32 over `0123456789abcdefghjkmnpqrstvwxyz` — and
checking it equals `DeanEaglin.statistle_xs303fgqvwdg8`. A typo or case error in either half of
the identity breaks that match, which is a stronger check than reading the values back.

## `runFullTrust` justification

Paste into *Submission → Product declarations → notes*, and into the certification notes:

> Statistics+ (formerly Statistle) is a Win32 desktop application (WPF on .NET 10) distributed as an MSIX package. The
> `runFullTrust` restricted capability is required for any desktop application packaged this way. Statistics+ uses it
> only to run as an ordinary desktop process: it reads its own lessons from the package, keeps each learner's progress
> in `C:\ProgramData\Statistle\Learners` (shared by every account on the computer, since several students use one lab
> computer, each with a PIN-locked file of their own), and reads and writes the user's own files through standard
> Windows file dialogs — `.statistle` projects, PDF progress reports, and exported PDF, HTML, text, CSV, Python and R
> files, by default under `Documents\Statistle`. It does not access other applications' data, does not require
> administrator rights, installs no drivers or services, and collects no user data. It goes online only when the user
> asks: Check for a new version asks the Microsoft Store (`Windows.Services.Store`), and Help on the web, Send feedback
> and the About links open a page in the browser.

## Age rating (IARC questionnaire)

Statistics+ is a statistics course and calculator. The expected answers, all negative, give **3+ / Everyone**:

| Question area | Answer |
|---|---|
| Violence, fear, sexual content, profanity, drugs, gambling | None |
| In-app purchases | None |
| User-to-user interaction, chat, user-generated content sharing | None |
| Collects or shares personal information | No |
| Shares the user's location | No |
| Displays advertising | No |
| Unrestricted internet access | No — it goes online only when the user asks (Check for a new version asks the Microsoft Store; web help and About links open the browser) |

## Product declarations

| Declaration | Answer |
|---|---|
| Allows purchases outside the Microsoft commerce engine | No |
| Tested to meet accessibility guidelines | **No** — leave unchecked; Statistics+ has not been through a formal accessibility test |
| Depends on non-Microsoft drivers or NT services | No |
| Can run on Windows in S mode | No — a `runFullTrust` desktop app cannot |
| Contains cryptography | **Yes** (new in 2.0): .NET's own AES locks each learner's progress file with their PIN, and ECDSA signs progress reports so an instructor can check them. Standard mass-market encryption protecting the user's own data, which the export rules exempt; confirm it is limited to authentication, data integrity and the protection of the user's own files (as PLC+) |

**Notes for certification** (Partner Center's *Additional Testing Information* page):

> Statistics+ (formerly Statistle) requires no account, sign-in with us, purchase or network connection.
> (Check for a new version asks the Microsoft Store, and only when chosen. When the computer is online, the Course reads the
> list of instructors' contributions from `https://softwareplus.ai/statistle/contributions.json`; nothing is sent, and offline
> it uses the copy bundled in the package.)
>
> **One of a family of textbooks, each a different course.** Statistics+ is one of the PlusBooks, a series of course
> textbooks published as separate programs, one per college course. The books share one learning engine, so their windows
> look alike, but each holds an entirely different course: its own lessons, questions, figures, tools and course guides.
> Statistics+ is the probability and statistics book for engineers (EGN3443, STA2023, STA3032), with its own statistics
> Workbench that calculates every analysis and writes the Python and R that reproduce it.
>
> **How to try it.** The first screen is in sections. Open **Who is learning?** (choose its name), press **New
> learner**, type any name and a 4-digit PIN, and keep or skip the recovery code. The Course opens: PlusBook Tools and
> the book's three parts on the left, help on the right. Open **Part I** and **Module 2**, and choose an item. Its tabs,
> in three colored groups: Learn (a lesson), Example (change the values and the figure redraws), Exercise (type an answer and press Check my answers; the program checks
> it against the value it calculates), Laboratory (a short writing lab: it is saved for the instructor to read and is not
> graded), Review; Reference, Resources (links to free readings); My notes, Feedback, Print. **Next ▸** and
> **◂ Previous**, at the top right and at the foot of the learning tabs, go through every page, example and question and on to the next item.
> Each module has its own Glossary and an Outcomes page, on the left under the module. **Part III** holds
> applications in six fields (for example Module 24 · Sports). **Part II** is advanced statistics, Modules 15 to 18;
> Modules 16 to 18 show their analyses in Python and R, which the student runs outside the book. The **Print** tab (Ctrl+9) shows the
> open item's whole module as text, with Print and Save buttons. The Workbench (the strip at the top, or "Just the
> Workbench" in **Course Tools** on the first screen, no sign-in) is the statistics calculator: open a sample project from
> File > Open, or add a Data table and an analysis from the left rail; every analysis has an Instructions tab and a Code
> tab with the Python and R.
>
> **Files.** Learners' progress files go to `C:\ProgramData\Statistle\Learners`, shared by every account on a lab
> computer; user projects and exports to `Documents\Statistle`; recovery autosave to `%LOCALAPPDATA%\Statistle`.
> Nothing is written beside the executable.
>
> **Launching other programs.** Statistics+ calls ShellExecute only to open a page in the user's default browser
> (a generated report or instructions page as HTML, from a file it has just written to the temporary folder, or
> Help on the web, Help > Send feedback and Feedback > Contribute…, which open forms on softwareplus.ai, and the About links), to open
> the user's own e-mail program with a message when the learner
> chooses Send to my instructor (the learner presses Send; the program sends nothing), and to show a saved report in
> File Explorer. It launches no other process, installs no service or driver, and does not run the Python or R it
> generates — that code is text for the user to copy.

## Pricing and availability

| Field | Value |
|---|---|
| Base price | **Free** |
| Free trial | None |
| Markets | All |
| Visibility | Public — available and discoverable |
| Device families | Windows 10/11 desktop, x64 |
| Publish date | As soon as it passes certification |

## System requirements

| | |
|---|---|
| OS | Windows 10 version 2004 (build 19041) or later — the manifest's `MinVersion`. Windows 11 supported |
| Architecture | x64 |
| Disk | ~250 MB (self-contained; it carries the .NET runtime, so no prerequisite install) |
| Memory | 4 GB recommended |
| Graphics | No special requirement; plots render through ScottPlot on the CPU |

## WACK

```powershell
./packaging/run-wack.ps1
```

It picks the newest `.msixbundle` in `artifacts/`, prompts for elevation, and prints the
pass/fail summary; the full report lands in `artifacts/wack-report.xml`.

**Do not call `appcert.exe` directly.** It is manifested `requireAdministrator`, so from a normal
prompt Windows either refuses it or spawns an elevated console that closes the instant it exits —
and an elevated console starts in `C:\Windows\System32`, where a relative package path does not
resolve, so appcert fails immediately and the window disappears before the error can be read.

**What SMADA's run found, and what was done about it here in advance:**

| SMADA's finding | Statistle |
|---|---|
| `App resources` — logo images over 204800 bytes | Pre-empted. `make-store-assets.ps1` writes every package asset under the cap, quantising 256 → 128 → 64 → 32 only as far as it must. All 68 assets are clear |
| `DPIAwarenessValidation` — no DPI declaration | Pre-empted. `src/Statistle.App/app.manifest` declares `PerMonitorV2` and `asInvoker` |
| `Blocked executables` — process-launch APIs | Expect the same optional FAIL. Almost all of it is inside Microsoft's own runtime, which a self-contained deployment must carry; Statistle's own contribution is the browser launch described in the certification notes above. It did not stop SMADA passing overall |

### Result — 2026-09-09, on 1.0.0

**OVERALL PASS, 23 of 24.** Both pre-emptions held: `App resources` and
`DPIAwarenessValidation` passed first time, where SMADA had to be fixed and rebuilt.

The one FAIL is `Blocked executables`, optional, 49 messages — the same finding SMADA
passed overall with. Three name Statistle's own binaries:

| Message | What it is |
|---|---|
| `Statistle.App.exe` … `ShellExecuteW`, `Statistle.App.dll` … `Process.Start` | Opening a generated report or instructions page in the browser. Legitimate for a `runFullTrust` desktop app; this test targets sandboxed UWP |
| `Statistle.Core.dll contains a blocked executable reference to "reg"` | **A false positive.** The scan matches blocked executable names as substrings. `Statistle.Core.dll` contains no `reg.exe` string and no process-launching API at all — checked — and the only words containing "reg" are `regression`, `region` and `Regular` |

The rest of the run makes the substring behaviour plain: it also reports `CsI`, `dNX`, `CDb` and `rEg` inside `System.Private.CoreLib.dll`, `System.Text.RegularExpressions.dll` and `PresentationFramework.dll`. The certification notes above already describe the browser launch, so a reviewer meeting this has the explanation in front of them.

WACK is not a gate on submission — Store certification runs its own equivalent — but a local
pass avoids a failed round trip.

## Submission order — 3.6.0

1. ~~Version 3.6.0, Learning Core 3.6.3, tests and strict check, the package, listing~~ — Claude, 2026-12-18 (plan T).
2. **Ron:** hand-test round "3.6.0" on `manual-test\Statistle.exe` 3.6.0.
3. **Ron:** check in Partner Center whether 2.2.0 went live; WACK, elevated: `./packaging/run-wack.ps1 -Package artifacts\store\Statistle_3.6.0.0_x64.msixbundle`.
4. **Ron, in Partner Center:** a new submission on Statistics+ (9MV608S7M9X6); Packages: remove the earlier package, upload
   `artifacts\store\Statistle_3.6.0.0_x64_bundle.msixupload`.
5. Privacy page: the contributions section added and deployed (`SoftwarePlus\deploy.ps1` only).
6. **Claude:** Store listings → English: description, features and What's new from `STORE-LISTING.md`; screenshots; certification
   notes above; submit with Ron's word. No add-ons. `RELEASES.md` In certification.
7. Once live: tag `v3.6.0`; `RELEASES.md` Live; the site says 3.6.

## Submission order — 2.2.0

1. ~~Version 2.2.0, Learning Core 1.40.1, tests, the package, listing, screenshots, the site~~ — Claude, 2026-12-01 (plan S).
2. **Ron:** hand-test rounds 2026-12-01 (BA–BF) and 2026-12-01b (CA–CF) on `manual-test\Statistle.exe` 2.2.0.
3. **Ron:** WACK, elevated: `./packaging/run-wack.ps1`.
4. **Ron, in Partner Center:** start a new submission on Statistics+ (9MV608S7M9X6); Packages: remove
   `Statistle_2.1.0.0_x64_bundle.msixupload`, upload `artifacts\Statistle_2.2.0.0_x64_bundle.msixupload`.
5. **Claude:** Store listings → English: the short description, description, features, What's new and search terms from
   `STORE-LISTING.md`; the screenshots from `images/store/screenshots-2.2/` in its order; certification notes above; submit.
   No add-ons. Update `RELEASES.md` (In certification) and deploy `softwareplus.ai/statistle`.
6. Once live: tag `v2.2.0`; `RELEASES.md` Live; the site says 2.2 on the Store.

## Submission order — 2.1.0

1. ~~Name, privacy page (with Feedback you send), version 2.1.0, manifest, listing copy, screenshots~~ — done (plan R).
2. ~~Ron's hand-test rounds 2026-11-23, 23b and 23c~~ — passed (Ron, 2026-11-23).
3. ~~The `.msixupload`~~ — built 2026-11-23 (above).
4. **Ron:** WACK, elevated: `./packaging/run-wack.ps1` (it picks the newest `.msixbundle`, the 2.1.0 one).
5. **Ron, in Partner Center, on the existing product, in the draft submission 2:**
   - Packages: remove `Statistle_2.0.0.0_x64_bundle.msixupload` and upload `artifacts\Statistle_2.1.0.0_x64_bundle.msixupload`.
   - Store listings → English: Product name **Statistics+**; the short description, description, features, What's new and
     search terms from `STORE-LISTING.md`; the 10 screenshots from `images/store/screenshots-2.1/` in its order; the new logo
     and listing images (`images/store/README.md`).
   - Properties → privacy URL `https://softwareplus.ai/statistle/privacy/`; Product declarations → cryptography **Yes**.
   - Additional Testing Information → the certification notes above. Submit.
6. The coordinator deploys `softwareplus.ai/statistle/` (the 2.1 page) at submission and updates `RELEASES.md`.
7. Once live: tag `v2.1.0` (plan R.6) and record it here.

The 1.0.0 history (WACK result, first submission) is kept above.
