# IT Help Desk — Requirements Draft

Version: 0.2  
Status: Draft; independent review pending  
Client profile: Simulated university IT coordinator

## Scope

The current increment lets a requester create a support ticket and view it using its ID. Only synthetic demonstration data is used.

## HD-05 requirements

| ID | Level / Nature | Statement | Source | Priority | Status | Verification |
| --- | --- | --- | --- | --- | --- | --- |
| UR-01 | User / Functional | A requester shall be able to submit a support ticket and receive its ID. | Team assumption | Must | Draft | Create-and-view scenario |
| SR-01 | System / Functional | The system shall reject a blank or whitespace-only subject without creating a ticket. | Team assumption | Must | Draft | Unit and page-handler tests |
| SR-02 | System / Functional | The system shall store the subject, description, and category of a valid ticket. | Team assumption | Must | Draft | Unit and SQLite integration tests |
| SR-03 | System / Functional | A new ticket shall receive a nonempty ID and start in Open status. | Team assumption | Must | Draft | Unit test |
| SR-04 | System / Functional | The system shall save a valid ticket and retrieve it by ID after an application restart. | Team assumption | Must | Draft | SQLite integration test and manual restart check |
| SR-05 | System / Functional | The system shall accept only the categories Network, Account, Hardware and Software (case-sensitive) and reject any other value without creating a ticket. | Team decision (HD-06, issue #3) | Must | Draft | Unit tests |
| SR-06 | System / Functional | When the form is submitted with an invalid category, the system shall show an error for the category field and store nothing. | Team decision (HD-06, issue #3) | Must | Draft | Page-handler test |
| SR-07 | System / Functional | The dashboard shall show the number of tickets for every status and every allowed category, including those with zero tickets. | Team decision (HD-09, issue #5) | Must | Draft | Page-handler tests |
| SR-08 | System / Functional | The dashboard shall list tickets (subject, category, status, link to details) and filter them by status and/or category; with no filter it shall list all tickets. | Team decision (HD-09, issue #5) | Must | Draft | Page-handler tests and manual check |
| SR-09 | System / Functional | A ticket shall have an optional assigned staff member; existing databases shall be upgraded in place without losing tickets, and a new database shall also work. | Team decision (HD-07, issue #7) | Must | Draft | SQLite schema tests |
| SR-10 | System / Functional | Staff shall be able to assign a nonblank staff name to an open ticket from its details page; the name shall be shown on a fresh request, and a missing ticket shall return not found. | Team decision (HD-07, issue #7) | Must | Draft | Page-handler and SQLite tests |
| SR-11 | System / Functional | The system shall reject empty or whitespace-only names and any assignment to a closed ticket, leaving the stored ticket unchanged. | Team decision (HD-07, issue #7) | Must | Draft | Unit and page-handler tests |
| SR-12 | System / Functional | Staff shall move a ticket Open → InProgress → Resolved → Closed. Closed shall be final. Every other change, and any change by the wrong role, shall be rejected without altering status or history. | Proposed default (HD-08, issue #8) | Must | Draft, pending team approval | WorkflowTests |
| SR-13 | System / Functional | Resolving a ticket shall require a nonblank resolution, stored trimmed with the UTC time of the change. | Proposed default (HD-08, issue #8) | Must | Draft, pending team approval | WorkflowTests, WorkflowPersistenceTests |
| SR-14 | System / Functional | Only the requester shall reopen a Resolved ticket, at most twice and each time within 48 hours of the latest resolution (inclusive). | Proposed default (HD-08, issue #8) | Must | Draft, pending team approval | ReopenTests |
| SR-15 | System / Functional | v1 (HD-08): a ticket shall receive a first response within 24 hours of creation. **v2 (CR-01, HD-11):** the first-response deadline shall be 4 hours for High, 24 hours for Medium and 72 hours for Low priority; a response at exactly the deadline is on time. | v1: proposed default (HD-08); v2: instructor change challenge CR-01 | Must | v2 implemented, pending review | PriorityEscalationTests (replaces WorkflowTests.FirstResponseUsesOriginalDeadline) |
| SR-16 | System / Functional | Every ticket shall have a priority (Low, Medium, High), Medium by default. An undefined priority shall be rejected and nothing stored. | CR-01 (HD-11) | Must | Implemented, pending review | PriorityEscalationTests, PriorityPageTests |
| SR-17 | System / Functional | Only staff shall change the priority, and only while the ticket is Open or InProgress. A rejected change shall leave the ticket unchanged. | CR-01 (HD-11) | Must | Implemented, pending review | PriorityEscalationTests, PriorityPageTests |
| SR-18 | System / Functional | A ticket without a first response shall be escalated once its priority deadline has passed. A ticket answered late shall not be escalated. | CR-01 (HD-11) | Must | Implemented, pending review | PriorityEscalationTests |
| SR-19 | System / Functional | The dashboard shall list escalated tickets by priority (High first) and then by earliest deadline. | CR-01 (HD-11) | Should | Implemented, pending review | PriorityEscalationTests, PriorityPageTests |
| SR-20 | System / Functional | The priority shall be stored. Databases created before HD-11 shall gain the column at startup and their tickets shall become Medium. | CR-01 (HD-11) | Must | Implemented, pending review | PriorityPersistenceTests |

## Acceptance scenario

Given valid subject, description, and category, when a requester submits the form, then one ticket is stored, an ID is assigned, its status is Open, and its detail page displays the submitted values.

Given a blank subject, when the requester submits the form, then validation is displayed and no ticket is stored.

## Questions for independent review

- Which fields must be mandatory?
- Which ticket categories should be available?
- Who may view a ticket using its ID? The current prototype has no requester login.
- What are the allowed status transitions and response deadlines?

## Traceability

Work item: GitHub issue #1. Implementation: `Ticket`, ticket Razor Pages, and SQLite context. Verification: `TicketTests`, `TicketPersistenceTests`, and `TicketPageTests`. Red and Green revisions are retained on the feature branch.

## Change history

- v0.1: Initial draft based on the team's working assumptions; no client approval claimed.
- v0.2 (HD-11): Added SR-12 to SR-14 and SR-15 v1 from the HD-08 rules, which were documented only in `HD-08.md`. Applied change request CR-01 (priority-based escalation, instructor change challenge): SR-15 revised to v2, SR-16 to SR-20 added. Details, replaced test and regression results: [HD-11.md](HD-11.md).