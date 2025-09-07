namespace testi.Core.Domain.Articles.Parameters;

public sealed record class ArticleUpdateParameter(string Author,
                                                string Name,
                                                string Body,
                                                string? Image);