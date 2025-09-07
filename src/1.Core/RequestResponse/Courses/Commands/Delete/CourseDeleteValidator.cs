using FluentValidation;

namespace testi.Core.RequestResponse.Courses.Commands.Delete;

public sealed class CourseDeleteValidator : AbstractValidator<CourseDeleteCommand>
{
    public CourseDeleteValidator()
    {
    }
}