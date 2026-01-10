namespace Theta.Application.DTOs.Payments;

public class UnlockContactDto
{
    public int MatchId { get; set; }
}

public class CreateCheckoutDto
{
    public int BundleSize { get; set; }
}

public class PaymentSessionDto
{
    public string SessionId { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
