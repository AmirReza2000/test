using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Carts.Commands;
using testi.Core.Domain.Carts.Entities;
using testi.Core.RequestResponse.Carts.Commands.Update;

namespace testi.Core.ApplicationService.Carts.Commands.Update;

public class CartUpdateHandler : CommandHandler<CartUpdateCommand>
{
    private readonly ICartCommandRepository _commandRepository;

    public CartUpdateHandler(ZaminServices zaminServices, ICartCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(CartUpdateCommand command)
    {
        Cart entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Update(command.ToParameter());

        await _commandRepository.CommitAsync();

        return Ok();
    }
}