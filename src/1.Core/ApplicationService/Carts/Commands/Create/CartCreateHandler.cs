using testi.Core.Contracts.Carts.Commands;
using testi.Core.Domain.Carts.Entities;
using testi.Core.Domain.Carts.Parameters;
using testi.Core.RequestResponse.Carts.Commands.Create;
using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Carts.Commands.Create;

public class CartCreateHandler : CommandHandler<CartCreateCommand, int>
{
    private readonly ICartCommandRepository _commandRepository;

    public CartCreateHandler(ZaminServices zaminServices, ICartCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<int>> Handle(CartCreateCommand command)
    {

        Cart entity = new(new CartCreateParameter(1));

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}