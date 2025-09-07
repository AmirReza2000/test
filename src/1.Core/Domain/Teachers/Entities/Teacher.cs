using testi.Core.Domain.Courses.Entities;
using testi.Core.Domain.Teachers.Events;
using testi.Core.Domain.Teachers.Parameters;
using testi.Core.Resources.Utility;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Teachers.Entities;

public sealed class Teacher : AggregateRoot<int>
{
    #region Properties

    public string FullName { get; set; }
    public string Skill { get; set; }
    public string Descirption { get; set; }
    public string? CoverImage { get; set; }
    public IReadOnlyList<Course> Courses => _courses.ToList();
    private List<Course> _courses = new();
    #endregion

    #region Constructors
    private Teacher()
    {

    }
    public Teacher(TeacherCreateParameter parameter)
    {
        FullName = parameter.FullName.Fix();
        Skill = parameter.Skill.Fix();
        Descirption = parameter.Descirption.Fix();
        CoverImage = parameter.CoverImage.Fix();
        AddEvent(new TeacherCreated(BusinessId.Value));
    }
    #endregion

    #region Commands
    public void Update(TeacherUpdateParameter parameter)
    {
        FullName = parameter.FullName;
        Skill = parameter.Skill;
        Descirption = parameter.Descirption;
        CoverImage = parameter.CoverImage;
        AddEvent(new TeacherUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new TeacherDeleted(BusinessId.Value));
    }
    #endregion
}