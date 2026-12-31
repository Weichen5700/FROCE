# Lessons

## 2026-10-21 financial research questions before extra query fields

- Classification: misunderstanding requirements.
- Failure mode: initially interpreted the request as adding financial query fields, while the user wanted to understand how the MD's questions lead to additional derived analyses missing from the tool.
- Detection signal: user clarified that the MD came from repeated Q&A and asked to receive the data/analysis gaps first.
- Prevention rule: distinguish an input/display field from an analytical question, its required raw data, its derived measures and its evidence limits before proposing UI changes.
- Tripwire: the financial research brief must map question → data → derived analysis → existing support/gap; do not implement query UI while that is the user's requested deliverable.

## 2026-10-21 Razor expressions next to Chinese text

- Classification: missing verification / incorrect assumption about template parsing.
- Failure mode: a heading written as `放到@domain.Name，這樣問` was emitted literally; compilation and navigation checks passed, but the browser screenshot showed the variable text.
- Detection signal: visual review of the expanded question found `@domain.Name` in the user-facing heading.
- Prevention rule: use explicit Razor expressions such as `放到@(domain.Name)，這樣問` when a value directly follows Chinese text, and inspect rendered headings as well as the DOM's structural presence.
- Tripwire: browser verification of all four domains rejects unrendered `@` expressions in question headings.

## 2026-10-21 historical research needs subject snapshots

- Classification: incorrect assumption about data contracts.
- Failure mode: the draft review model retained framework and evidence versions but only a mutable subject ID; editing a linked ETF, property purpose or banking entity would change the meaning of old reviews.
- Detection signal: independent document review found that the proposed contract could not meet its historical-reproduction acceptance criterion.
- Prevention rule: historical reviews must retain the subject context as well as framework and evidence versions.
- Tripwire: change a subject's purpose or linked investment instrument and verify the previous review still shows its original context.

## 2026-10-21 clean-source verification with alternate output paths

- Classification: incorrect assumption about build environment.
- Failure mode: changing `BaseOutputPath` in a worktree with old Web build artifacts caused generated JSON content under previous bin/tmp trees to be included recursively, reaching Windows path limits (`MSB3021`).
- Detection signal: copy diagnostics contained repeated `bin/.../tmp/.../bin` segments before tests started.
- Prevention rule: for source-backup verification, expand the exact Git snapshot to a clean ignored directory and use normal output paths; do not delete existing output or change product settings to make a planning-only check pass.
- Tripwire: verify the isolated source directory starts without bin/obj/tmp content and record the exact tested commit.
- Environment follow-up: a clean compilation still hit the sandbox's 90-second vstest-to-testhost connection failure. The identical compiled snapshot passed all 71 tests when local process connectivity was allowed; treat this as an execution-boundary issue and preserve both results, rather than changing product code or only lengthening the timeout.

## 2026-10-21 isolated Git index environment restoration

- Classification: incorrect assumption about shell behavior / missing verification.
- Failure mode: restoring an originally absent `GIT_INDEX_FILE` with a null environment value left an empty value inside the PowerShell process; a same-process `git status` then showed apparent staged deletions although the real index was intact.
- Detection signal: every tracked file appeared deleted and untracked in that process; a fresh process showed the original ten pending changes and an empty staged diff.
- Prevention rule: when a temporary Git environment variable was originally absent, remove it with `Remove-Item Env:GIT_INDEX_FILE`; restore only non-empty prior values, and verify in a fresh process before reporting Git status.
- Tripwire: after any isolated-index snapshot, verify the real branch, `git diff --cached --stat`, original index metadata, and snapshot blob hashes. Do not repair an index until the environment has been checked.

## 2026-10-15 user-selected financial research target

- Classification: misunderstanding requirements.
- Failure mode: the initial pilot chose four representative financial groups but did not include the user's required company or a three-year research window.
- Detection signal: user explicitly required CTBC Financial and the most recent three years.
- Prevention rule: prioritize the user's named company; define the fiscal years explicitly before collecting evidence, and keep the existing pilot as supplemental coverage.
- Tripwire: packaged-data tests and the rendered page must contain stock 2891 with 2023FY, 2024FY and 2025FY, with business, quality and capital evidence in each year.

## 2026-10-15 research dates and local runtime locks

- Classification: incorrect assumption about data contracts / environment-dependent verification.
- Failure mode: treated a dividend source or approval date as a financial period end, rejected legitimate event observations, and initially required a date for a documented unknown.
- Detection signal: packaged JSON failed the real C# parser despite passing generic JSON parsing; dated dividend observations did not align with FY year-end.
- Prevention rule: validate period-end, source-event, and unknown date semantics separately. Preserve unknowns and document source versions; never fabricate year-end dates to satisfy a schema.
- Tripwire: load the exact packaged source files through the production parser, including a next-year dividend decision and a null date/value observation.
- Environment lesson: Windows holds loaded DLLs. Stop the agent-owned local service before rebuilding shared output; confirm port ownership before restarting. A blocked file copy is not a code compilation defect.

