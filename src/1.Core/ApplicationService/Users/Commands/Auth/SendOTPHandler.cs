
using testi.Core.Contracts.Users.Commands;
using testi.Core.Contracts.Users.Queries;
using testi.Core.Contracts.Utility;
using testi.Core.RequestResponse.Users.Commands.Auth.Login;
using testi.Core.Resources.Entity;
using testi.Core.Resources.Utility;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace IS.Core.ApplicationService.Users.Commands.Login;

public class SendOTPHandler(ZaminServices zaminServices, IUserCommandRepository commandRepository,
    ApplicationSetting applicationSetting, IUserQueryRepository queryRepository, ISenderSMS senderSMS)
    : CommandHandler<SendOTPCommand>(zaminServices)
{

    private readonly IUserCommandRepository _commandRepository = commandRepository;
    private readonly IUserQueryRepository _queryRepository = queryRepository;
    private readonly ApplicationSetting _applicationSetting = applicationSetting;
    private readonly ISenderSMS _senderSMS = senderSMS;
    public override async Task<CommandResult> Handle(SendOTPCommand command)
    {
        var phoneNumber = command.PhoneNumber.Fix();

        var user = await _commandRepository.GetByPhoneNumberAsync(command.PhoneNumber);

        if (user is null)
        {
            return await ResultAsync(ApplicationServiceStatus.NotFound);
        }
        if (user.HashedOTP != null)
        {
            var expireOtp = user.OTPCreationDate.Value.AddMinutes(_applicationSetting.Auth.OTPExpirationInMinutes);
            if (expireOtp > DateTime.Now)
            {
                return await OkAsync();
            }
        }

        //#todo در صورتی کد بفرسته که قبلی منقضی شده باشد.
        var OTP = Generate_otp();


        var resSendOtp = _senderSMS.SendOTP(Receptor: phoneNumber, OTPcode: OTP);

        if (!resSendOtp)
        {
            AddMessage("Send otp failed");
            return await ResultAsync(ApplicationServiceStatus.InvalidDomainState);
        }
        user.SetOTP(OTP);
        await _commandRepository.CommitAsync();


        return await OkAsync();

    }

    private string Generate_otp()
    {
        char[] charArr = UserConsts.charsAllowdOtoCode.ToCharArray();
        string strrandom = string.Empty;
        Random objran = new Random();
        for (int i = 0; i < UserConsts.LengthOtpCode; i++)
        {
            //It will not allow Repetation of Characters
            int pos = objran.Next(1, charArr.Length);
            if (!strrandom.Contains(charArr.GetValue(pos).ToString()))
                strrandom += charArr.GetValue(pos);
            else i--;
        }
        return strrandom;
    }
}