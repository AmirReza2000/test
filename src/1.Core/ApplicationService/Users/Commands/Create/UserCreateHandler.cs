//using Zamin.Core.ApplicationServices.Commands;
//using Zamin.Core.RequestResponse.Commands;
//using Zamin.Utilities;
//using testi.Core.Contracts.Users.Commands;
//using testi.Core.Domain.Users.Entities;
//using testi.Core.RequestResponse.Users.Commands.Create;

//namespace testi.Core.ApplicationService.Users.Commands.Create;

//public class UserCreateHandler : CommandHandler<UserCreateCommand, int>
//{
//    private readonly IUserCommandRepository _commandRepository;

//    public UserCreateHandler(ZaminServices zaminServices, IUserCommandRepository commandRepository)
//        : base(zaminServices)
//    {
//        _commandRepository = commandRepository;
//    }

//    public override async Task<CommandResult<int>> Handle(UserCreateCommand command)
//    {
//        //User entity = new(command.ToParameter());

//        //await _commandRepository.InsertAsync(entity);

//        //await _commandRepository.CommitAsync();

//        //return await OkAsync(entity.Id);
//    }
//}