# IT Help Desk — Requirements Draft

Version: 0.1  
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