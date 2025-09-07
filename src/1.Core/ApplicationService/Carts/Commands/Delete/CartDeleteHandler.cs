using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Carts.Commands;
using testi.Core.Domain.Carts.Entities;
using testi.Core.RequestResponse.Carts.Commands.Delete;

namespace testi.Core.ApplicationService.Carts.Commands.Delete;

public class CartDeleteHandler : CommandHandler<CartDeleteCommand>
{
    private readonly ICartCommandRepository _commandRepository;

    public CartDeleteHandler(ZaminServices zaminServices, ICartCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(CartDeleteCommand command)
    {
        Cart entity = await _commandRepository.GetAsync(command.Id);

        if (entity is null)
        {
            throw new InvalidEntityStateException("VALIDATION_ERROR_NOT_EXIST", nameof(entity));
        }

        entity.Delete();

        _commandRepository.Delete(entity);

        await _commandRepository.CommitAsync();

        return Ok();
    }
}