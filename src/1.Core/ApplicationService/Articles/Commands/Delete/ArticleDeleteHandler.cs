using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.Domain.Exceptions;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Articles.Commands;
using testi.Core.Domain.Articles.Entities;
using testi.Core.RequestResponse.Articles.Commands.Delete;

namespace testi.Core.ApplicationService.Articles.Commands.Delete;

public class ArticleDeleteHandler : CommandHandler<ArticleDeleteCommand>
{
    private readonly IArticleCommandRepository _commandRepository;

    public ArticleDeleteHandler(ZaminServices zaminServices, IArticleCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult> Handle(ArticleDeleteCommand command)
    {
        Article entity = await _commandRepository.GetAsync(command.Id);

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