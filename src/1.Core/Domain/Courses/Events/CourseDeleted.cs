using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Courses.Events;

public sealed record CourseDeleted(Guid BusinessId) : IDomainEvent;