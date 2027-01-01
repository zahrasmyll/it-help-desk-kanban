# IT Help Desk — Flow measures, bottleneck and process improvements

Data: git commit times and GitHub pull request timestamps (UTC), read on 28 December 2026; HD-11 to HD-13 added on 31 December 2026. The GitHub Projects board history was not available to the script, so board columns are reconstructed from these events.

## Board cross-check · 1 January 2027

The [board](https://github.com/users/zahrasmyll/projects/1) showed six Done cards (issues #1, #3, #5, #7, #8 and #11). HD-11 through HD-13 are represented here by PRs #13 through #15. These three merges are additional delivery records, not evidence of three more board transitions. The #16 follow-up is part of HD-13. The table uses merge time as a proxy even where the approval policy was missed.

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

## Work items HD-11 to HD-13

| Item | Owner | In progress | In review | Cycle time | Review wait (opened → first review) | Reviewer |
| --- | --- | --- | --- | --- | --- | --- |
| HD-11 (#13) | Büşra | 30 min | 1 d 20 h 26 min | 1 d 20 h 56 min | 1 d 20 h 16 min | Mert: comment (DF-08), then approval on the merged head 5084eb3 |
| HD-12 (#14) | Büşra | 19 min | 1 d 20 h 39 min | 1 d 20 h 59 min | 1 d 20 h 20 min | Zahra: changes requested, then approval on the merged head ec532d0 |
| HD-13 (#15) | Büşra | 11 min | 2 d 9 h 55 min | 2 d 10 h 7 min | none before merge | Aykhan: merged without review; post-merge review 30 Dec 21:09 UTC |

The HD-11 to HD-13 commits are seconds apart (for example Red 5931e91 and Green 55e2d72 are 19 s apart), so they record the order of the cycles but not how long the work took. "In progress" is therefore not meaningful for these items; the review columns are.

## Throughput and work in progress

| Week (Mon–Sun) | Items done |
| --- | --- |
| 30 Nov – 6 Dec | 0 |
| 7 – 13 Dec | 0 |
| 14 – 20 Dec | 6 (all on 17 Dec) |
| 21 – 27 Dec | 0 |
| 28 Dec – 3 Jan | 3 (HD-11, HD-12 on 29 Dec; HD-13 on 30 Dec) |

Up to 20 December the maximum work in progress was 2 items In progress and 2 items In review, within the column limits in the Kanban policy (2 and 2). **From 27 Dec 23:37 to 29 Dec 20:04 UTC (28–29 December in Türkiye) the In review limit was exceeded:** pull requests #13, #14 and #15 were opened together as a stack and were all In review for 1 d 20 h. At the 31 December cut-off, all nine primary PRs were merged. No open item age applies to that sample. Follow-up documentation is tracked separately.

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

### Policy deviation · PR #15 merged without review

- **What happened:** PR #15 (HD-13) was merged on 30 Dec at 09:33 UTC with no review, against OR-01 and the review policy. This is a different case from PR #9: #9 had an approval on an older commit, #15 had none.
- **Action:** Aykhan added a [post-merge review](https://github.com/zahrasmyll/it-help-desk-kanban/pull/15#issuecomment-8234756707) on 30 Dec at 21:09 UTC. It states that it is a later check and not a retroactive approval, and lists three documentation fixes, made in the follow-up pull request.
- **Lesson:** a stacked pull request should be merged only after its own approval, also when the pull requests below it were approved. The next step is to protect `main` so that a merge needs one approval.

## Improvement for the next items

Commits should follow the work, not the end of it, so that the In progress column is visible. HD-11 keeps each Red and Green in its own commit with its own CI run, but the commit times show that the cycles were committed in one batch. Open no more than two pull requests at a time, so that the In review limit holds.
