# IT Help Desk — Kanban Policy

Version: 0.1
Status: Draft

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

## Blocked work

Mark an item as blocked, record the reason and the action needed to unblock it, and review it at each board check. Remove the blocked marker when work can resume.

## Flow measures

Record each item's start date when it enters In progress and completion date when it enters Done. Track weekly throughput (items completed), cycle time (In progress to Done), and the number of items in progress. Report actual measurements once enough items have completed.
Track work item age from entry into In progress until today for items that have not reached Done.