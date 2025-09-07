using testi.Core.Domain.Courses.Parameters;
using Zamin.Core.RequestResponse.Commands;

namespace testi.Core.RequestResponse.Courses.Commands.Update;

public sealed class CourseUpdateCommand : ICommand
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
    public int TecherId { get; set; }
    public int CategoryId { get; set; }
    public string Difficulty { get; set; }
    public bool InActive { get; set; }

    public CourseUpdateParameter ToParameter() => new(Title, DurationInHours, TimeOfHolding, RegistrationDeadline,
        PriceInTomans, Description, CoverImage, CoverVideo, Headings, Prerequisite, TecherId, CategoryId, Difficulty, InActive);

}