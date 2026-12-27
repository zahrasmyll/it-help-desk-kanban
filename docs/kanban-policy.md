# IT Help Desk — Kanban Policy

Version: 0.2
Status: Draft; changes in v0.2 come from PI-01 to PI-03 in [flow-metrics.md](flow-metrics.md)

## Workflow

Backlog → Ready → In progress → In review → Done

- Backlog: The task has been identified but is not ready to start.
- Ready: The task has a clear description and acceptance criteria and can be picked up.
- In progress: Implementation or documentation work has started.
- In review: Work is ready for an independent review; tests and CI results are available where applicable.
- Done: Acceptance criteria are met, review feedback is addressed, and CI passes.

## Column limits

- Backlog capacity: maximum 5 items.
- In progress: maximum 2 items.
- In review: maximum 2 items.
- A blocked item still counts toward its column's limit.
- Pull a new item only when the next column has capacity.

## Review policy

- Every item names its reviewer when it enters In progress (PI-01). The reviewer is not the author.
- A pull request may be merged only if the approval is on its current head commit. After any new commit, including a merge of `main`, re-request review (PI-02).
- Review comments address behaviour, requirements, tests or maintainability. An approval states what was checked.

## Blocked work

Mark an item as blocked, record the reason and the action needed to unblock it, and review it at each board check. Remove the blocked marker when work can resume.

## Flow measures

Record each item's start date when it enters In progress and completion date when it enters Done. Track weekly throughput (items completed), cycle time (In progress to Done), and the number of items in progress. Measurements are reported in [flow-metrics.md](flow-metrics.md).
Track work item age from entry into In progress until today for items that have not reached Done.

## Definition of Done

An item is Done only when all of the following hold:

1. Its acceptance criteria are met and linked to requirement IDs in [requirements.md](requirements.md).
2. Core rules were developed test-first; Red and Green revisions are kept on the branch and listed in the item's evidence document.
3. All tests pass locally and in CI on the head commit.
4. Another member approved the current head commit (review policy above).
5. Any schema change has a test with the previous schema and a test that inserts a row the way the previous release does (PI-03).
6. Requirements, diagrams and the README are updated if the behaviour changed.
7. No unresolved critical defect blocks the intended use. Known limitations are written down.

Code complete is not release ready. A release additionally needs a tag on a green `main` commit and the checks in [operations.md](operations.md).
