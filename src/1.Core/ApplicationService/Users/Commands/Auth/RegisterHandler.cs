using testi.Core.Contracts.Users.Commands;
using testi.Core.Contracts.Users.Queries;
using testi.Core.Domain.Users.Entities;
using testi.Core.Domain.Users.ValueObjects;
using testi.Core.RequestResponse.Users.Commands.Auth.Login;
using testi.Core.Resources;
using testi.Core.Resources.Messages;
using testi.Core.Resources.Utility;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Commands.Auth;

public class RegisterHandler : CommandHandler<RegisterCommand, int>
{
    #region Properties

    private readonly IUserCommandRepository _commandRepository;
    private readonly IUserQueryRepository _queryRepository;
    #endregion /Properties

    #region Constructor

    public RegisterHandler(IUserCommandRepository commandRepository, ZaminServices zaminServices, IUserQueryRepository queryRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
        _queryRepository = queryRepository;
    }

    #endregion /Constructor

    #region Handler
    public override async Task<CommandResult<int>> Handle(RegisterCommand command)
    {
        var phoneNumber = command.PhoneNumber.Fix();
        var firstName = command.FirstName.Fix();
        var lastName = command.LastName.Fix();
        var EmailAddress = command.EmailAddress.Fix();

        var res = await _queryRepository.IsUserExistAsync(phoneNumber: phoneNumber);
        if (res)
        {
            result.Status = ApplicationServiceStatus.InvalidDomainState;

            var errorMessage = string.Format
           (format: Errors.AlreadyExists,
           arg0: DataDictionary.CellPhoneNumber);

            result.AddMessage(errorMessage);

            return result;
        }

        var entity = User.Create(
            emailAddress: EmailAddress,
            firstName: firstName,
            lastName: lastName,
            phoneNumber: phoneNumber,
            role: eRole.SimpleUser.ToString());

        await _commandRepository.InsertAsync(entity);
        await _commandRepository.CommitAsync();
        return await Task.FromResult(Ok(entity.Id));
    }
    #endregion /Handler
}