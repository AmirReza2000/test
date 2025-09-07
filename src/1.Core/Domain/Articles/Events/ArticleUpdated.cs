using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Articles.Events;

public sealed record ArticleUpdated(Guid BusinessId) : IDomainEvent;