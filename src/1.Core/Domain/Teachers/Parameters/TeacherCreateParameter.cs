namespace testi.Core.Domain.Teachers.Parameters;

public sealed record class TeacherCreateParameter(string FullName, string Skill, string Descirption, string? CoverImage);