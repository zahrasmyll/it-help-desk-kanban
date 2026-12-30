# CI record for HD-11, HD-12 and HD-13

Each commit was pushed on its own (28 December 2026), so GitHub Actions ran once per Red and Green step. A Red commit is expected to fail; a Green or documentation commit is expected to pass. All 22 runs matched.

| Branch | Commit | Message | CI result |
| --- | --- | --- | --- |
| HD-11-priority-escalation | 5931e91 | HD-11 Red: response deadline depends on ticket priority | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188745921) |
| HD-11-priority-escalation | 55e2d72 | HD-11 Green: map each priority to its first-response limit | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188765230) |
| HD-11-priority-escalation | 7b19f36 | HD-11 Red: only staff may change priority before resolution | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188785187) |
| HD-11-priority-escalation | 09dd69c | HD-11 Green: reject priority changes by requesters and after resolution | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188805240) |
| HD-11-priority-escalation | a750620 | HD-11 Red: escalate unanswered tickets after their priority deadline | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188825828) |
| HD-11-priority-escalation | dbf39c9 | HD-11 Green: escalate overdue unanswered tickets, ordered by priority… | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188845497) |
| HD-11-priority-escalation | 735b341 | HD-11 Refactor: compute the response deadline in one place | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188863895) |
| HD-11-priority-escalation | 389e984 | HD-11 Red: store priority and upgrade databases without it | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188882412) |
| HD-11-priority-escalation | a3ca2f9 | HD-11 Green: persist priority and add the column to older databases | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188900724) |
| HD-11-priority-escalation | aaf8a7e | HD-11 Red: priority on the create form, details page and dashboard | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188919362) |
| HD-11-priority-escalation | 2076eb4 | HD-11 Green: choose priority on the form, change it on the details pa… | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188942932) |
| HD-11-priority-escalation | 8258c8a | HD-11: document the change request, TDD cycles, defect and fault checks | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188965464) |
| HD-12-health-check | e0f3b28 | HD-12 Red: health endpoint reports database reachability | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52188986546) |
| HD-12-health-check | 5e4611b | HD-12 Green: map /health to a database connection check and verify it… | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189006367) |
| HD-12-health-check | e397c6a | HD-12 Red: a fresh database accepts tickets from the previous release | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189026932) |
| HD-12-health-check | 9b73328 | HD-12 Green: give Priority a database default of Medium in fresh data… | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189046457) |
| HD-12-health-check | f74f186 | HD-12: document the health check, logs, releases, rollback and data c… | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189066550) |
| HD-13-process-evidence | 7b9a4d4 | HD-13: restructure requirements as an SRS and add UML models | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189086356) |
| HD-13-process-evidence | bd010cd | HD-13: add defect log, flow measures, Definition of Done and evidence… | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189105191) |
| HD-13-process-evidence | 0bdefed | HD-11 Red (follow-up): ChangePriority rejects an undefined priority | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189123503) |
| HD-13-process-evidence | 21161b4 | HD-11 Green (follow-up): validate the priority in ChangePriority | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189141558) |
| HD-13-process-evidence | d883f77 | HD-11/HD-13: record the follow-up TDD cycle and DF-07 | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52189161340) |

Pull requests: #13 (HD-11 → main), #14 (HD-12, stacked on #13), #15 (HD-13, stacked on #14).

## Review fix (29 December 2026)

Mehmet Mert Yiğit's review of PR #13 found DF-08. The fix followed Red → Green and was merged up the stack.

| Branch | Commit | Message | CI result |
| --- | --- | --- | --- |
| HD-11-priority-escalation | 1c969e5 | HD-11 Red: show the older-ticket note only when there is no deadline | [failure](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52599371128) |
| HD-11-priority-escalation | 5084eb3 | HD-11 Green: attach the older-ticket note to the missing deadline, not to escalation | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52599404550) |
| HD-12-health-check | d443edc | Merge HD-11 review fix into HD-12 | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52599434674) |
| HD-13-process-evidence | 509c3b0 | HD-13: record the PR #13 review defect (DF-08) and its TDD cycle | [success](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52599466391) |
