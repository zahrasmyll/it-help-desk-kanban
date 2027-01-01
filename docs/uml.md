# IT Help Desk — UML models

Diagrams use Mermaid, which GitHub renders. They describe the code at the HD-13 revision and refer to the requirement IDs in [requirements.md](requirements.md).

## 1. Use case diagram

Mermaid has no native use case diagram. Actors are shown as rounded nodes, use cases as ellipses, and the box is the system boundary.

```mermaid
flowchart LR
    R([Requester])
    S([IT staff])
    C([IT coordinator])
    CI([CI pipeline])
    subgraph System["IT Help Desk (system boundary)"]
        UC1((Create ticket))
        UC2((View ticket))
        UC3((Reopen ticket))
        UC4((Assign ticket))
        UC5((Change status))
        UC6((Change priority))
        UC7((View dashboard))
        UC8((View escalated tickets))
        UC9((Check health))
    end
    R --- UC1
    R --- UC2
    R --- UC3
    S --- UC2
    S --- UC4
    S --- UC5
    S --- UC6
    C --- UC7
    C --- UC8
    CI --- UC9
    UC8 -. extends .-> UC7
```

| Use case | Requirements |
| --- | --- |
| Create ticket | UR-01, SR-01 to SR-06, SR-16 |
| View ticket | UR-02, SR-04 |
| Reopen ticket | UR-05, SR-14 |
| Assign ticket | UR-03, SR-09 to SR-11 |
| Change status | UR-04, SR-12, SR-13, SR-23 |
| Change priority | SR-16, SR-17, SR-23 |
| View dashboard / escalated tickets | UR-06, UR-07, SR-07, SR-08, SR-19 |
| Check health | SR-21 |

Requester and staff describe intended actors. The local Development guard covers status and priority changes only. Reading and assignment do not verify identity (SR-23).

## 2. Class diagram (core domain and storage)

```mermaid
classDiagram
    class Ticket {
        +Guid Id
        +TicketStatus Status
        +TicketPriority Priority
        +string Subject
        +string Description
        +string Category
        +string? AssignedStaff
        +DateTimeOffset? CreatedUtc
        +DateTimeOffset? FirstResponseUtc
        +DateTimeOffset? ResponseDueUtc
        +int ReopenCount
        +Create(subject, description, category, createdUtc, priority)$ Ticket
        +AssignTo(staffName)
        +Change(next, role, now, resolution)
        +ChangePriority(next, role)
        +ResponseAt(now) ResponseState
        +IsEscalated(now) bool
        +ResponseLimitFor(priority)$ TimeSpan
        +EscalationQueue(tickets, now)$ List~Ticket~
    }
    class TicketEvent {
        <<record>>
        +int Step
        +TicketStatus Status
        +DateTimeOffset AtUtc
        +string? Resolution
    }
    class TicketStatus {
        <<enumeration>>
        Open
        InProgress
        Resolved
        Closed
    }
    class TicketPriority {
        <<enumeration>>
        Low
        Medium
        High
    }
    class TicketRole {
        <<enumeration>>
        Staff
        Requester
    }
    class ResponseState {
        <<enumeration>>
        Unknown
        Pending
        Overdue
        OnTime
        Late
    }
    class HelpDeskDbContext {
        +DbSet~Ticket~ Tickets
        +InitializeSchema()
        +EnsureWorkflowSchema()
    }
    Ticket "1" *-- "0..*" TicketEvent : history
    Ticket --> TicketStatus
    Ticket --> TicketPriority
    Ticket ..> TicketRole : uses
    Ticket ..> ResponseState : returns
    HelpDeskDbContext "1" o-- "0..*" Ticket : stores
```

- A new ticket starts with a creation event (step 0) and gains an event for each accepted status change. A legacy row may have no events. Without step 0, the creation time and response deadline are unknown. Events are stored in `TicketEvents` with the key (TicketId, Step).
- Tickets created before HD-08 have no step-0 event, so `CreatedUtc` and `ResponseDueUtc` are null.
- `EnsureWorkflowSchema` is an extension method in `WorkflowSchema`; it is shown on the context for brevity.

## 3. Sequence diagram: staff resolves a ticket (normal path)

