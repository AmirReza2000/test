using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Teachers.Events;

public sealed record TeacherDeleted(Guid BusinessId) : IDomainEvent;