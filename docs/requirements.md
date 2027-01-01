# IT Help Desk — Software Requirements Specification

Version: 1.1  
Status: Independent review completed on 31 December 2026 (see §11). This revision documents v0.2.0.  
Structure: educational adaptation of the Chapter 4 (Sommerville) SRS outline.

## 1. Introduction

### 1.1 Purpose

This document specifies the IT Help Desk prototype built for the Software Engineering semester project (Topic 4, Kanban). It is the single source for requirement IDs used in branches, commits, pull requests, tests and evidence documents.

### 1.2 Scope

A university IT unit receives support requests. The prototype lets a requester create a ticket and follow it, and lets IT staff assign, prioritize and resolve it. A dashboard shows the current load and escalated tickets.

**In scope:** ticket creation and viewing, classification, assignment, status workflow with reopening, first-response deadlines by priority, escalation list, dashboard, health check.

**Out of scope (deferred):** login and real identities, e-mail or other notifications, automatic machine diagnosis, integration with external IT systems, attachments, reporting exports.

### 1.3 Client

The team initially modelled a university IT coordinator from the course brief. An independent student from another group later acted as this simulated client and discussed the written review with the team. No university commissioned the system.

## 2. Stakeholders

| Role | Goal | Uses the system | Decision authority | Contact |
| --- | --- | --- | --- | --- |
| IT coordinator (simulated client) | Requests are answered in time; overdue work is visible | Dashboard | Advises on scope and rule values | Independent student role-player |
| IT staff member | Clear queue; only valid changes possible | Details page, dashboard | None on rules | Team role-player |
| Requester (student or employee) | Report a problem and see its status | Create and details pages | None | Not contacted |
| Course instructor | Process, TDD and CI evidence; issues change challenges | Repository and CI | Approves scope and changes | Course channel |
| University data protection office | No real personal data is processed | Does not use the system | Can block real-data use | Not contacted; synthetic data only |

**Conflicts.** Requesters want every ticket answered fast; staff capacity is limited. CR-01 resolves this with priority-specific deadlines. Requesters may want to reopen without limit; staff want closure. SR-14 limits reopening to two times within 48 hours.

## 3. Glossary

| Term | Meaning |
| --- | --- |
| Ticket | One support request with subject, description, category, priority, status and history |
| First response | First change to InProgress. Measures work starting, even if the requester has received no message. |
| Response deadline | Creation time plus the current priority limit, in elapsed UTC hours including weekends and holidays (SR-15 v2) |
| Escalated | No first response yet and the response deadline has passed (SR-18) |
| Local demo | Development environment and a loopback client address; required for status and priority changes. Assignment has no such guard |
| Simulated role | Staff or Requester as chosen by the button that sends the request in the local demo |

## 4. Requirements elicitation and analysis

| Technique | Status | Focus | Findings used |
| --- | --- | --- | --- |
| Document analysis: course brief, Topic 4 | Done | Core scope, key rules, change challenge | Ticket creation, classification, assignment, transitions, reopening limits, response deadlines, CR-01 |
| Scenario walk-through within the team | Done during HD-05 to HD-11, recorded in the HD documents and PR reviews | Normal flows and boundaries | SR-01 to SR-20, boundary instants in tests |
| Written review and direct discussion with an independent student playing the coordinator | 31 Dec 2026 | Five questions in §11 | [Findings and release dispositions](client-review.md), SR-12 to SR-19, SR-23 |

The coordinator supported the numeric limits and identified risks in calendar rules, early closure and access. The existing release still counts elapsed hours. The proposed changes and open operational questions are recorded separately in §11.

**Resolved ambiguity.** The brief says "response deadlines" without defining a response. The team defined the first response as the first move to InProgress (HD-08). A comment or assignment does not count, because the prototype records neither as a status event.

## 5. User requirements

| ID | Statement | Source | Rationale | Priority | Status | Version | Verification |
| --- | --- | --- | --- | --- | --- | --- | --- |
| UR-01 | A requester shall be able to submit a support ticket and receive its ID. | Brief, Topic 4 | Entry point of the workflow | Must | Implemented | 1 | Scenario S1 |
| UR-02 | A requester shall be able to view a ticket's status, priority, deadline and history using its ID. | Brief | Requesters follow their requests without asking staff | Must | Implemented | 1 | Scenario S1, TicketPageTests |
| UR-03 | IT staff shall be able to assign an open ticket to a staff member. | Brief | Ownership of work | Must | Implemented | 1 | TicketAssignmentPageTests |
| UR-04 | IT staff shall be able to start, resolve and close a ticket, recording how it was resolved. | Brief | Resolution criteria | Must | Implemented | 1 | Scenario S2 |
| UR-05 | A requester shall be able to reopen a resolved ticket that is not fixed, within limits. | Brief ("reopening limits") | Avoid silently closed problems | Must | Implemented | 1 | Scenario S2 |
| UR-06 | The IT coordinator shall be able to see ticket counts by status and category and filter the list. | Brief ("basic service dashboard") | Workload overview | Must | Implemented | 1 | DashboardPageTests |
| UR-07 | The IT coordinator shall see tickets that missed their first-response deadline, most urgent first. | CR-01 | Act on overdue work | Must | Implemented | 1 | Scenario S3 |

