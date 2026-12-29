# IT Help Desk — Evidence index

Repository: https://github.com/zahrasmyll/it-help-desk-kanban (private; instructor read access required).  
Method: Kanban. Team: Zahra Ismayilli, Mehmet Mert Yiğit, Aykhan Bakhshizada, Büşra Pehlivanlar.  
Release for assessment: **to be tagged** (`v0.2.0` proposed) on the `main` merge commit after HD-11, HD-12 and HD-13 are reviewed and merged. Until then the last release candidate is `main` at f50d745.

| Evidence | Where |
| --- | --- |
| Board and policies | GitHub Projects board (Zahra's account); [kanban-policy.md](kanban-policy.md) incl. Definition of Done |
| Flow measures, bottleneck, improvements | [flow-metrics.md](flow-metrics.md) |
| SRS: stakeholders, requirements, NFRs, decision table, scenarios, change requests | [requirements.md](requirements.md) |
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
| Reviews | Pull requests #2, #4, #6, #9, #10, #12 |
| AI assistance | Assistance records in HD-08.md, HD-11.md, operations.md; PR #10 review states it was AI-assisted |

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
| 2 elicitation techniques, one with direct stakeholder interaction | **Open:** document analysis done; role-player interview pending |
| Independent requirement review | **Open** |
| 2 meaningful changes, one affecting an implemented rule | CR-01 (changes SR-15), CR-02 |
| max(5, team size) TDD cycles, each member at least one | 4 members, more than 5 cycles |
| 3 integration tests, 3 acceptance scenarios | SQLite integration tests (TicketPersistence, TicketSchema, WorkflowPersistence, PriorityPersistence, HealthCheck); scenarios S1 to S3 |
| ≥ 80% line coverage of core logic | Domain: 103/103 lines (HD-11 revision) |
| Fault injection | HD-08 and HD-11 exercises |
| Genuine failed pipeline | DF-01 |
| 3 defects analysed | 8 (DF-01 to DF-08; DF-08 found in peer review of PR #13) |
| 2 process improvements with before/after evidence | PI-01, PI-02, PI-03 |
| Health check, recovery/rollback | Done locally; Docker rollback pending |
| Independent setup attempt | **Open** |
| Release tag tied to CI | **Open** until merge |

## Known limitations

- Most work happened between 16 and 17 December; flow measures are based on six items and one afternoon. This limits what cycle time and throughput can show.
- The client is simulated. Rule values marked "proposed default" have not been reviewed by anyone outside the team.
- There is no login. Role-based actions work only in the local demo, so the Docker container cannot demonstrate the workflow buttons.
- The rollback check ran with `dotnet run`, not with Docker images.
