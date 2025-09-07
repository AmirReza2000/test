namespace testi.Core.Domain.Teachers.Parameters;

public sealed record class TeacherUpdateParameter(string FullName, string Skill, string Descirption, string? CoverImage);