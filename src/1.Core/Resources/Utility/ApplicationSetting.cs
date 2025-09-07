namespace testi.Core.Resources.Utility;

public class ApplicationSetting
{
    public bool? MFA { get; set; } = false;

    public SMSetting? SMSetting { get; set; }

    public Auth? Auth { get; set; }

    public PaymentSetting PaymentSetting { get; set; }

}

public class PaymentSetting
{
    public string MerchantID { get; set; }
    public string CallbackURL { get; set; }
    public string Description { get; set; }
}

public class Auth
{
    public string SecretKey { get; set; }

    public int TokenizationDay { get; set; }

    public string Audience { get; set; }

    public string Issuer { get; set; }

    public int OTPExpirationInMinutes { get; set; }

}

public class SMSetting
{

    public string ApiKey { get; set; }
    public string OtpPattern { get; set; }
}
