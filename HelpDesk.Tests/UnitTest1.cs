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
}