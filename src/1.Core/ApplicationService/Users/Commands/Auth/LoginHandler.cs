using testi.Core.Contracts.Users.Commands;
using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Commands.Auth.Login;
using testi.Core.Resources.Utility;
using IdentityModel;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Commands.Auth;

public class LoginHandler(ZaminServices zaminServices, IUserCommandRepository commandRepository, ApplicationSetting applicationSetting, IUserQueryRepository queryRepository, IConfiguration configuration) : CommandHandler<LoginCommand, LoginResult>(zaminServices)
{

    private readonly IUserCommandRepository _commandRepository = commandRepository;
    private readonly IUserQueryRepository _queryRepository = queryRepository;
    private readonly ApplicationSetting? _applicationSetting = applicationSetting;
    private readonly IConfiguration _configuration = configuration;
    public override async Task<CommandResult<LoginResult>> Handle(LoginCommand command)
    {
        var phoneNumber = command.PhoneNumber.Fix();
        var otpCode = command.OTPCode.Fix();

        var user = await _commandRepository.GetByPhoneNumberAsync(phoneNumber: phoneNumber);
        var loginResult = new LoginResult();
        if (user is null)
        {
            loginResult.eLoginResult = eLoginResult.UserNotFound;
            return await ResultAsync(loginResult, ApplicationServiceStatus.Ok);
        }
        if (user.HashedOTP == otpCode.HashString())
        {
            if (user.OTPCreationDate.Value.AddMinutes(_applicationSetting.Auth.OTPExpirationInMinutes) > DateTime.Now)
            {
                if (user.PhoneNumberConfirmed == false)
                    user.PhoneNumberConfirmed = true;
                if (user.IsLockout)
                {
                    if (user.LockoutEnd >= DateTime.UtcNow)
                    {
                        loginResult.eLoginResult = eLoginResult.UserLock;
                        return await ResultAsync(loginResult, ApplicationServiceStatus.Ok);

                    }
                    else
                    {
                        //#TODO log Event
                        user.Unlock();
                    }
                }
                var claims = new List<Claim>
            {
                new Claim(JwtClaimTypes.Subject, user.Id.ToString()),
                new Claim(JwtClaimTypes.Name,user.FirstName),
                new Claim(JwtClaimTypes.PhoneNumber, user.PhoneNumber),
                new Claim(JwtClaimTypes.Role, user.Role),
                new Claim(JwtClaimTypes.FamilyName, user.LastName),
                new Claim(JwtClaimTypes.Email, user.EmailAddress),
            };

                var token = CreateToken(claims, command.RememberMe);

                user.UserLogin();

                await _commandRepository.CommitAsync();

                loginResult.eLoginResult = eLoginResult.Success;

                loginResult.Token = token;

                return await OkAsync(loginResult);

            }
            else
            {
                await _commandRepository.CommitAsync();
                loginResult.eLoginResult = eLoginResult.CodeHasExpired;
                return await ResultAsync(loginResult, ApplicationServiceStatus.Ok);
            }

        }
        else
        {
            await _commandRepository.CommitAsync();
            loginResult.eLoginResult = eLoginResult.UserNotFound;
            return await ResultAsync(loginResult, ApplicationServiceStatus.Ok);
        }
    }
    private string CreateToken(List<Claim> claims, bool rememberMe)
    {
        // Your token generation logic here
        // This should create a JWT with appropriate expiration based on rememberMe
        // Example:
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_applicationSetting.Auth.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = rememberMe ?
            DateTime.UtcNow.AddDays(_applicationSetting.Auth.TokenizationDay) :
            DateTime.UtcNow.AddHours(2);

        var token = new JwtSecurityToken(
            issuer: _applicationSetting.Auth.Issuer,
        audience: _applicationSetting.Auth.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}