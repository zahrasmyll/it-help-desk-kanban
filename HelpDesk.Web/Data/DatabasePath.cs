using Microsoft.Extensions.Configuration;

namespace HelpDesk.Web.Data;

public static class DatabasePath
{
    public const string SettingName = "HELPDESK_DB_PATH";

    // Docker mounts a volume and sets HELPDESK_DB_PATH so tickets survive a restart.
    // Without the setting the database stays next to the app, as before.
    public static string Resolve(IConfiguration configuration, string contentRootPath)
    {
        var configured = configuration[SettingName];
        if (string.IsNullOrWhiteSpace(configured))
            return Path.Combine(contentRootPath, "helpdesk.db");

        var folder = Path.GetDirectoryName(configured);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        return configured;
    }
}
