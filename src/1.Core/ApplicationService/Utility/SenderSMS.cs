using testi.Core.Contracts.Utility;
using testi.Core.Resources.Utility;
using Kavenegar;
using Microsoft.Extensions.Logging;

namespace testi.Core.ApplicationService.Utility;

public class SenderSMS : ISenderSMS
{
    private readonly ApplicationSetting _applicationSetting;

    private readonly ILogger<SenderSMS> _logger;

    private KavenegarApi Provider { get; }
    public SenderSMS(ApplicationSetting applicationSetting, ILogger<SenderSMS> logger)
    {
        _applicationSetting = applicationSetting;

        Provider = new KavenegarApi(_applicationSetting.SMSetting.ApiKey);

        _logger = logger;
    }


    public bool SendOTP(string Receptor, string OTPcode)
    {
        try
        {

            var result = Provider.VerifyLookup(Receptor, OTPcode, _applicationSetting.SMSetting.OtpPattern);
            if (result.Status == 5)
                return true;

            _logger.LogError($"KavenegarApi invoke return {result.Status} code  ");
            return false;

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.ToString());
            return false;
        }



    }

    public Task SendSMS(string Receptor, string Message)
    {
        //var date = DateTime.Now;
        //kavenegarApi.Send("0990", Receptor, Message);
        return Task.CompletedTask;
    }


}