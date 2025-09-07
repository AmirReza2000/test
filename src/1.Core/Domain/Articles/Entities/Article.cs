using testi.Core.Domain.Articles.Events;
using testi.Core.Domain.Articles.Parameters;
using testi.Core.Resources.Utility;
using Zamin.Core.Domain.Entities;

namespace testi.Core.Domain.Articles.Entities;

public sealed class Article : AggregateRoot<int>
{
    #region Properties
    public string Author { get; set; }
    public string Name { get; set; }
    public string Body { get; set; }
    public string? Image { get; set; }
    #endregion

    #region Constructors
    private Article()
    {

    }
    public Article(ArticleCreateParameter parameter)
    {
        Author = parameter.Author.Fix();
        Name = parameter.Name.Fix();
        Body = parameter.Body.Fix();
        Image = parameter.Image.Fix();
        AddEvent(new ArticleCreated(BusinessId.Value));
    }
    #endregion

    #region Commands
    public void Update(ArticleUpdateParameter parameter)
    {
        Author = parameter.Author.Fix();
        Name = parameter.Name.Fix();
        Body = parameter.Body.Trim();
        Image = parameter.Image.Fix();
        AddEvent(new ArticleUpdated(BusinessId.Value));
    }

    public void Delete()
    {
        AddEvent(new ArticleDeleted(BusinessId.Value));
    }
    #endregion
}