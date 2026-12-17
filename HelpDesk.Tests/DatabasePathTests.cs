using System.Collections.Generic;
using System.IO;
using HelpDesk.Web.Data;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace HelpDesk.Tests;

public class DatabasePathTests
{
    private static IConfiguration Config(string? value) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["HELPDESK_DB_PATH"] = value
            })
            .Build();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_WithoutSetting_UsesHelpdeskDbInContentRoot(string? value)
    {
        var contentRoot = Path.Combine(Path.GetTempPath(), "helpdesk-root");

        var path = DatabasePath.Resolve(Config(value), contentRoot);

        Assert.Equal(Path.Combine(contentRoot, "helpdesk.db"), path);
    }

    [Fact]
    public void Resolve_WithSetting_UsesConfiguredPathAndCreatesItsFolder()
    {
        var folder = Path.Combine(Path.GetTempPath(), "helpdesk-" + Path.GetRandomFileName());
        var configured = Path.Combine(folder, "data", "tickets.db");

        try
        {
            var path = DatabasePath.Resolve(Config(configured), "/unused");

            Assert.Equal(configured, path);
            Assert.True(Directory.Exists(Path.GetDirectoryName(configured)));
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, recursive: true);
        }
    }
}
