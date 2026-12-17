using System;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Pages.Tickets;

public partial class DetailsModel : PageModel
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

        SupportTicket = ticket;
        if (!ModelState.IsValid)
            return Page();

        try
        {
            ticket.AssignTo(StaffName);
        }
        catch (ArgumentException ex) when (ex.ParamName == "staffName")
        {
            ModelState.AddModelError(nameof(StaffName), "Staff name is required.");
            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty, "The ticket changed. Check its current status.");
            return await OnGetAsync(id);
        }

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