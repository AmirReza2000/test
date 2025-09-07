namespace testi.Core.Resources.Entity;

public sealed class CourseConsts
{
    public const byte TitleMinLength = 2;
    public const byte TitleMaxLength = 200;

    public const byte DescriptionMinLength = 10;
    public const short DescriptionMaxLength = 1000;

    public const byte PriceInTomansMinLength = 1;
    public const byte PriceInTomansMaxLength = 20;

    public const byte RegistrationDeadlineMinLength = 5;
    public const byte RegistrationDeadlineMaxLength = 50;

    public const short CoverImageMaxLength = 500;
    public const short CoverVideoMaxLength = 500;

    public const byte HeadingsMinCount = 1;
    public const byte HeadingsMaxCount = 20;
    public const byte HeadingMinLength = 2;
    public const short HeadingMaxLength = 1000;

    public const short DurationInHoursMaxLength = 10000;
}