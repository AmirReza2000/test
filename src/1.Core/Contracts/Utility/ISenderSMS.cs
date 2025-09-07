using Zamin.Extensions.DependencyInjection.Abstractions;

namespace testi.Core.Contracts.Utility;
public interface ISenderSMS : ISingletoneLifetime
{
    bool SendOTP(string Receptor, string OTPcode);
    Task SendSMS(string Receptor, string Message);
}

