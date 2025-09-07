using testi.Core.RequestResponse.Users.Commands.Auth.Login;
using Microsoft.AspNetCore.Mvc;
using Zamin.EndPoints.Web.Controllers;

namespace testi.Endpoints.API.Users;

[Route("api/[controller]")]

public sealed class AuthController : BaseController
{
    #region Commands
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
        => await Create<LoginCommand, LoginResult>(command);

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
       => await Create<RegisterCommand, int>(command);

    [HttpPost("SendOTP")]
    public async Task<IActionResult> SendOTP([FromBody] SendOTPCommand command)
       => await Create(command);
    #endregion

}