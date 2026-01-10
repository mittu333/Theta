namespace Theta.Application.Common.Exceptions;

public sealed class MessageBlockedException : Exception
{
    public string Reason { get; }

    public MessageBlockedException(string reason, string message) : base(message)
    {
        Reason = reason;
    }
}
