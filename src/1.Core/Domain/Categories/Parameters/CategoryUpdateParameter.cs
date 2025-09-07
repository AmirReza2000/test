namespace testi.Core.Domain.Categories.Parameters;

public sealed record class CategoryUpdateParameter(string Name, bool inActive, string CoverImage);