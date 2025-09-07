namespace testi.Core.RequestResponse.Articles.Queries.GetById;

public sealed class ArticleQr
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
