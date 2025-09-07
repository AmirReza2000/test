using testi.Core.RequestResponse.Categories.Queries.GetById;
using testi.Core.RequestResponse.Categories.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Categories.Queries.GetSelectList;
using testi.Infra.Data.Sql.Queries.Courses.Entities;

namespace testi.Infra.Data.Sql.Queries.Categories.Entities;

public sealed class Category
{
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public string Name { get; set; }
    public bool InActive { get; set; }
    public string CoverImage { get; set; }

    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public ICollection<Course> Courses { get; set; }

    public static explicit operator CategoryQr(Category entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        InActive = entity.InActive,
        CoverImage = entity.CoverImage,
    };

    public static explicit operator CategorySelectItemQr(Category entity) => new()
    {
        Id = entity.Id,
        InActive = entity.InActive,
        Name = entity.Name,
        CoverImage = entity.CoverImage,
    };

    public static explicit operator CategoryListItemQr(Category entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        InActive = entity.InActive,
        CoverImage = entity.CoverImage,
    };
}
