using Microsoft.Extensions.DependencyInjection;

namespace Jiper.RavenDB.DependencyInjection;

/// <summary>
/// Returned by <see cref="RavenDBSetup.AddRavenDB(IServiceCollection)"/> to chain optional registrations
/// such as document sessions.
/// </summary>
public interface IRavenDBBuilder
{
    IServiceCollection Services { get; }
}

internal sealed class RavenDBBuilder(IServiceCollection services) : IRavenDBBuilder
{
    public IServiceCollection Services { get; } = services;
}
