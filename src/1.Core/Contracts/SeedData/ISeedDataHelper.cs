using Zamin.Extensions.DependencyInjection.Abstractions;

namespace testi.Core.Contracts.SeedData;

public interface ISeedDataHelper : IScopeLifetime
{
    public void SeedData();
}
