using testi.Core.RequestResponse.Teachers.Queries.GetById;
using testi.Core.RequestResponse.Teachers.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Teachers.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Courses.Entities;

namespace testi.Infra.Data.Sql.Queries.Teachers.Entities;

public sealed class Teacher
{
    public Guid BusinessId { get; set; }
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Skill { get; set; }
    public string Descirption { get; set; }
    public string? CoverImage { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public IList<Course> Courses { get; set; }

    public static explicit operator TeacherQr(Teacher entity) => new()
    {

        Id = entity.Id,
        FullName = entity.FullName,
        Skill = entity.Skill,
        Descirption = entity.Descirption,
        CoverImage = entity.CoverImage,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
    };

    public static explicit operator TeacherSelectItemQr(Teacher entity) => new()
    {
        Id = entity.Id,
        FullName = entity.FullName,
        Skill = entity.Skill,
        Descirption = entity.Descirption,
        CoverImage = entity.CoverImage,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
    };

    public static explicit operator TeacherListItemQr(Teacher entity) => new()
    {
        Id = entity.Id,
        FullName = entity.FullName,
        Skill = entity.Skill,
        Descirption = entity.Descirption,
        CoverImage = entity.CoverImage,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
    };
}
