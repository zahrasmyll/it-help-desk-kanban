# IT Help Desk — Defect log

Each entry is a real defect found in this repository, its CI history or a pull request review. Red test failures that show missing behaviour in a planned TDD cycle are not defects and are not listed. Controlled fault-injection exercises are listed separately at the end.

| ID | Date | Class | Severity | Found by |
| --- | --- | --- | --- | --- |
| DF-01 | 17 Dec 2026 | Pipeline configuration | Medium | Failed CI run |
| DF-02 | 17 Dec 2026 | Logic / encapsulation | Low | PR review (#4) |
| DF-03 | 17 Dec 2026 | Integration | Medium | Merge conflict, post-merge review (#9) |
| DF-04 | 28 Dec 2026 | Integration / persistence | Medium | Existing regression test |
| DF-05 | 28 Dec 2026 | Persistence / deployment | High | Rollback check |
| DF-06 | 28 Dec 2026 | Requirement change not propagated to the UI | Medium | Reading the page during HD-11 |
| DF-07 | 28 Dec 2026 | Validation missing at one entry point | Low | Self-review before PR #13 |
| DF-08 | 29 Dec 2026 | View logic (`if`/`else` pairing) | Medium | PR review (#13) |

## DF-01 · HD-07 evidence workflow failed on two coverage files

- **Symptom:** GitHub Actions run [50086439600](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/50086439600) (workflow "HD-07 verification") failed: `ValueError: too many values to unpack (expected 1)`, exit code 1. All 29 tests had passed.
- **Discovery:** failed pipeline on push.
- **Affected behaviour:** the coverage and fault-detection evidence for HD-07 was not produced.
- **Root cause:** the script unpacked `rglob("coverage.cobertura.xml")` into one variable, but the TRX logger also copies the report, so two files were found.
- **Correction:** 4c64215 reads the primary Cobertura file. Next run [50086747535](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/50086747535) passed.
- **Lesson:** evidence scripts are code; they fail like code. Assertions on file counts should report what was found.

## DF-02 · Allowed category list could be changed from outside `Ticket`

- **Symptom:** in PR #4 (HD-06) the allowed categories were exposed as a modifiable array.
- **Discovery:** review comment by Mehmet Mert Yiğit ("One small change requested before approval").
- **Affected behaviour:** SR-05; any code could add a category at run time and bypass validation.
- **Root cause:** a public static array used for both validation and display.
- **Correction:** 4a51db3 made it `private static readonly string[] AllowedCategories`. 16 tests passed; Zahra approved.
- **Lesson:** reviews catch design problems that tests did not target.

## DF-03 · Merging HD-07 and HD-08 required both schema steps at startup

- **Symptom:** both branches changed the startup block in `Program.cs`; merging main into HD-08 conflicted.
- **Discovery:** merge conflict in e4eb49c (Aykhan). The merge commit was added after Mert's approval on baea6a4 and merged unreviewed; Mert recorded a post-merge review in PR #9.
- **Affected behaviour:** SR-09 and SR-12; dropping either call would leave old databases without the `AssignedStaff` column or the `TicketEvents` table.
- **Root cause:** two features each added a schema upgrade at the same place.
- **Correction:** keep `db.InitializeSchema();` followed by `db.EnsureWorkflowSchema();`. 51 tests passed on main at e002e16.
- **Lesson and process change:** the team agreed to re-request review after any new commit before merging (PR #9 comment, 17 Dec 2026 16:02 UTC). See improvement PI-01 in [flow-metrics.md](flow-metrics.md).

## DF-04 · Priority upgrade placed in a step that one restart path skips

- **Symptom:** while writing HD-11 cycle 4 Green, `WorkflowPageTests.LegacyDatabaseCanRestartTwiceAndChangeWithoutInventingADeadline` failed with `SQLite Error 1: 'no such column: t.Priority'`.
- **Discovery:** existing HD-08 regression test.
- **Affected behaviour:** SR-20; a database upgraded only by the workflow step could not be read.
- **Root cause:** the new column was added in `InitializeSchema`, but that test, like any caller that only runs `EnsureWorkflowSchema`, never reached it.
- **Correction:** a3ca2f9 moved the upgrade to `EnsureWorkflowSchema`. The HD-08 test was not changed. 77 tests passed.
- **Lesson:** keep each schema upgrade next to the feature that needs it, and keep old-schema tests for every upgrade path.

## DF-05 · Rollback to the previous release could not create tickets

- **Symptom:** after running HD-12 on an empty database and then `main` f50d745 on the same file, creating a ticket returned HTTP 500: `NOT NULL constraint failed: Tickets.Priority`.
- **Discovery:** local rollback check (new → old → new), see [operations.md](operations.md).
- **Affected behaviour:** NFR-04 recovery; only fresh databases were affected, because upgraded databases had `DEFAULT 'Medium'`.
- **Root cause:** `EnsureCreated` creates `Priority` as `NOT NULL` without a default; the upgrade path adds a default. The two schemas differed.
- **Correction:** Red e397c6a (`FreshDatabase_AcceptsTicketsWrittenByThePreviousRelease`, same SQLite error), Green 9b73328 (`HasDefaultValueSql("'Medium'")` with a sentinel so EF still stores Low). The rollback check then passed.
- **Lesson and process change:** every schema change gets a test that inserts a row the way the previous release does. Added to the Definition of Done in [kanban-policy.md](kanban-policy.md).

## DF-06 · Details page still showed the old 24-hour deadline

- **Symptom:** after HD-11 cycle 4 the details page computed "Due" as `CreatedUtc + Ticket.ResponseLimit`, so a High ticket would show a deadline 20 hours too late.
- **Discovery:** reading `_Workflow.cshtml` while adding the priority form in cycle 5, before any release.
- **Affected behaviour:** SR-15 v2 on the details page; the domain and dashboard were correct.
- **Root cause:** the page used the old constant directly instead of the domain property.
- **Correction:** 2076eb4 uses `ResponseDueUtc`. Checked manually through HTTP (High ticket due 4 hours after creation, Low 72 hours).
- **Lesson:** after a rule change, search for every use of the old constant. Razor views are not covered by the page-handler tests.

## DF-07 · Domain accepted an undefined priority on change

- **Found:** self-review of the HD-11 diff before opening the pull request.
- **Symptom:** `ChangePriority((TicketPriority)99, Staff)` succeeded. Only the details page handler rejected undefined values, so SR-16 was not enforced by the domain itself.
- **Root cause:** validation was added to `Ticket.Create` and to the handler, but not to the second entry point that sets `Priority`.
- **Fix and regression test:** Red 0bdefed (`UndefinedPriorityIsRejectedOnChange`, 1 failed), Green 21161b4 (88 passed).
- **Lesson:** every method that writes a validated field needs the same check; review each entry point, not only the form.

## DF-08 · New tickets showed the "older ticket" note

- **Found:** peer review of PR #13 by Mehmet Mert Yiğit (29 December 2026).
- **Symptom:** the details page of a new ticket showed its deadline and also "Creation time unavailable for this older ticket."
- **Root cause:** when the escalation badge was added in HD-11 (2076eb4), it was placed between the deadline check and its `else`, so the note followed "not escalated" instead of "no deadline". The page tests checked the page model, not the rendered HTML, so they did not see it.
- **Fix and regression tests:** Red 1c969e5 (`DeadlineDisplayTests`, renders the page for a new ticket and for a ticket without a creation event; 1 failed), Green 5084eb3 (86 passed on HD-11).
- **Lesson:** a change to a Razor view needs a test that reads the rendered HTML; inserting a block between `if` and `else` changes what the `else` belongs to.

## Controlled diagnostic exercises (not defects)

| Exercise | Revision | Result |
| --- | --- | --- |
| HD-08: `first <= deadline` changed to `first < deadline` | ac9e7f96 copy | Only the exact boundary test failed; restored: 33 passed (HD-08.md) |
| HD-07: closed-ticket guard challenged in the evidence workflow | HD-07 branch | Described in the HD-07 workflow artifact |
| HD-11: High limit 4 h → 5 h | 2076eb4 copy | 4 tests failed; restored: 84 passed |
| HD-11: escalation order reversed | 2076eb4 copy | 2 tests failed; restored: 84 passed |

## Pattern

Four of the six defects (DF-01, DF-03, DF-04, DF-05) are about integration and persistence rather than rule logic. The domain rules were developed test-first and have full line coverage; the gaps were where features meet: startup order, schema upgrades, older releases and Razor views. The process changes above target exactly those places.
