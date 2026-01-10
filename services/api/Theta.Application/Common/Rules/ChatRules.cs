using System.Text.RegularExpressions;
using Theta.Application.Common.Exceptions;

namespace Theta.Application.Common.Rules;

public static class ChatRules
{
    private static readonly Regex UrlRegex = new(@"https?://[^\s]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex ObfuscatedUrlRegex = new(@"hxxps?://[^\s]+", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex PhoneRegex = new(@"\+?\d[\d\s().-]{7,}\d", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"[^@\s]+@[^@\s]+\.[^@\s]+", RegexOptions.Compiled);
    private static readonly Regex BlockedKeywords = new(@"\b(whatsapp|telegram)\b", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public static void ValidateMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Message cannot be empty");

        if (UrlRegex.IsMatch(body) || ObfuscatedUrlRegex.IsMatch(body))
        {
            throw new MessageBlockedException("URL_NOT_ALLOWED", "Links are not allowed in chat.");
        }

        if (PhoneRegex.IsMatch(body) || EmailRegex.IsMatch(body) || LooksLikeObfuscatedEmail(body))
        {
            throw new MessageBlockedException("CONTACT_NOT_ALLOWED", "Contact details are not allowed in chat.");
        }

        if (BlockedKeywords.IsMatch(body))
        {
            throw new MessageBlockedException("EXTERNAL_MESSAGING_NOT_ALLOWED", "External messaging is not allowed in chat.");
        }
    }

    private static bool LooksLikeObfuscatedEmail(string body)
    {
        var normalized = body.ToLowerInvariant();
        if (!(normalized.Contains(" at ") || normalized.Contains("(at)")))
        {
            return false;
        }

        return normalized.Contains(" dot ") || normalized.Contains("(dot)");
    }
}
