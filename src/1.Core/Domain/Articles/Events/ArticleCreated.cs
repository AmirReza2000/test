using Zamin.Core.Domain.Events;

namespace testi.Core.Domain.Articles.Events;

public sealed record ArticleCreated(Guid BusinessId) : IDomainEvent;