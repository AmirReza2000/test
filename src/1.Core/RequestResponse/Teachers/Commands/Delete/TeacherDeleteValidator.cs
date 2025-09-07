using FluentValidation;

namespace testi.Core.RequestResponse.Teachers.Commands.Delete;

public sealed class TeacherDeleteValidator : AbstractValidator<TeacherDeleteCommand>
{
    public TeacherDeleteValidator()
    {
    }
}