## 2026-10-15 scenario forms and financial navigation

- Classification: missing verification.
- Failure mode: hidden fields and editable inputs emitted duplicate IDs; scenario parameters were preserved between companies but initially omitted from the market-view round trip.
- Detection signal: Playwright strict locator matched two ScenarioYear elements; read-only review found missing route parameters.
- Prevention rule: use unique IDs only for editable controls, and carry user assumptions through every adjacent route and post redirect.
- Tripwire: inspect the rendered input IDs, change all scenario inputs, switch companies, then visit the market view and return with the same values.

## 2026-10-14 financial dividends require visible prices

- Classification: misunderstanding requirements.
- Failure mode: added dividends without displaying the price denominator in the financial comparison, leaving users to enter another page to assess income versus cost.
- Detection signal: user could not find prices when looking for a 5 percent dividend threshold.
- Prevention rule: dividend comparisons must show cash basis, share price, trading date, and target-price formula together; fetched time is not trading date.
- Tripwire: inspect one financial list row and verify cash amount, dated closing price, calculated yield, and 5 percent reference price agree numerically.

## 2026-10-14 native anchors and SPA history

- Classification: missing verification.
- Failure mode: native section anchors raised popstate, and the global SPA handler fetched the same page and reset scrolling to zero.
- Detection signal: URL hash changed while the section remained below the viewport after an actual browser click.
- Prevention rule: distinguish a fragment within the rendered page from navigation to another pathname or query; check final section position and browser back, not only the URL hash.
- Tripwire: click the financial earnings section link, verify its top clears the sticky header after the page settles, then switch companies and use browser back to verify matching content.

## 2026-10-14 finance missing data and navigation

- Classification: missing verification / misunderstanding requirements.
- Failure mode: treated locally missing annual statements as missing source data and placed annual information behind a second navigation action.
- Detection signal: user identified Fubon Financial gaps and needed two levels to compare years.
- Prevention rule: verify an official report for missing flagship companies and show the annual comparison directly on the first company page; retrieval failures must remain distinct from absent reports.
- Tripwire: check Fubon seven-year coverage, dividend fiscal year, consolidated earnings basis, and one-click list-to-annual comparison in a browser.

## 2026-10-14 finance list and detail hierarchy

- Classification: misunderstanding requirements.
- Failure mode: moved seven annual EPS columns to the company list without reading the existing stock detail flow; sorting was implemented as a year selector while company details still lacked annual navigation.
- Detection signal: user explained that the outer table should support sorting and annual reports should appear after entering a company.
- Prevention rule: before redesigning a feature, read both its list and detail routes; define the user's decision at each level, the metric period, and the navigation between them.
- Tripwire: inspect list headers for one EPS comparison period, clickable sort directions, and a company link; inspect the destination for annual history, year selection, missing-year handling, and a return path.

## 2026-07-26 tracked-high requirement mismatch

- Classification: misunderstanding requirements.
- Failure mode: price alert logic initially used "high since monitoring started", while the intended product signal was a meaningful historical high such as year-to-date high.
- Detection signal: user pointed out the tracked high behaved like the current day's movement instead of annual high context.
- Prevention rule: when implementing market-derived alert baselines, explicitly name the reference window in config, output, docs, and tests (`yearToDate`, `trackedFromMonitor`, etc.).
- Tripwire: before finalizing future alert logic, run one sample output and check that the printed reference label and numeric high match the intended window.

## 2026-07-26 backfill required-column default

- Classification: missing verification.
- Failure mode: the FinMind backfill script wrote `NULL` to `FinancialStatements.WeightedAverageSharesSource` when shares could not be estimated, but the SQLite column is `NOT NULL`.
- Detection signal: long-run state recorded `NOT NULL constraint failed: FinancialStatements.WeightedAverageSharesSource` on stock `1235`.
- Prevention rule: before long-running DB backfills, inspect `PRAGMA table_info` or the initializer for non-null columns and set explicit defaults for every inserted row.
- Tripwire: run at least one sample where optional derived fields are absent, not only a sample where every derived field can be calculated.

## 2026-07-26 annual price reference endpoint mismatch

