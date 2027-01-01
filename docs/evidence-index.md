# IT Help Desk — Evidence index

Repository: https://github.com/zahrasmyll/it-help-desk-kanban (public repository).  
Method: Kanban. Team: Zahra Ismayilli, Mehmet Mert Yiğit, Aykhan Bakhshizada, Büşra Pehlivanlar.  
Release for assessment: tag `v0.2.0` on 747f5e3 (merge of PR #15; CI run [52722093611](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52722093611)). Previous release: `v0.1.0` on f50d745.

Use [the tagged source](https://github.com/zahrasmyll/it-help-desk-kanban/tree/v0.2.0) for execution and this index for later evidence. PR #16 and the independent review update the documentation after the release. The tag still identifies the tested application. [Release CI](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52722093611/job/163170140389) recorded 90 passed, 0 failed and 0 skipped.

| Evidence | Where |
| --- | --- |
| Board and policies | [IT Help Desk Kanban](https://github.com/users/zahrasmyll/projects/1), [board cross-check](flow-metrics.md) and [kanban-policy.md](kanban-policy.md) incl. Definition of Done |
| Flow measures, bottleneck, improvements | [flow-metrics.md](flow-metrics.md) |
| SRS: stakeholders, requirements, NFRs, decision table, scenarios, change requests | [requirements.md](requirements.md) |
| Customer feedback and follow-up | [Independent review, 31 December 2026](client-review.md) |
| Contributions, dependencies and AI use | [Delivery notes](delivery-notes.md) |
| UML and architecture decisions | [uml.md](uml.md) |
| Requirement change through tests (CR-01) | [HD-11.md](HD-11.md) |
| Second change (CR-02) | [requirements.md §14](requirements.md), [operations.md](operations.md) |
| TDD cycles | see table below |
| Coverage and fault injection | [HD-08.md](HD-08.md), [HD-11.md](HD-11.md), HD-07 workflow `.github/workflows/hd07-evidence.yml` |
| CI configuration and history | `.github/workflows/ci.yml`; [Actions](https://github.com/zahrasmyll/it-help-desk-kanban/actions); per-commit Red/Green runs in [ci-record.md](ci-record.md) |
| Genuine failed pipeline and fix | DF-01 in [defect-log.md](defect-log.md): run 50086439600 → fix 4c64215 → run 50086747535 |
| Defect learning | [defect-log.md](defect-log.md) |
| Delivery: setup guide, Docker | [README](../README.md), `Dockerfile` |
| Health check, logs, rollback, data compatibility | [operations.md](operations.md) |
| Reviews | Pull requests #2, #4, #6, #9, #10, #12, #13 (found DF-08), #14 (changes requested, then approved); #15 post-merge review only (see flow-metrics.md), #16 reviewed by Aykhan |
| AI assistance | See [assistance and corrections](delivery-notes.md). |

## TDD cycles (at least one per member)

| Member | Work item | Evidence |
| --- | --- | --- |
| Zahra | HD-05 | [tdd-evidence.md](tdd-evidence.md) |
| Zahra | HD-10 | Red 734cfc3, Green 5e00c06 (`DatabasePathTests`) |
| Büşra | HD-06, HD-09 | Red/Green commits on the feature branches, PRs #4 and #6 |
| Mert | HD-07 | Red/Green commits on `feature/HD-07-ticket-assignment`, PR #10 |
| Aykhan | HD-08 | [HD-08.md](HD-08.md) |
| Büşra | HD-11 (CR-01), HD-12 | [HD-11.md](HD-11.md), [operations.md](operations.md) |

## Course minimums

| Requirement in the brief | Status |
| --- | --- |
| 6 user, 12 system, 4 measurable non-functional requirements | 7 UR, 23 SR, 5 NFR with measurements |
| 2 form-based specifications, 1 decision table, 3 scenarios | Done (requirements.md §8 to §10) |
| Use case, class, 2 sequence (1 failure path), state diagram | Done (uml.md) |
| 2 elicitation techniques, one with direct stakeholder interaction | Course brief analysis and [direct discussion with a simulated coordinator](client-review.md) |
| Independent requirement review (external role-player) | [Completed on 31 Dec 2026](client-review.md). Findings and open decisions recorded separately. |
| 2 meaningful changes, one affecting an implemented rule | CR-01 (changes SR-15), CR-02 |
| max(5, team size) TDD cycles, each member at least one | 4 members, more than 5 cycles |
| 3 integration tests, 3 acceptance scenarios | SQLite integration tests (TicketPersistence, TicketSchema, WorkflowPersistence, PriorityPersistence, HealthCheck); scenarios S1 to S3 |
| ≥ 80% line coverage of core logic | Domain: 103/103 lines (HD-11 revision) |
| Fault injection | HD-08 and HD-11 exercises |
| Genuine failed pipeline | DF-01 |
| 3 defects analysed | 8 (DF-01 to DF-08; DF-08 found in peer review of PR #13) |
| 2 process improvements with before/after evidence | PI-01, PI-02, PI-03 |
| Health check, recovery/rollback | Done: with `dotnet run` (28 Dec) and with Docker images in GitHub Actions by Zahra ([run 52970416708](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52970416708), 31 Dec) |
| Independent setup attempt | Done by Aykhan on 30 Dec: fresh clone of 747f5e3 on macOS arm64, README steps without source changes, `/` and `/health` 200, 90/90 tests ([PR #15 comment](https://github.com/zahrasmyll/it-help-desk-kanban/pull/15#issuecomment-8234756707)) |
| Release tag tied to CI | `v0.1.0` (f50d745), `v0.2.0` (747f5e3), both with passing CI on `main` |

## Known limitations

- Flow measures are based on nine items: six on 17 December and three between 28 and 30 December (UTC). This limits what cycle time and throughput can show.
- An external student reviewed the requirements as a simulated coordinator. The review did not involve an operational university service or a separate installation.
- There is no login. Status and priority actions require local Development. Assignment and viewing lack authentication. Use synthetic data only.
