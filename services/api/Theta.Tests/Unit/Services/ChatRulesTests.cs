using FluentAssertions;
using Theta.Application.Common.Rules;
using Xunit;

namespace Theta.Tests.Unit.Services;

public class ChatRulesTests
{
    [Theory]
    [InlineData("Hello there")]
    [InlineData("Can we meet at 5?")]
    [InlineData("I like traveling")]
    public void ValidateMessage_ShouldPass_ForSafeContent(string body)
    {
        var act = () => ChatRules.ValidateMessage(body);
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("Check this https://google.com")]
    [InlineData("http://malware.site")]
    public void ValidateMessage_ShouldThrow_ForUrls(string body)
    {
        var act = () => ChatRules.ValidateMessage(body);
        act.Should().Throw<Theta.Application.Common.Exceptions.MessageBlockedException>().WithMessage("Links are not allowed*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForObfuscatedUrl()
    {
        var act = () => ChatRules.ValidateMessage("hxxps://example.com");
        act.Should().Throw<Theta.Application.Common.Exceptions.MessageBlockedException>().WithMessage("Links are not allowed*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForEmail()
    {
        var act = () => ChatRules.ValidateMessage("My email is bob@test.com");
        act.Should().Throw<Theta.Application.Common.Exceptions.MessageBlockedException>().WithMessage("Contact details are not allowed*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForPhone()
    {
        var act = () => ChatRules.ValidateMessage("Call me 1234567890");
        act.Should().Throw<Theta.Application.Common.Exceptions.MessageBlockedException>().WithMessage("Contact details are not allowed*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForWhatsapp()
    {
        var act = () => ChatRules.ValidateMessage("Message me on WhatsApp");
        act.Should().Throw<Theta.Application.Common.Exceptions.MessageBlockedException>().WithMessage("External messaging is not allowed*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForObfuscatedEmail()
    {
        var act = () => ChatRules.ValidateMessage("john (at) gmail (dot) com");
        act.Should().Throw<Theta.Application.Common.Exceptions.MessageBlockedException>().WithMessage("Contact details are not allowed*");
    }
}
