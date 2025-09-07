namespace testi.Core.RequestResponse.Articles.Queries.GetSelectList;

public sealed class ArticleSelectItemQr
{
    public int Id { get; set; }
    public string Author { get; set; }
    public string Name { get; set; }
    public string Body { get; set; }
    public string? Image { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime? CreatedDateTime { get; set; }
    public string? ModifiedByUserId { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
}