# IT Help Desk — Flow measures, bottleneck and process improvements

Data: git commit times and GitHub pull request timestamps (UTC), read on 28 December 2026. The GitHub Projects board history was not available to the script, so board columns are reconstructed from these events.

## Measurement points

| Board column | Entered when | Left when |
| --- | --- | --- |
| In progress | First commit whose message contains the work item ID | Pull request opened |
| In review | Pull request opened | Pull request merged |
| Done | Pull request merged | — |

**Cycle time** = first commit with the ID → pull request merged.

**Limitation:** work done locally before the first commit is not visible, so cycle times are lower bounds. HD-10 shows 5 minutes from first commit to merge with 5 commits, which means the work was committed in a batch after it was written. Small, frequent commits are needed for these measures to mean anything.

## Work items HD-05 to HD-10

| Item | Owner | In progress | In review | Cycle time | Review wait (opened → first approval) |
| --- | --- | --- | --- | --- | --- |
| HD-05 | Zehra | 3 h 40 min | 10 d 19 h 59 min | 10 d 23 h 40 min | 10 d 19 h 52 min |
| HD-06 | Büşra | 1 min | 30 min | 31 min | 28 min |
| HD-09 | Büşra | 1 min | 33 min | 35 min | 32 min |
| HD-07 | Mert | 34 min | 14 min | 48 min | 13 min |
| HD-08 | Aykhan | 16 min | 31 min | 47 min | 21 min |
| HD-10 | Zehra | 1 min | 4 min | 5 min | 3 min |

## Throughput and work in progress

| Week (Mon–Sun) | Items done |
| --- | --- |
| 30 Nov – 6 Dec | 0 |
| 7 – 13 Dec | 0 |
| 14 – 20 Dec | 6 (all on 17 Dec) |

Maximum work in progress at any moment: 2 items In progress and 2 items In review, so the column limits in the Kanban policy (2 and 2) were not exceeded. Work item age today: no item is open.

HD-11, HD-12 and HD-13 are on local branches (28 Dec) and enter In review when their pull requests are opened. They will be measured the same way after merging.

## Observed bottleneck: review

From 6 to 17 December, HD-05 waited 10 days 20 hours for review. No other item started during that time, because the HD-05 pull request contained the project setup that every later item depended on. The bottleneck was the In review column: no reviewer had been named, and nobody pulled the review.

## Process improvements

### PI-01 · Named reviewer for every item

- **Action:** the team's task distribution on 17 December (Teams chat, not in this repository) named who reviews each item, for example "Zehra … Busra'nın PR'ını inceleyecek", and limited each person to two items in progress.
- **Before:** HD-05 review wait 10 d 19 h 52 min.
- **After:** the next five pull requests were approved within 3 to 32 minutes (table above).
- **Caveat:** all five were worked on the same afternoon with everyone online. The effect of named reviewers on a normal week is not yet measured.

### PI-02 · Re-review after new commits

- **Problem:** PR #9 (HD-08) was approved on baea6a4, then the merge commit e4eb49c was added and merged without review (DF-03).
- **Action:** recorded in PR #9 on 17 Dec, 16:02 UTC: "For the next PRs we will re-request review after any new commit before merging."
- **Before:** PR #9: approved revision baea6a4 ≠ merged head e4eb49c.
- **After:** PR #12 (HD-10): approval on 4eb1424 at 16:19:37, which is the merged head. Now part of the Definition of Done.

### PI-03 · Previous-release insert test for every schema change

- **Problem:** DF-05: the previous release could not insert tickets after a rollback on a fresh database.
- **Action:** Definition of Done item "schema change: a test inserts a row the way the previous release does"; first instance `FreshDatabase_AcceptsTicketsWrittenByThePreviousRelease` (e397c6a, 9b73328).
- **Before:** rollback check failed (HTTP 500).
- **After:** rollback check passed; the test runs in CI on every push.

## Improvement for the next items

Commits should follow the work, not the end of it, so that the In progress column is visible. HD-11 shows the intended pattern: twelve commits, each Red and Green separate.
