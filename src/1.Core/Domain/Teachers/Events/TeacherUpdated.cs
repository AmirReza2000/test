using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Teachers.Events;

public sealed record TeacherUpdated(Guid BusinessId) : IDomainEvent;