```mermaid
sequenceDiagram
    actor Staff
    participant Page as DetailsModel (Change handler)
    participant T as Ticket
    participant DB as HelpDeskDbContext / SQLite
    Staff->>Page: POST next=Resolved, role=Staff, version=2, resolution="Replaced cable"
    Page->>Page: LocalDemo? (Development and loopback)
    Page->>DB: load ticket with history
    DB-->>Page: ticket (InProgress, 2 events)
    Page->>Page: version == history count
    Page->>T: Change(Resolved, Staff, now, "Replaced cable")
    T->>T: check decision table and resolution
    T-->>Page: event step 2 added, Status = Resolved
    Page->>DB: SaveChanges
    DB-->>Page: saved
    Page-->>Staff: 302 redirect to details
```

## 4. Sequence diagram: stale form and concurrent change (failure path)

```mermaid
sequenceDiagram
    actor A as Staff tab A
    actor B as Staff tab B
    participant Page as DetailsModel (Change handler)
    participant T as Ticket
    participant DB as SQLite
    Note over A,B: Both tabs show the ticket with version = 1 (Open)
    A->>Page: POST next=InProgress, version=1
    Page->>DB: load ticket
    Page->>T: Change(InProgress, Staff, now)
    Page->>DB: SaveChanges
    Page-->>A: 302 redirect
    B->>Page: POST next=InProgress, version=1
    Page->>DB: load ticket (history count is now 2)
    alt version differs from history count
        Page-->>B: page with "This ticket changed. Check its current status and try again."
    else both requests passed the version check at the same moment
        Page->>DB: SaveChanges
        DB-->>Page: unique key (TicketId, Step) violated or concurrency token changed
        Page->>DB: reload ticket
        Page-->>B: same conflict message, nothing saved
    end
```

The status column is a concurrency token and (TicketId, Step) is the primary key of `TicketEvents`, so the second writer cannot append a duplicate step.

## 5. State diagram: ticket lifecycle

```mermaid
stateDiagram-v2
    [*] --> Open : Create (requester)
    Open --> InProgress : staff start work [first time: first response]
    InProgress --> Resolved : staff resolve [resolution nonblank]
    Resolved --> Closed : staff close
    Resolved --> Open : requester reopen [fewer than 2 reopens, at most 48 h since resolution]
    Closed --> [*]

    state Open {
        [*] --> Waiting
        Waiting --> Escalated : deadline passed [no first response]
        Escalated --> Waiting : staff raise limit by lowering priority
    }
```

- Limits by priority (SR-15 v2): High 4 h, Medium 24 h, Low 72 h.
- Escalation is a derived condition, not a stored status. It applies only while there has been no first response, so a reopened ticket is never escalated again.
- Priority can change in Open and InProgress only (SR-17).

## Relation to requirements and design changes

| Change | Diagrams affected |
| --- | --- |
| HD-07 added `AssignedStaff` | Class |
| HD-08 added `TicketEvent`, roles and the lifecycle | Class, state, both sequences |
| HD-11 (CR-01) added `TicketPriority`, deadlines and escalation | Class, state (Open substates), use case "View escalated tickets" |
| HD-12 added the health check | Use case "Check health" |

## Architecture and decisions

| Layer | Responsibility | Interface |
| --- | --- | --- |
| Razor Pages (`Pages/Tickets`) | HTTP, validation messages, local-demo guard | HTML forms; `/health` endpoint in `Program.cs` |
| Domain (`Domain/Ticket*.cs`) | All business rules; no I/O | `Ticket` methods listed above |
| Storage (`Data/`) | EF Core mapping, additive schema upgrades | `HelpDeskDbContext`, SQLite file from `HELPDESK_DB_PATH` |

1. **Rules in the domain class, not in page handlers.** Tests cover every rule without HTTP or a database, which gives fast Red–Green cycles and 100% line coverage of the Domain folder. Trade-off: the page handlers repeat a small amount of error mapping.
2. **SQLite with in-place additive upgrades instead of EF migrations.** One file, no server, easy Docker volume. Trade-off: each upgrade needs a hand-written check and a test with an older schema (TicketSchemaTests, PriorityPersistenceTests), and DF-04 and DF-05 came from this choice.
3. **Status and priority actions limited to the local demo.** Keeps the course scope without building authentication. Trade-off: the deployed container cannot demonstrate the workflow buttons (documented in the README).
