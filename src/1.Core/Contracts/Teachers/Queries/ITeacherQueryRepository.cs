using Zamin.Core.RequestResponse.Queries;
using testi.Core.RequestResponse.Teachers.Queries.GetById;
using testi.Core.RequestResponse.Teachers.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Teachers.Queries.GetSelectList;

namespace testi.Core.Contracts.Teachers.Queries;

public interface ITeacherQueryRepository
{
    Task<TeacherQr?> ExecuteAsync(TeacherGetByIdQuery query);

    Task<List<TeacherSelectItemQr>> ExecuteAsync(TeacherGetSelectListQuery query);

    Task<PagedData<TeacherListItemQr>> ExecuteAsync(TeacherGetPagedFilterQuery query);
}