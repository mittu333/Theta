using FluentAssertions;
using Theta.Application.Common.Rules;
using Xunit;

namespace Theta.Tests.Unit.Services;

public class ChatRulesTests
{
    [Theory]
    [InlineData("Hello there", true)]
    [InlineData("Can we meet at 5?", false)]
    [InlineData("I like traveling", false)]
    public void ValidateMessage_ShouldPass_ForSafeContent(string body, bool isUnlocked)
    {
        var act = () => ChatRules.ValidateMessage(body, isUnlocked);
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("Check this https://google.com")]
    [InlineData("http://malware.site")]
    public void ValidateMessage_ShouldThrow_ForUrls(string body)
    {
        var act = () => ChatRules.ValidateMessage(body, isUnlocked: true); // Blocked even if unlocked
        act.Should().Throw<InvalidOperationException>().WithMessage("Links are not allowed*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForEmail_WhenLocked()
    {
        var act = () => ChatRules.ValidateMessage("My email is bob@test.com", isUnlocked: false);
        act.Should().Throw<InvalidOperationException>().WithMessage("Contact details are hidden*");
    }

    [Fact]
    public void ValidateMessage_ShouldThrow_ForPhone_WhenLocked()
    {
        var act = () => ChatRules.ValidateMessage("Call me 1234567890", isUnlocked: false);
        act.Should().Throw<InvalidOperationException>().WithMessage("Contact details are hidden*");
    }

    [Fact]
    public void ValidateMessage_ShouldPass_ForEmail_WhenUnlocked()
    {
        var act = () => ChatRules.ValidateMessage("My email is bob@test.com", isUnlocked: true);
        act.Should().NotThrow();
    }
}
