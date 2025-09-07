namespace testi.Core.Domain.Articles.Parameters;

public sealed record class ArticleCreateParameter(
                                                string Author,
                                                string Name,
                                                string Body,
                                                string? Image);