using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Articles.Events;

public sealed record ArticleDeleted(Guid BusinessId) : IDomainEvent;