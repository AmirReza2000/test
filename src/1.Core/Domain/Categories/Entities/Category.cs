using testi.Core.Domain.Categories.Events;
using testi.Core.Domain.Categories.Parameters;
using testi.Core.Domain.Courses.Entities;
using testi.Core.Resources.Utility;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Categories.Entities;

public sealed class Category : AggregateRoot<int>
{
    #region Properties
    public string Name { get; set; }
    public bool InActive { get; set; }
    public string CoverImage { get; set; }

    public IReadOnlyList<Course> Courses => _course.ToList();
    private List<Course> _course = new();

    #endregion 

    #region Constructors
    private Category()
    {

    }
    public Category(CategoryCreateParameter parameter)
    {
        Name = parameter.Name;
        InActive = parameter.inActive;
        CoverImage = parameter.CoverImage;
        AddEvent(new CategoryCreated(BusinessId.Value));
    }
    #endregion

    #region Commands
    public void Update(CategoryUpdateParameter parameter)
    {
        Name = parameter.Name.Fix();
        InActive = parameter.inActive;
        CoverImage = parameter.CoverImage;

        AddEvent(new CategoryUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new CategoryDeleted(BusinessId.Value));
    }
    #endregion
}