## 6. System requirements

Classification: all SR are system level. "F" = functional, "NF" = non-functional. Dependencies list other requirement IDs.

| ID | Nature | Statement | Source | Rationale | Priority | Depends on | Status | Version | Verification |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| SR-01 | F | The system shall reject a blank or whitespace-only subject without creating a ticket. | Team (HD-05) | A ticket needs a summary | Must | UR-01 | Implemented | 1 | TicketTests, TicketPageTests |
| SR-02 | F | The system shall store the subject (max 120 characters), description (max 2,000) and category of a valid ticket. | Team (HD-05) | Staff need the details | Must | UR-01 | Implemented | 1 | TicketTests, TicketPersistenceTests |
| SR-03 | F | A new ticket shall receive a nonempty ID and start in Open status. | Team (HD-05) | Identification and lifecycle start | Must | UR-01 | Implemented | 1 | TicketTests |
| SR-04 | F | A valid ticket shall be retrievable by ID after an application restart. | Team (HD-05) | Durability | Must | SR-02 | Implemented | 1 | TicketPersistenceTests |
| SR-05 | F | Only the categories Network, Account, Hardware and Software (case-sensitive) shall be accepted; any other value shall be rejected without creating a ticket. | Team (HD-06, #3) | Classification from the brief | Must | UR-01 | Implemented | 1 | TicketTests |
| SR-06 | F | An invalid category on the form shall show an error for the category field and store nothing. | Team (HD-06, #3) | Usable error | Must | SR-05 | Implemented | 1 | TicketPageTests |
| SR-07 | F | The dashboard shall show the number of tickets for every status and every category, including zero counts. | Team (HD-09, #5) | Overview without gaps | Must | UR-06 | Implemented | 1 | DashboardPageTests |
| SR-08 | F | The dashboard shall list tickets and filter them by status and/or category; with no filter it shall list all tickets. | Team (HD-09, #5) | Find work | Must | UR-06 | Implemented | 1 | DashboardPageTests |
| SR-09 | F | A ticket shall have an optional assigned staff member. Existing databases shall be upgraded in place without losing tickets. | Team (HD-07, #7) | Ownership; keep data | Must | UR-03 | Implemented | 1 | TicketSchemaTests |
| SR-10 | F | Staff shall assign a nonblank name to an Open ticket from its details page; a missing ticket shall return Not Found. | Team (HD-07, #7) | Ownership | Must | SR-09 | Implemented | 1 | TicketAssignmentPageTests |
| SR-11 | F | Empty names and any assignment to a ticket that is not Open shall be rejected, leaving the ticket unchanged. | Team (HD-07, #7) | Valid ownership only | Must | SR-10 | Implemented | 1 | TicketAssignmentTests, TicketAssignmentPageTests |
| SR-12 | F | Status changes shall follow the decision table in §8. Closed is final. Rejected changes shall not alter status or history. | HD-08 (#8), see §11 | Transition permissions from the brief | Must | UR-04, UR-05 | Implemented, limits in §11 | 1 | WorkflowTests |
| SR-13 | F | Resolving shall require a nonblank resolution, stored trimmed with the UTC time of the change. | HD-08 (#8), see §11 | Resolution criteria | Must | SR-12 | Implemented | 1 | WorkflowTests, WorkflowPersistenceTests |
| SR-14 | F | Only the requester shall reopen a Resolved ticket, at most twice, each time within 48 hours of the latest resolution (inclusive). | HD-08 (#8), see §11 | Reopening limits | Must | SR-12 | Implemented, limits in §11 | 1 | ReopenTests |
| SR-15 | F | v1: first response within 24 hours of creation. **v2:** 4 hours for High, 24 for Medium, 72 for Low; a response exactly at the deadline is on time. | v1 HD-08; v2 CR-01 | Response deadlines | Must | SR-16 | v2 implemented | 2 | PriorityEscalationTests |
| SR-16 | F | Every ticket shall have a priority Low, Medium or High, Medium by default; an undefined value shall be rejected and nothing stored. | CR-01 (HD-11) | Basis of SR-15 v2 | Must | UR-01 | Implemented | 1 | PriorityEscalationTests, PriorityPageTests |
| SR-17 | F | Only staff shall change the priority, and only while the ticket is Open or InProgress; a rejected change shall leave the ticket unchanged. | CR-01 (HD-11) | Staff control changes after submission. Requesters can choose High at creation | Must | SR-16 | Implemented | 1 | PriorityEscalationTests, PriorityPageTests |
| SR-18 | F | A ticket without a first response shall be escalated once its deadline has passed; a ticket answered late shall not be escalated. | CR-01 (HD-11) | Escalation policy | Must | SR-15 | Implemented | 1 | PriorityEscalationTests |
| SR-19 | F | The dashboard shall list escalated tickets with High first, then by earliest deadline. | CR-01 (HD-11) | Most urgent first | Should | SR-18, UR-07 | Implemented | 1 | PriorityEscalationTests, PriorityPageTests |
| SR-20 | F | The priority shall be stored; databases created before HD-11 shall gain the column at startup with Medium for existing tickets. | CR-01 (HD-11) | Keep data and old deadlines | Must | SR-16 | Implemented | 1 | PriorityPersistenceTests |
| SR-21 | F | `GET /health` shall return 200 `Healthy` when the database can be opened and 503 `Unhealthy` otherwise. | Brief §8 (health check) | Operational smoke check | Must | — | Implemented | 1 | HealthCheckTests, CI Docker job |
| SR-22 | F | Fresh and upgraded databases shall give Priority the same database default, so the previous release can write tickets after a rollback. | HD-12 rollback check | Recovery | Must | SR-20 | Implemented | 1 | PriorityPersistenceTests, rollback check |
| SR-23 | F | Role-based actions (status, priority) shall be refused with 403 outside the local demo. | Team (HD-08) | No login exists; prevent remote misuse | Must | SR-12, SR-17 | Implemented | 1 | WorkflowPageTests, PriorityPageTests |

### 6.1 Organizational (development) requirements

These describe how the product is built. They are not user-visible features.

| ID | Statement | Verification |
| --- | --- | --- |
| OR-01 | Every change to `main` shall arrive through a pull request reviewed by another team member. | PR history |
| OR-02 | The CI workflow shall build and test every push to `feature/**` and every pull request; the Docker job runs only after tests pass. | `.github/workflows/ci.yml`, run history |
| OR-03 | Core business rules shall be developed test-first (Red, Green, Refactor) with the work item ID in the commit message. | HD evidence documents |

## 7. Non-functional requirements

Each NFR has a measure, a threshold and measurement conditions. Results are from real runs on 28 December 2026.

| ID | Nature | Requirement | Measure and conditions | Result |
| --- | --- | --- | --- | --- |
| NFR-01 | Performance | The dashboard shall respond within 500 ms (median) with 1,000 tickets. | 1,000 synthetic Open tickets (all escalated, worst case for the list), Release build, Kestrel on localhost, SQLite file, AMD Ryzen 5 4600H, 15 GB RAM; one warm-up, then 20 sequential `curl` requests measuring `time_total`. | Median 58 ms, p95 87 ms, max 101 ms. **Pass.** |
| NFR-02 | Usability / accessibility | Every visible form control on the create, details, dashboard and home pages shall have a programmatic label. | Rendered HTML from the Development server, parsed by a script that matches `label for`, wrapping labels and `aria-label`. | 8 of 8 controls labelled. **Pass.** No screen-reader test with participants yet. |
| NFR-03 | Maintainability / process | The CI workflow shall report results within 3 minutes of a push. | Duration of successful `CI` runs in GitHub Actions history (54 runs, 6 Dec to 17 Dec 2026). | Median 49 s, max 113 s. **Pass.** |
| NFR-04 | Reliability | No ticket shall be lost across a restart, a schema upgrade or a rollback to the previous release. | Integration tests on SQLite files; rollback new → old → new on one database, with `dotnet run` and with the Docker images `v0.2.0` → `v0.1.0` → `v0.2.0`. | Tests pass; both rollback checks passed after corrections documented in [operations](operations.md). **Pass.** |
| NFR-05 | Security / privacy | Error and health responses shall not reveal file paths or exception details; only synthetic data shall be used. | `HealthCheckTests` check the exact 503 body; production mode uses the error page. | **Pass** for the health endpoint. The error page was not separately tested. |

## 8. Decision table: status changes (SR-12, SR-14)

| Current status | Role | Requested status | Extra condition | Outcome |
| --- | --- | --- | --- | --- |
| Open | Staff | InProgress | — | Allowed; sets the first response if none exists |
| InProgress | Staff | Resolved | Resolution nonblank | Allowed |
| InProgress | Staff | Resolved | Resolution blank | Rejected: "Explain how the issue was resolved." |
| Resolved | Staff | Closed | — | Allowed; Closed is final |
| Resolved | Requester | Open | Reopened fewer than 2 times and ≤ 48 h since latest resolution | Allowed |
| Resolved | Requester | Open | Already reopened twice | Rejected |
| Resolved | Requester | Open | > 48 h since latest resolution | Rejected |
| any | any | any other combination | — | Rejected; status and history unchanged |
| any | any | any | Time earlier than the last change | Rejected |

## 9. Form-based specifications

### 9.1 Change ticket status

| Field | Content |
| --- | --- |
| Function | `Ticket.Change(next, role, now, resolution)`; page handler `Details?handler=Change` |
| Description | Moves a ticket to another status and appends a UTC event to its history |
| Inputs | Ticket ID, requested status, simulated role, form version (history count), optional resolution |
| Source | Details page button in the local demo |
| Outputs | Redirect to the details page; or the page with an error |
| Requires | Ticket exists; local demo (SR-23); form version equals the stored history count |
| Pre-condition | The combination is allowed by §8 |
| Post-condition | Status updated; one event with the next step number added; resolution stored trimmed if resolved |
| Exceptions | Missing ticket → 404. Not local demo → 403. Stale version → error "This ticket changed…". Rule violation → error message, nothing saved. Concurrent insert of the same step → conflict message |
| Side effects | First response time is fixed by the first InProgress event |

### 9.2 Change ticket priority

| Field | Content |
| --- | --- |
| Function | `Ticket.ChangePriority(next, role)`; page handler `Details?handler=Priority` |
| Description | Sets the priority, which changes the response deadline (SR-15 v2) |
| Inputs | Ticket ID, priority (Low, Medium, High), simulated role |
| Source | Details page form in the local demo |
| Outputs | Redirect to the details page; or the page with an error |
| Requires | Ticket exists; local demo (SR-23) |
| Pre-condition | Role is Staff; status is Open or InProgress |
| Post-condition | Priority stored; deadline recomputed from the creation time |
| Exceptions | Missing ticket → 404. Not local demo → 403. Undefined priority or missing role → 400. Requester, Resolved or Closed → error message, nothing saved |
| Side effects | The ticket may enter or leave the escalation list immediately |

## 10. Scenarios

### S1 Create and view a ticket (UR-01, UR-02)

- **Initial state:** no ticket for this requester.
- **Normal flow:** the requester enters subject, description, category Network and priority High, and submits. The system stores the ticket as Open with a new ID and shows its details page with the due time 4 hours after creation.
- **Exceptions:** blank subject or unknown category: the form shows the field error and nothing is stored (SR-01, SR-06). Unknown priority: error, nothing stored (SR-16).
- **Final state:** one Open ticket; its first event records the creation time.

### S2 Resolve, reopen and close (UR-04, UR-05)

- **Initial state:** an Open Medium ticket.
- **Normal flow:** staff start work (first response recorded), resolve with "Replaced cable", the requester reopens within 48 hours, staff start and resolve again, then close.
- **Exceptions:** blank resolution is rejected; a third reopen or a reopen after 48 hours is rejected; any change after Closed is rejected.
- **Concurrent activity:** two browser tabs show the same ticket. The second submit carries an old version and receives "This ticket changed…" without saving.
- **Final state:** Closed; history lists both resolutions; reopen count 1.

### S3 Escalation of an unanswered ticket (UR-07)

- **Initial state:** a High ticket created at 09:00 and a Medium ticket created the previous day at 08:00; neither has a response.
- **Normal flow:** at 13:00:00 the High ticket is still Pending (exactly at its deadline). At 13:00:01 it is escalated and appears first on the dashboard, above the Medium ticket that became overdue at 08:00.
- **Exceptions:** if staff start work at 13:30, the ticket is Late but no longer escalated. If staff lower the priority to Low before 13:00, the deadline moves to 72 hours and it is not escalated.
- **Final state:** the escalation list contains only unanswered overdue tickets.

## 11. Validation and open questions

[Independent review and dispositions](client-review.md) distinguish current rules from suggested changes.

| Date | Reviewer | Scope | Issue found | Decision |
| --- | --- | --- | --- | --- |
| 17 Dec 2026 | Team PR reviews (#4, #6, #9, #10) | HD-06 to HD-09 rules | See PR comments | Merged |
| 28 Dec 2026 | Automated tests | SR-20 vs HD-08 restart path | DF-04: upgrade placed in a step not run on every restart path | Moved the upgrade |
| 31 Dec 2026 | Independent student acting as IT coordinator | SRS 1.0, workflows, design and supporting code | Calendar, priority, early closure, access, notifications and ambiguity in metrics | Clarify release rules and UML. Record proposed policy changes separately. |

### Questions discussed

1. Are 4 / 24 / 72 hours the right first-response limits? Should a weekend pause the clock?
2. Should requesters choose the priority, or only staff?
3. Is two reopens within 48 hours acceptable?
4. Who may view a ticket by its ID? The prototype has no login.
5. Should an escalated ticket notify someone? Notifications are currently out of scope.

### Interpretation of the release

- Staff may close a Resolved ticket immediately. A requester can only reopen it while it remains Resolved. The two-reopen limit applies across the whole ticket.
- A reopened ticket retains its original first response. It has no separate escalation timer. Changing priority recalculates the deadline from creation and can reclassify a recorded response. Do not use this measure as an immutable staff performance record.
- Staff and requester labels describe intended use. The demo does not enforce ownership. Viewing and assignment lack the local guard used for status and priority. Use synthetic data only.

## 12. Assumptions

- Times are stored and compared in UTC; the UI shows UTC.
- Tickets from before HD-08 have no creation time; their deadline is Unknown and they are never escalated.
- The simulated roles are trusted only in the local demo (SR-23).

## 13. Traceability

| Requirement | Work item | Code | Tests |
| --- | --- | --- | --- |
| SR-01 to SR-04 | HD-05 (#1) | `Ticket.cs`, `Create`, `Details` | TicketTests, TicketPersistenceTests, TicketPageTests |
| SR-05, SR-06 | HD-06 (#3) | `Ticket.Create`, `Create` | TicketTests, TicketPageTests |
| SR-07, SR-08 | HD-09 (#5) | `Dashboard` | DashboardPageTests |
| SR-09 to SR-11 | HD-07 (#7) | `Ticket.AssignTo`, `HelpDeskDbContext.InitializeSchema`, `Details` | TicketAssignmentTests, TicketAssignmentPageTests, TicketSchemaTests |
| SR-12 to SR-14, SR-23 | HD-08 (#8) | `Ticket.Workflow.cs`, `Details.Workflow.cs`, `WorkflowSchema` | WorkflowTests, ReopenTests, WorkflowPageTests, WorkflowPersistenceTests |
| SR-15 to SR-20 | HD-11 (CR-01) | `Ticket.Workflow.cs`, `WorkflowSchema`, `Create`, `Details.Workflow.cs`, `Dashboard` | PriorityEscalationTests, PriorityPersistenceTests, PriorityPageTests |
| SR-21, SR-22 | HD-12 | `Program.cs`, `HelpDeskDbContext` | HealthCheckTests, PriorityPersistenceTests |

Diagrams: [uml.md](uml.md). Change requests: §14.

## 14. Change history and change requests

| Version | Change |
| --- | --- |
| 0.1 | Initial HD-05 draft from team assumptions; no client approval claimed. |
| 0.1 (later edits) | SR-05 to SR-11 added with HD-06, HD-07 and HD-09; the version number was not changed. |
| 0.2 (HD-11) | SR-12 to SR-14 and SR-15 v1 added from HD-08, which had been documented only in `HD-08.md`. CR-01 applied. |
| 1.0 draft (HD-13) | Restructured as an SRS: stakeholders, glossary, elicitation, user requirements, NFRs with measurements, decision table, form-based specifications, scenarios, traceability. SR-21 to SR-23 added. |
| 1.1 (1 Jan 2027) | Record the independent review of 31 December, clarify release behaviour and link the Docker rehearsal. No application rule changed. |

| Request | Requester | Reason | Affected | Impact | Decision | Status |
| --- | --- | --- | --- | --- | --- | --- |
| CR-01 | Course instructor (Topic 4 change challenge) | One deadline does not fit every ticket | SR-15 (changed), SR-16 to SR-20 (new), UR-07 | Domain, schema, three pages | 4/24/72 elapsed hours, see §11 | Implemented, PR #13 reviewed and merged |
| CR-02 | Team (rollback check, DF-05) | Previous release failed to insert after a rollback on a fresh database | SR-22 (new), SR-20 | Schema default only | Accepted | Implemented, PR #14 reviewed and merged. Docker rollback verified |

The brief asks for at least two meaningful changes, one affecting an implemented rule. CR-01 changes the implemented 24-hour rule. CR-02 comes from a real defect found during the rollback check.
