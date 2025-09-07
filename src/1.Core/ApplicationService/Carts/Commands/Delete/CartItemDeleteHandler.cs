using testi.Core.Contracts.Carts.Commands;
using testi.Core.RequestResponse.Carts.Commands.Delete;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Core.RequestResponse.Common;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Carts.Commands.Delete;

public class CartItemDeleteHandler : CommandHandler<CartItemDeleteCommand>
{
    private readonly ICartCommandRepository _commandRepository;

    public CartItemDeleteHandler(ZaminServices zaminServices, ICartCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(CartItemDeleteCommand command)
    {

        string userIdStr = _zaminServices.UserInfoService.UserId();
        int userId;
        if (!int.TryParse(userIdStr, out userId))
        {
            result.AddMessage("خطایی در حذف آیتم سبد پیش آمد");
            result.Status = ApplicationServiceStatus.InvalidDomainState;
            return result;
        }

        await _commandRepository.DeleteItemAsync(command.Id, userId);

        return Ok();
    }
}