using testi.Core.RequestResponse.Categories.Queries.GetById;
using testi.Core.RequestResponse.Courses.Queries.GetById;
using testi.Core.RequestResponse.Courses.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Courses.Queries.GetSelectList;
using testi.Core.RequestResponse.Teachers.Queries.GetById;
using testi.Infra.Data.Sql.Queries.Carts.Entities;
using testi.Infra.Data.Sql.Queries.Categories.Entities;
using testi.Infra.Data.Sql.Queries.Orders.Entities;
using testi.Infra.Data.Sql.Queries.Teachers.Entities;

namespace testi.Infra.Data.Sql.Queries.Courses.Entities;

public class Course
{

    #region Properties
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public string Title { get; set; }
    public int DurationInHours { get; set; }
    public DateTime TimeOfHolding { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public decimal PriceInTomans { get; set; }
    public string Difficulty { get; set; }
    public string Description { get; set; }
    public string? CoverImage { get; set; }
    public string? CoverVideo { get; set; }
    public string Headings { get; set; }
    public string Prerequisite { get; set; }
    public bool InActive { get; set; }
    public int TeacherId { get; set; }
    public int CategoryId { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public Category? Category { get; set; }
    public Teacher? Teacher { get; set; }
    public virtual ICollection<CartItem> CartItems { get; private set; }
    public virtual ICollection<OrderItem> OrderItems { get; private set; }
    #endregion
    public static explicit operator CourseQr(Course entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        DurationInHours = entity.DurationInHours,
        TimeOfHolding = entity.TimeOfHolding,
        RegistrationDeadline = entity.RegistrationDeadline,
        PriceInTomans = entity.PriceInTomans,
        Description = entity.Description,
        CoverImage = entity.CoverImage,
        CoverVideo = entity.CoverVideo,
        Headings = entity.Headings,
        Prerequisite = entity.Prerequisite,
        TeacherId = entity.TeacherId,
        Difficulty = entity.Difficulty,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        Teacher = (TeacherQr)entity.Teacher,
        Category = (CategoryQr)entity.Category,
        InActive = entity.InActive,
    };


    public static explicit operator CourseSelectItemQr(Course entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        DurationInHours = entity.DurationInHours,
        TimeOfHolding = entity.TimeOfHolding,
        RegistrationDeadline = entity.RegistrationDeadline,
        PriceInTomans = entity.PriceInTomans,
        Description = entity.Description,
        CoverImage = entity.CoverImage,
        CoverVideo = entity.CoverVideo,
        Headings = entity.Headings,
        Prerequisite = entity.Prerequisite,
        TeacherId = entity.TeacherId,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        InActive = entity.InActive,
        Difficulty = entity.Difficulty,
        CategoryId = entity.CategoryId,
    };

    public static explicit operator CourseListItemQr(Course entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        DurationInHours = entity.DurationInHours,
        TimeOfHolding = entity.TimeOfHolding,
        RegistrationDeadline = entity.RegistrationDeadline,
        PriceInTomans = entity.PriceInTomans,
        Description = entity.Description,
        CoverImage = entity.CoverImage,
        CoverVideo = entity.CoverVideo,
        Headings = entity.Headings,
        Prerequisite = entity.Prerequisite,
        TeacherId = entity.TeacherId,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime,
        InActive = entity.InActive,
        Difficulty = entity.Difficulty,
        CategoryId = entity.CategoryId
    };
}
