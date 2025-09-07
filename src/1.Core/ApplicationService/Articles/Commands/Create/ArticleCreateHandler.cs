using Zamin.Core.ApplicationServices.Commands;
using Zamin.Core.RequestResponse.Commands;
using Zamin.Utilities;
using testi.Core.Contracts.Articles.Commands;
using testi.Core.Domain.Articles.Entities;
using testi.Core.RequestResponse.Articles.Commands.Create;

namespace testi.Core.ApplicationService.Articles.Commands.Create;

public class ArticleCreateHandler : CommandHandler<ArticleCreateCommand, int>
{
    private readonly IArticleCommandRepository _commandRepository;

    public ArticleCreateHandler(ZaminServices zaminServices, IArticleCommandRepository commandRepository)
        : base(zaminServices)
    {
        _commandRepository = commandRepository;
    }

    public override async Task<CommandResult<int>> Handle(ArticleCreateCommand command)
    {
        Article entity = new(command.ToParameter());

        await _commandRepository.InsertAsync(entity);

        await _commandRepository.CommitAsync();

        return await OkAsync(entity.Id);
    }
}