# HD-05 TDD Evidence

Work item: GitHub issue #1
Pull request: #2
Test command: dotnet test .\HelpDesk.Tests\HelpDesk.Tests.csproj

| Rule | Red commit | Observed failure | Green commit |
| --- | --- | --- | --- |
| SR-01: Reject a blank subject | 473620d | The new test failed because ticket creation did not reject the blank subject. | 8056cf1 |
| SR-02: Store ticket details | eae6f1d | The new assertions failed because the ticket fields did not retain the supplied values. | a8b7bbc |
| SR-03: Assign an ID and Open status | 9405d80 | The new test failed because a new ticket had an empty ID and the status behavior was missing. | 4eb3a5c |
| SR-05: Reject invalid categories (HD-06) | 2a9f11d | `Create_RejectsInvalidCategory` failed for `Printer`, empty, whitespace and `network` because `Ticket.Create` accepted any category. | ea5cd4a |
| SR-06: Show category error on the form (HD-06) | 7335134 | `InvalidCategory_ShowsErrorAndDoesNotCreateTicket` failed with an unhandled `ArgumentException` from the create page. | 05c6202 |

Refactor commit: 22dacfe renamed the ticket tests to describe their behavior more clearly while keeping the tests passing.

HD-05 recorded three Red–Green examples and HD-06 (issue #3) recorded two more, giving five recorded cycles.