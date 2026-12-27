using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Data;

public static class WorkflowSchema
{
    // EnsureCreated skips existing SQLite databases. Keep the original ticket rows
    // untouched and leave their unknown creation times unset.
    public static void EnsureWorkflowSchema(this HelpDeskDbContext db)
    {
        db.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS "TicketEvents" (
                "TicketId" TEXT NOT NULL REFERENCES "Tickets" ("Id") ON DELETE CASCADE,
                "Step" INTEGER NOT NULL,
                "Status" TEXT NOT NULL,
                "AtUtc" TEXT NOT NULL,
                "Resolution" TEXT NULL,
                PRIMARY KEY ("TicketId", "Step")
            );
            """);

        // HD-11: tickets created before priorities existed keep the 24-hour (Medium) deadline.
        var hasPriority = db.Database.SqlQueryRaw<int>(
            "SELECT 1 AS Value FROM pragma_table_info('Tickets') WHERE name = 'Priority'")
            .Any();
        if (!hasPriority)
            db.Database.ExecuteSqlRaw("ALTER TABLE Tickets ADD COLUMN Priority TEXT NOT NULL DEFAULT 'Medium'");
    }
}
