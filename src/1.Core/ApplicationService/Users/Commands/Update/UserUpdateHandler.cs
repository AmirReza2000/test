using testi.Core.Contracts.Users.Commands;
using testi.Core.Contracts.Users.Queries;
using testi.Core.Domain.Users.Entities;
using testi.Core.RequestResponse.Users.Commands.Update;
using testi.Core.Resources;
using testi.Core.Resources.Messages;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Commands.Update;

public class UserUpdateHandler : CommandHandler<UserUpdateCommand>
{
    private readonly IUserCommandRepository _commandRepository;
    private readonly IUserQueryRepository _userQueryRepository;
    public UserUpdateHandler(ZaminServices zaminServices, IUserCommandRepository commandRepository, IUserQueryRepository userQueryRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
        _userQueryRepository = userQueryRepository;
    }

    public override async Task<CommandResult> Handle(UserUpdateCommand command)
    {
        var userId = _zaminServices.UserInfoService.UserIdOrDefault();

        if (!int.TryParse(userId, out int userIdInt) || userIdInt < 0)
        {
            throw new InvalidEntityStateException("User Not Found");
        }

        User entity = await _commandRepository.GetAsync(userIdInt);

        if (entity is null)
        {
            throw new InvalidEntityStateException("User Not Found");
        }

        if (entity.PhoneNumber != command.PhoneNumber)
        {

            var res = await _userQueryRepository.IsUserExistAsync(phoneNumber: command.PhoneNumber);
            if (res)
            {
                result.Status = ApplicationServiceStatus.InvalidDomainState;

                var errorMessage = string.Format
               (format: Errors.AlreadyExists,
               arg0: DataDictionary.CellPhoneNumber);

                result.AddMessage(errorMessage);

                return result;
            }
        }
        entity.EmailAddress = command.EmailAddress;

        entity.PhoneNumber = command.PhoneNumber;


        await _commandRepository.CommitAsync();

        return Ok();
    }
}