- Classification: integration boundary.
- Failure mode: the new annual-price tooltip rendered correctly, but every reference was missing because the .NET TWSE history URL used an older path while the working Python tool used the `/rwd/zh/afterTrading/STOCK_DAY` path.
- Detection signal: the details page had eight hover elements, but all tooltip values said `尚無官方收盤資料`.
- Prevention rule: when adding a new consumer of an external data source, compare endpoint paths with existing working clients and verify the request URL with a stub handler before relying on live network access.
- Tripwire: assert the history request path in a provider test and inspect one rendered tooltip value, not only the presence of the HTML element.

## 2026-10-13 finance navigation presence

- Classification: misunderstanding requirements.
- Failure mode: finance-related text inside stock search and detail pages was treated as proof that a finance section existed in the main menu.
- Detection signal: the user pointed out that the screenshot's top navigation had no finance item.
- Prevention rule: distinguish a navigation item/page from conditional labels or content blocks, and verify the shared layout's links and matching page route before saying a feature is visible from the menu.
- Tripwire: when asked whether a feature appears in navigation, inspect the layout navigation and confirm a corresponding route/page exists.

## 2026-10-13 PowerShell switch parameter variable collision

- Classification: incorrect assumption about shell behavior.
- Failure mode: a background launcher assigned `Start-Process` output to `$worker` while its switch parameter was named `$Worker`; PowerShell variable names are case-insensitive and rejected assigning a process object to the switch parameter even though the child process had already started.
- Detection signal: launcher reported a Process-to-SwitchParameter conversion error, while a child held the exclusive lock and continued writing progress.
- Prevention rule: use distinct variable names for process handles and switch parameters, even when their capitalization differs; after any launch error, inspect the lock and progress log before retrying.
- Tripwire: invoke the launcher in its default background mode and verify it returns a PID; if it errors, check the exclusive lock and log before attempting another launch.
## 2026-10-21 finance source gap versus collection gap

- Classification: missing verification / incorrect assumption about data availability.
- Failure mode: treating fields missing from curated research JSON or an inaccessible online URL as evidence that the primary source cannot supply them.
- Detection signal: cached CTBC investor slides already contain loan/deposit structure, credit cost and cost efficiency fields that the tool has not collected.
- Prevention rule: distinguish missing source data, missing extraction, and missing analysis; inspect cached originals and their footnotes before deciding feasibility.
- Tripwire: for each missing metric, record source page, subject, period type, unit, denominator, preliminary status and source version; check any discrepancy before replacing curated values.
## 2026-10-22 bank research coverage

- Classification: misunderstanding requirements / insufficient coverage.
- Failure mode: proposing a CTBC-only operating-data pilot when the user's tool needs comparisons across major banks.
- Detection signal: user explicitly required at least the largest eight banks.
- Prevention rule: define the coverage universe and official ranking date/basis before implementation; choose comparable cross-bank official tables before stitching single-company slides.
- Tripwire: assert at least eight distinct ranked banks, explicit bank-to-listed-issuer mappings, and historical metric coverage in the packaged-data tests.

## 2026-10-22 cross-metric financial comparison dates

- Classification: missing verification / incorrect assumption about comparable inputs.
- Failure mode: matching source version and entity alone allowed a capital/RWA bridge to combine different year pairs; selecting an identity from all years also let a historical name hide valid current observations.
- Detection signal: independent review constructed same-document observations with mismatched comparison years and an old name outside the selected period.
- Prevention rule: validate dates and periods across all bridge inputs, and choose comparison definitions only from the selected periods.
- Tripwire: retain regression tests for mismatched capital/RWA years and historical identities outside the requested two years.
## 2026-10-22 country research must connect to allocation reasons

- Classification: misunderstanding requirements / stopping before the intended decision.
- Failure mode: scoping country research to comparative data and deferring portfolio work, while the user wants eight-question strengths/weaknesses to support an explainable allocation of a stated budget.
- Detection signal: user clarified that each country should answer the eight questions and produce reasonable proportions and reasons for an example one-million budget.
- Prevention rule: distinguish research evidence, country assessment, investable tools and allocation scenarios; a new explicit request for allocation supersedes a previous planning choice to defer it.
- Tripwire: the design must show each proposed weight and amount, the supporting and opposing evidence, portfolio constraints, assumptions and conditions that would change the allocation; do not invent personal suitability inputs.

## 2026-10-22 decimal allocation checks

- Classification: incorrect assumption about numeric behavior.
- Failure mode: adding decimal percentages as floating-point values could make an exact 55% allocation appear above its research checkpoint.
- Detection signal: the regression case 22.76 + 9.89 + 22.35 produced 55.00000000000001 and a false warning.
- Prevention rule: validate percentage precision at input and sum integer basis points for allocation limits; round currency only after allocation.
- Tripwire: retain a fail-first regression for exact decimal boundary weights and deterministic whole-dollar allocation.

