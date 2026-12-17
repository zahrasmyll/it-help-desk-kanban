using System;
using HelpDesk.Web.Domain;
using Xunit;

namespace HelpDesk.Tests;

public class TicketTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_RejectsBlankSubject(string subject)
    {
        Assert.Throws<ArgumentException>(() =>
            Ticket.Create(subject, "Cannot connect to Wi-Fi", "Network"));
    }

    [Theory]
    [InlineData("Printer")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("network")]
    public void Create_RejectsInvalidCategory(string category)
    {
        var error = Assert.Throws<ArgumentException>(() =>
            Ticket.Create("Wi-Fi issue", "Cannot connect to Wi-Fi", category));

        Assert.Equal("category", error.ParamName);
    }

    [Theory]
    [InlineData("Network")]
    [InlineData("Account")]
    [InlineData("Hardware")]
    [InlineData("Software")]
    public void Create_AcceptsEachValidCategory(string category)
    {
        var ticket = Ticket.Create("Wi-Fi issue", "Cannot connect to Wi-Fi", category);

        Assert.Equal(category, ticket.Category);
    }

    [Fact]
    public void Create_WithValidDetails_StoresTicketData()
    {
        var ticket = Ticket.Create(
            "Wi-Fi issue",
            "Cannot connect to Wi-Fi",
            "Network");

        Assert.Equal("Wi-Fi issue", ticket.Subject);
        Assert.Equal("Cannot connect to Wi-Fi", ticket.Description);
        Assert.Equal("Network", ticket.Category);
    }
    [Fact]
public void Create_AssignsIdAndOpenStatus()
{
    var ticket = Ticket.Create(
        "Wi-Fi issue",
        "Cannot connect to Wi-Fi",
        "Network");

    Assert.NotEqual(Guid.Empty, ticket.Id);
    Assert.Equal(TicketStatus.Open, ticket.Status);
}
}