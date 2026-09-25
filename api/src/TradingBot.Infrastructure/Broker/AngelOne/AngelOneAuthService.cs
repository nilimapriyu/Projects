using OtpNet;

namespace TradingBot.Infrastructure.Broker.AngelOne;

public class AngelOneAuthService
{
    public string GenerateTotp(string totpSecret)
    {
        if (string.IsNullOrWhiteSpace(totpSecret)) return string.Empty;
        try
        {
            var bytes = Base32Encoding.ToBytes(totpSecret.Trim().Replace(" ", ""));
            var totp = new Totp(bytes);
            return totp.ComputeTotp();
        }
        catch
        {
            return string.Empty;
        }
    }
}