## 2026-10-22 static research entry navigation

- Classification: integration boundary / missing verification.
- Failure mode: passing a static HTML URL through Razor's asp-page generated an empty href; the existing AJAX navigation also needs a full-page transition for the standalone document.
- Detection signal: browser verification clicked the new country entry and stayed on Philosophy; the rendered href was empty.
- Prevention rule: render static document entries with href and data-no-ajax while retaining asp-page for Razor routes.
- Tripwire: click the actual entry from Philosophy and verify its destination and initialized calculator, rather than checking the catalog text alone.

## 2026-10-22 holding-period currency clarification and preview reload

- Classification: misunderstanding requirements / missing verification.
- Failure mode: interpreting a speech-recognition phrase about annual references as CSV import before clarification; later, same-document hash navigation retained an older heading during visual review.
- Detection signal: user clarified the ten-year currency impact; a fresh HTTP response contained the updated heading while the DOM still had the old text.
- Prevention rule: clarify material ambiguity before product edits; distinguish annualized returns from cumulative FX, and reload the document after changing generated artifacts.
- Tripwire: verify the clarified FX examples and compare a current DOM marker after explicit reload, not hash navigation alone; use reduced motion and native keyboard controls for deterministic long-page checks.

## 2026-10-22 numeric emphasis uses color

- Classification: misunderstanding requirements.
- Failure mode: speech recognition made a request for different colors appear to request different words for numbers.
- Detection signal: user explicitly corrected the phrase to different colors.
- Prevention rule: retain precise financial numbers and distinguish them with consistent semantic color; never paraphrase a measured value away.
- Tripwire: review static and dynamically updated numbers for amount/rate/currency meaning, sign labels, contrast and reset behavior.

## 2026-10-22 numeric style contract

- Classification: integration boundary / missing verification.
- Failure mode: CSS targeted numeric-change while generated and dynamic values used numeric, so data-tone changed but the displayed color stayed unchanged.
- Detection signal: browser computed color stayed rgb(25,44,36) for negative, zero and positive values.
- Prevention rule: keep CSS and static/dynamic numeric markers aligned and verify rendered color rather than class presence alone.
- Tripwire: assert computed colors after positive/negative/zero transitions, invalid input and reset, including no-JavaScript rendering.

## 2026-10-22 responsive minimum widths and browser assertions

- Classification: missing verification / incorrect assumption about rendered state.
- Failure mode: long buttons and grid auto minimums overflowed narrow pages; broad nav or data-tone selectors later produced false test failures by including secondary navigation and empty tone attributes.
- Detection signal: the initial 65-case matrix found five overflow cases; inspecting DOM confirmed separate bank/domain navigation and ordinary blue values with empty data-tone.
- Prevention rule: constrain grid children with min-width:0, permit long action labels to wrap, and test computed rendering using the component's actual semantics.
- Tripwire: check every principal route at 320px; scope primary navigation to .topbar, compare only known tone values, and wait for content plus current navigation after history changes rather than URL alone.

## 2026-10-27 invalid vstest runsettings value

- Classification: missing verification / incorrect assumption about test-runner configuration.
- Failure mode: supplied a TimeSpan-formatted `TestSessionTimeout` value without confirming the supported runsettings type; VSTest rejected the setting before test discovery.
- Detection signal: `SettingsException` reported the `RunConfiguration` value as invalid.
- Prevention rule: use documented VSTest settings only; when no custom timeout is needed, run the plain test command and diagnose a stalled test host separately.
- Tripwire: confirm the test-runner reaches test discovery before interpreting any output as a product test result.

## 2026-10-27 browser-local draft with JavaScript disabled

- Classification: missing verification / incorrect assumption about the rendered default state.
- Failure mode: a browser-local worksheet could imply that input was saved even when JavaScript was disabled, although its autosave and download actions require JavaScript.
- Detection signal: checking the server-rendered status copy against the no-JavaScript behavior showed the claim was not true before initialization.
- Prevention rule: make the initial status describe the JavaScript requirement and render a manual-copy fallback in `noscript`.
- Tripwire: compare server-rendered copy with the no-JavaScript behavior for every browser-local feature.

## 2026-10-27 strategy worksheet must be a downloadable document

- Classification: misunderstanding requirements.
- Failure mode: interpreted a request for a strategy worksheet as an in-page form with browser-local autosave and Markdown export.
- Detection signal: the user clarified they wanted a Word or Excel template downloaded from the page and filled in as a separate file.
- Prevention rule: distinguish a webpage input form from a downloadable document template; when the user asks to download a template, provide the actual file and link it directly.
- Tripwire: verify the download response is the intended Office document and confirm the page describes where the user will fill it in.
