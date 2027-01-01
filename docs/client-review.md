# Independent requirements review · 31 December 2026

An external student from another group acted as a university IT coordinator. The student reviewed SRS 1.0 draft, the README, operations notes, UML, selected source and tests, then discussed the findings with the project team. The reviewer did not run the software. The client is simulated. This record summarises the written feedback and separates it from the release assessment below.

**Outcome.** Positive for an academic demonstration using synthetic data. The reviewer identified conditions for any real university deployment. This review is separate from Aykhan’s installation check and the pull request reviews.

## Five questions from SRS §11

| Question | Coordinator’s recommendation | What v0.2.0 actually does and why it matters |
| --- | --- | --- |
| 1. How quickly should staff respond? | Keep 4 / 24 / 72 hours. High needs continuous on-call cover. Pause Medium and Low on weekends and public holidays. Measure final resolution separately. | SR-15 uses elapsed UTC hours for every priority. A Medium ticket opened on Friday at 16:00 UTC is due on Saturday at 16:00 UTC. A business calendar needs agreed staffing hours, holidays and a time zone. |
| 2. Who sets priority? | Let the requester indicate urgency. Staff should make the final call using impact on teaching, number affected, urgency and alternatives. | SR-16/17 allow an initial High selection. Staff may revise it while Open or InProgress. No staff confirmation is required, so initial urgency can distort the queue. |
| 3. Is reopening fair? | Keep two reopens per ticket and 48 hours after each resolution. Exclude non-working days, wait for confirmation or expiry before closing, then refer recurring issues to senior staff. | SR-12/14 allow two reopens up to and including 48 elapsed hours after the latest resolution, only while Resolved. Staff can close immediately. Closing removes the opportunity to reopen. |
| 4. Who can read a ticket? | Requesters should see their own tickets, staff only assigned or authorised tickets and coordinators their area. Deny anonymous access before using real records. | An ID locates a ticket. There is no identity check. SR-23 restricts status and priority actions to local Development. Assignment, reading and listing lack this protection. Keep the demonstration isolated and synthetic. |
| 5. Who should hear about escalation? | Notify the assignee, plus the coordinator for High. Route unassigned requests to a team lead and persistent delays to the coordinator. | SR-18/19 show unanswered overdue tickets on the dashboard. Staff must check it. The reviewer accepted a dashboard for this prototype. Delivery channels and recipients remain undefined. |

## Disposition for the assessed release · 1 January 2027

The release predates this review. The decisions below describe the scope of this documentation update. Proposed product changes require a future decision and tests. No new customer sign-off or team vote is implied.

| Finding | Disposition and rationale | Verification or next check |
| --- | --- | --- |
| First response and priority changes | Clarify SR-15/17 now. Starting work measures internal pickup. Recomputing from the current priority can change a past result. | A first response at hour 5 is Late for High and OnTime after a change to Medium. Before performance reporting, preserve the original assessment and record requester communication separately. |
| Early closure and repeated incidents | Retain the tested release rules and document the gap. A confirmation policy would change permitted transitions. | Test confirmation, expiry and referral after two reopens if adopted. A reopened ticket retains its first response and has no new escalation clock. |
| Real identities and assignment | Restrict use to synthetic examples. Require verified accounts, server-side permissions and ownership checks before real use. | Include access checks for direct links, dashboard and assignment. Replace free-text staff names. Agree a retention policy. |
| Calendar, classification and notifications | Record as future scope. Operating hours, priority criteria, recipients, resolution targets and escalation intervals require a service owner. | Test a Friday ticket, a public holiday, a campus outage and an unassigned overdue incident before adoption. |
| Documentation | Correct the question reference to §11 and permit zero history events for legacy rows in the class diagram. | Compare §10 scenarios with §11 questions and the optional creation timestamp in the domain class. |
| Other suggestions | Local time display, extra categories, attachments, reporting and satisfaction surveys remain outside this release. | Revisit after service policy, privacy and storage decisions. |

## Questions still open

Who provides holiday cover, who owns unassigned work and what impact merits High? Should closure need confirmation? Should a reopen restart the clock, and who takes a case after the second reopen? How long should records be kept and which university identity provider could verify users?

[Requirements](requirements.md) · [Diagrams](uml.md) · [Release operations](operations.md)
