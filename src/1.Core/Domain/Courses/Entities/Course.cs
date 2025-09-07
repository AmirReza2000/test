using testi.Core.Domain.Carts.Entities;
using testi.Core.Domain.Categories.Entities;
using testi.Core.Domain.Courses.Events;
using testi.Core.Domain.Courses.Parameters;
using testi.Core.Domain.Orders.Entities;
using testi.Core.Domain.Teachers.Entities;
using testi.Core.Resources.Utility;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Courses.Entities;

public class Course : AggregateRoot<int>
{
    #region Properties
    public string Title { get; set; }
    public int DurationInHours { get; set; }
    public string Difficulty { get; set; }
    public DateTime TimeOfHolding { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public decimal PriceInTomans { get; set; }
    public string Description { get; set; }
    public string? CoverImage { get; set; }
    public string? CoverVideo { get; set; }
    public string Headings { get; set; }
    public string Prerequisite { get; set; }
    public bool InActive { get; set; }
    public int TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public virtual ICollection<CartItem> CartItems { get; private set; }
    public virtual ICollection<OrderItem> OrderItems { get; private set; }

    #endregion

    #region Constructors
    private Course()
    {

    }
    public Course(CourseCreateParameter parameter)
    {
        Difficulty = parameter.Difficulty.Fix();
        Title = parameter.Title.Fix();
        DurationInHours = parameter.DurationInHours;
        TimeOfHolding = parameter.TimeOfHolding;
        RegistrationDeadline = parameter.RegistrationDeadline;
        PriceInTomans = parameter.PriceInTomans;
        Description = parameter.Description;
        CoverImage = parameter.CoverImage.Fix();
        CoverVideo = parameter.CoverVideo.Fix();
        Headings = parameter.Headings.Fix();
        Prerequisite = parameter.Prerequisite.Fix();
        TeacherId = parameter.TecherId;
        CategoryId = parameter.CategoryId;
        InActive = parameter.inActive;
        AddEvent(new CourseCreated(BusinessId.Value));
    }
    #endregion

    #region Commands
    public void Update(CourseUpdateParameter parameter)
    {
        Difficulty = parameter.Difficulty;
        Title = parameter.Title.Fix();
        DurationInHours = parameter.DurationInHours;
        TimeOfHolding = parameter.TimeOfHolding;
        RegistrationDeadline = parameter.RegistrationDeadline;
        PriceInTomans = parameter.PriceInTomans;
        Description = parameter.Description;
        CoverImage = parameter.CoverImage.Fix();
        CoverVideo = parameter.CoverVideo.Fix();
        Headings = parameter.Headings;
        Prerequisite = parameter.Prerequisite;
        TeacherId = parameter.TecherId;
        CategoryId = parameter.CategoryId;
        InActive = parameter.inActive;
        AddEvent(new CourseUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new CourseDeleted(BusinessId.Value));
    }
    #endregion
}