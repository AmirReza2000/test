using testi.Core.Contracts.Users.Queries;
using testi.Core.RequestResponse.Users.Queries.UserIsExists;
using Zamin.Core.ApplicationServices.Queries;
using Zamin.Core.RequestResponse.Queries;
using Zamin.Utilities;

namespace testi.Core.ApplicationService.Users.Queries.UserIsExists
{
    public class UserIsExistsHandler : QueryHandler<UserIsExistsQuery, bool>
    {
        private readonly IUserQueryRepository _userQueryRepository;
        public UserIsExistsHandler(ZaminServices zaminServices, IUserQueryRepository userQueryRepository) : base(zaminServices)
        {
            _userQueryRepository = userQueryRepository;
        }

        public async override Task<QueryResult<bool>> Handle(UserIsExistsQuery query)
        {
            var res = await _userQueryRepository.IsUserExistAsync(query.PhoneNumber);

            return await ResultAsync(res);
        }
    }
}
