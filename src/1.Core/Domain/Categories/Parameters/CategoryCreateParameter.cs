namespace testi.Core.Domain.Categories.Parameters;

public sealed record class CategoryCreateParameter(string Name, bool inActive, string CoverImage);