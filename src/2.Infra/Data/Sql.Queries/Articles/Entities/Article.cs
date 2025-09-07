using testi.Core.RequestResponse.Articles.Queries.GetById;
using testi.Core.RequestResponse.Articles.Queries.GetPagedFilter;
using testi.Core.RequestResponse.Articles.Queries.GetSelectList;

namespace testi.Infra.Data.Sql.Queries.Articles.Entities;

public sealed class Article
{
    #region Properties
    public int Id { get; set; }
    public Guid BusinessId { get; set; }
    public string Author { get; set; }
    public string Name { get; set; }
    public string Body { get; set; }
    public string? Image { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    #endregion

    public static explicit operator ArticleQr(Article entity) => new()
    {
        Id = entity.Id,
        Author = entity.Author,
        Name = entity.Name,
        Body = entity.Body,
        Image = entity.Image,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime
    };

    public static explicit operator ArticleSelectItemQr(Article entity) => new()
    {
        Id = entity.Id,
        Author = entity.Author,
        Name = entity.Name,
        Body = entity.Body,
        Image = entity.Image,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime
    };

    public static explicit operator ArticleListItemQr(Article entity) => new()
    {
        Id = entity.Id,
        Author = entity.Author,
        Name = entity.Name,
        Body = entity.Body,
        Image = entity.Image,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedDateTime = entity.CreatedDateTime,
        ModifiedByUserId = entity.ModifiedByUserId,
        ModifiedDateTime = entity.ModifiedDateTime
    };
}
