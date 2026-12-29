using System.Net;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Pages.Tickets;

public partial class DetailsModel
{
    // The course prototype has no login. Never trust a posted role outside a local demo.
    public bool LocalDemo =>
        HttpContext.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment()
        && HttpContext.Connection.RemoteIpAddress is { } ip
        && IPAddress.IsLoopback(ip);

    public DateTimeOffset Now =>
        (HttpContext.RequestServices.GetService<TimeProvider>() ?? TimeProvider.System).GetUtcNow();

    public async Task<IActionResult> OnPostChangeAsync(
        [FromRoute] Guid id, TicketStatus? next, TicketRole? role, int? version, string? resolution)
    {
        if (!LocalDemo) return StatusCode(StatusCodes.Status403Forbidden);

        var ticket = await _db.Tickets.SingleOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        SupportTicket = ticket;

        if (!ModelState.IsValid || next is null || role is null || version is null)
            return BadRequest();
        if (version != ticket.History.Count)
            return ConflictPage();

        try
        {
            ticket.Change(next.Value, role.Value, Now, resolution);
        }
        catch (InvalidOperationException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return Page();
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return await ReloadConflictAsync(id);
        }
        catch (DbUpdateException ex) when (ex.InnerException is
            Microsoft.Data.Sqlite.SqliteException { SqliteExtendedErrorCode: 1555 })
        {
            // Another request inserted the same (ticket, step) first.
            return await ReloadConflictAsync(id);
        }

        return RedirectToPage("./Details", new { id });
    }

    public async Task<IActionResult> OnPostPriorityAsync(
        [FromRoute] Guid id, TicketPriority? priority, TicketRole? role)
    {
        if (!LocalDemo) return StatusCode(StatusCodes.Status403Forbidden);

        var ticket = await _db.Tickets.SingleOrDefaultAsync(t => t.Id == id);
        if (ticket is null) return NotFound();
        SupportTicket = ticket;

        if (priority is not { } next || !Enum.IsDefined(next) || role is null)
            return BadRequest();

        try
        {
            ticket.ChangePriority(next, role.Value);
        }
        catch (InvalidOperationException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return Page();
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return await ReloadConflictAsync(id);
        }

        return RedirectToPage("./Details", new { id });
    }

    private async Task<IActionResult> ReloadConflictAsync(Guid id)
    {
        _db.ChangeTracker.Clear();
        var result = await OnGetAsync(id);
        return SupportTicket is null ? result : ConflictPage();
    }

    private IActionResult ConflictPage()
    {
        ModelState.AddModelError(string.Empty, "This ticket changed. Check its current status and try again.");
        return Page();
    }
}
