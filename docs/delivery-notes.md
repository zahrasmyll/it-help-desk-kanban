# Delivery notes · v0.2.0

[Evidence index](evidence-index.md) · [Setup](../README.md) · [Release source](https://github.com/zahrasmyll/it-help-desk-kanban/tree/747f5e3bba7a0f5f59061049785bc811a44d9e28)

## Contributions and cross-review

| Contributor | Requirements, implementation and test evidence | Review example |
| --- | --- | --- |
| Zahra Ismayilli | [HD-05](https://github.com/zahrasmyll/it-help-desk-kanban/pull/2) intake and persistence, [HD-10](https://github.com/zahrasmyll/it-help-desk-kanban/pull/12) database path and packaging, [Docker rehearsal](https://github.com/zahrasmyll/it-help-desk-kanban/actions/runs/52970416708) and final review documentation | [#14](https://github.com/zahrasmyll/it-help-desk-kanban/pull/14) identified missing build and container naming steps. Approved the correction. |
| Büşra Pehlivanlar | [HD-06](https://github.com/zahrasmyll/it-help-desk-kanban/pull/4) category validation, [HD-09](https://github.com/zahrasmyll/it-help-desk-kanban/pull/6) counts and filters, [HD-11](https://github.com/zahrasmyll/it-help-desk-kanban/pull/13) priority, [HD-12](https://github.com/zahrasmyll/it-help-desk-kanban/pull/14) rollback, [HD-13](https://github.com/zahrasmyll/it-help-desk-kanban/pull/15) evidence and [follow-up](https://github.com/zahrasmyll/it-help-desk-kanban/pull/16) | [#2](https://github.com/zahrasmyll/it-help-desk-kanban/pull/2) and [#12](https://github.com/zahrasmyll/it-help-desk-kanban/pull/12) |
| Mehmet Mert Yiğit | [HD-07](https://github.com/zahrasmyll/it-help-desk-kanban/pull/10) assignment, existing-database upgrades, handler tests and concurrency | [#13](https://github.com/zahrasmyll/it-help-desk-kanban/pull/13) identified a misleading older-ticket warning (DF-08). |
| Aykhan Bakhshizada | [HD-08](https://github.com/zahrasmyll/it-help-desk-kanban/pull/9) transition rules, event history and controlled-time tests. [Independent setup](https://github.com/zahrasmyll/it-help-desk-kanban/pull/15#issuecomment-8234756707). | [#10](https://github.com/zahrasmyll/it-help-desk-kanban/pull/10), [#16](https://github.com/zahrasmyll/it-help-desk-kanban/pull/16) and the retrospective check of #15 |

## Demonstration

Use a fresh working folder and the README's local Development profile. Keep test data fictional. Submit a blank subject to see validation, then create a High Network request and save its URL. Assign a staff name, start work, resolve with a note, reopen as requester, start again, resolve and close. Check the history and dashboard after restart. For the timing boundary, use the automated [priority tests](../HelpDesk.Tests/PriorityEscalationTests.cs) with a controlled clock. The Docker container demonstrates persistence and health, with status and priority controls unavailable.

## Dependencies and licence references

The web project uses .NET 10, ASP.NET Core and EF Core SQLite 10.0.15 (MIT), with SQLite (public domain). The test project uses Microsoft.AspNetCore.Mvc.Testing 10.0.15, Microsoft.NET.Test.Sdk 17.14.1 and coverlet.collector 6.0.4 (MIT), plus xUnit 2.9.3 and xunit.runner.visualstudio 3.1.4 (Apache-2.0). See the [web](../HelpDesk.Web/HelpDesk.Web.csproj) and [test](../HelpDesk.Tests/HelpDesk.Tests.csproj) package references. The [Dockerfile](../Dockerfile) declares the SDK and runtime images.

Bundled client assets retain their upstream notices: [Bootstrap](../HelpDesk.Web/wwwroot/lib/bootstrap/LICENSE), [jQuery](../HelpDesk.Web/wwwroot/lib/jquery/LICENSE.txt), [jQuery Validation](../HelpDesk.Web/wwwroot/lib/jquery-validation/LICENSE.md) and [Unobtrusive Validation](../HelpDesk.Web/wwwroot/lib/jquery-validation-unobtrusive/LICENSE.txt). No change to the project licence is implied.

## Assistance and corrections

The team used ChatGPT/Codex for rule analysis, test and implementation assistance, verification and documentation. [HD-08](HD-08.md) records corrections to history persistence and local role checks. Büşra reported Claude assistance on HD-11 through HD-13. Regression tests and PR reviews exposed errors including the rollback default and the view condition in [DF-05 and DF-08](defect-log.md).

AI also helped organise the external review notes and compile the report. The final documentation corrects the SRS reference to §11, the cardinality of history for older rows and the distinction between elapsed and working hours. The release CI log, rollback jobs, repository history and supplied feedback are the evidence for these statements. The simulated coordinator did not run an additional installation.
