using testi.Core.RequestResponse.Categories.Queries.GetById;
using testi.Core.RequestResponse.Teachers.Queries.GetById;

namespace testi.Core.RequestResponse.Courses.Queries.GetById;

public sealed class CourseQr
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int DurationInHours { get; set; }
    public DateTime TimeOfHolding { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public decimal PriceInTomans { get; set; }
    public string Description { get; set; }
    public string? CoverImage { get; set; }
    public string? CoverVideo { get; set; }
    public string Headings { get; set; }
    public string Prerequisite { get; set; }
    public bool InActive { get; set; }
    public string Difficulty { get; set; }
    public int TeacherId { get; set; }
    public int CategoryId { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public TeacherQr Teacher { get; set; } = null;
    public CategoryQr Category { get; set; } = null;
}
