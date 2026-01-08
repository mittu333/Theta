using System.Text.RegularExpressions;

namespace Theta.Application.Common.Rules;

public static class ChatRules
{
    private static readonly Regex UrlRegex = new(@"https?://[^\s]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex PhoneRegex = new(@"\b\d{10}\b", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"[^@\s]+@[^@\s]+\.[^@\s]+", RegexOptions.Compiled);

    public static void ValidateMessage(string body, bool isUnlocked)
    {
        if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Message cannot be empty");

        if (UrlRegex.IsMatch(body))
        {
            throw new InvalidOperationException("Links are not allowed in chat.");
        }

        if (!isUnlocked)
        {
            if (PhoneRegex.IsMatch(body) || EmailRegex.IsMatch(body))
            {
                throw new InvalidOperationException("Contact details are hidden until unlock.");
            }
        }
    }
}
