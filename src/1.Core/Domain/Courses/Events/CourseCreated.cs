using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Courses.Events;

public sealed record CourseCreated(Guid BusinessId) : IDomainEvent;