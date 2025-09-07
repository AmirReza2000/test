using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Teachers.Events;

public sealed record TeacherCreated(Guid BusinessId) : IDomainEvent;