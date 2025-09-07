using testi.Core.RequestResponse.Courses.FluentValidation;
using testi.Core.Resources;
using FluentValidation;
using Zamin.Extensions.Translations.Abstractions;

namespace testi.Core.RequestResponse.Courses.Commands.Update;

public sealed class CourseUpdateValidator : AbstractValidator<CourseUpdateCommand>
{
    public CourseUpdateValidator(ITranslator translator)
    {
        RuleFor(c => c.Id).GreaterThan(0).WithMessage(translator[ProjectValidationError.VALIDATION_ERROR_NUMBER_GRATER_THAN, "Id", "0"]);
        RuleFor(c => c.Title).ValidateTitle(translator);
        RuleFor(c => c.Description).ValidateDescription(translator);
        RuleFor(c => c.PriceInTomans).ValidatePriceInTomans(translator);
        RuleFor(c => c.RegistrationDeadline).ValidateRegistrationDeadline(translator);
        RuleFor(c => c.CoverImage).ValidateCoverImage(translator);
        RuleFor(c => c.CoverVideo).ValidateCoverVideo(translator);
        RuleFor(c => c.Headings).ValidateHeadings(translator);
        RuleFor(c => c.TecherId).ValidateTeacherId(translator);
        RuleFor(c => c.CategoryId).ValidateTeacherId(translator);
        RuleFor(c => c.DurationInHours).ValidateDurationInHours(translator);
        RuleFor(c => c.TimeOfHolding).ValidateTimeOfHolding(translator);
        RuleFor(c => c.Prerequisite).NotEmpty();
    }
}