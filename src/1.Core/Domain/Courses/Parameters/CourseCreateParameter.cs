namespace testi.Core.Domain.Courses.Parameters;

public sealed record CourseCreateParameter(string Title,
                                                 int DurationInHours,
                                                 DateTime TimeOfHolding,
                                                 DateTime RegistrationDeadline,
                                                 decimal PriceInTomans,
                                                 string Description,
                                                 string? CoverImage,
                                                 string? CoverVideo,
                                                 string Headings,
                                                 string Prerequisite,
                                                 int TecherId,
                                                 int CategoryId,
                                                 string Difficulty,
                                                 bool inActive);

