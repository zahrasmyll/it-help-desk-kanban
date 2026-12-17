using System;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Pages.Tickets;

public class DetailsModel : PageModel
{
    private readonly HelpDeskDbContext _db;

    public DetailsModel(HelpDeskDbContext db)
    {
        _db = db;
    }

    public Ticket? SupportTicket { get; private set; }

    [BindProperty]
    public string? StaffName { get; set; }

    public async Task<IActionResult> OnPostAssignAsync([FromRoute] Guid id)
    {
        var ticket = await _db.Tickets.FindAsync(id);
        if (ticket is null)
            return NotFound();

        ticket.AssignTo(StaffName);
        await _db.SaveChangesAsync();
        return RedirectToPage("./Details", new { id });
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        SupportTicket = await _db.Tickets
            .AsNoTracking()
            .SingleOrDefaultAsync(ticket => ticket.Id == id);

        if (SupportTicket is null)
            return NotFound();

        return Page();
    }
}