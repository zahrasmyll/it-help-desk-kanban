using HelpDesk.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton(TimeProvider.System);

var databasePath = DatabasePath.Resolve(
    builder.Configuration,
    builder.Environment.ContentRootPath);

builder.Services.AddDbContext<HelpDeskDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
    db.InitializeSchema();
    db.EnsureWorkflowSchema();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

// HD-12: smoke check for CI and operators. The body never includes paths or exception details.
app.MapGet("/health", async (HelpDeskDbContext db, ILogger<Program> log) =>
{
    if (await db.Database.CanConnectAsync())
        return Results.Text("Healthy");

    log.LogWarning("Health check failed: the ticket database cannot be opened.");
    return Results.Text("Unhealthy", statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.Run();