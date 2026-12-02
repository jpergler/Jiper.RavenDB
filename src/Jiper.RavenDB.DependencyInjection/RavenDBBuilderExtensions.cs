using Microsoft.Extensions.DependencyInjection;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

namespace Jiper.RavenDB.DependencyInjection;

/// <summary>
/// Opt-in registrations of RavenDB document sessions. Sessions are not thread-safe,
/// so only scoped and transient lifetimes are offered. The session is disposed with its scope;
/// calling <c>SaveChanges</c> is up to the application.
/// </summary>
public static class RavenDBBuilderExtensions
{
    /// <summary>
    /// Registers <see cref="IAsyncDocumentSession"/> as scoped (one session per request / scope).
    /// </summary>
    public static IRavenDBBuilder AddScopedAsyncSession(this IRavenDBBuilder builder,
        Action<IServiceProvider, SessionOptions>? configure = null) =>
        builder.AddSession<IAsyncDocumentSession>(ServiceLifetime.Scoped,
            sp => OpenAsyncSession(sp, configure));

    /// <summary>
    /// Registers <see cref="IAsyncDocumentSession"/> as transient (new session for every injection).
    /// </summary>
    public static IRavenDBBuilder AddTransientAsyncSession(this IRavenDBBuilder builder,
        Action<IServiceProvider, SessionOptions>? configure = null) =>
        builder.AddSession<IAsyncDocumentSession>(ServiceLifetime.Transient,
            sp => OpenAsyncSession(sp, configure));

    /// <summary>
    /// Registers synchronous <see cref="IDocumentSession"/> as scoped (one session per request / scope).
    /// </summary>
    public static IRavenDBBuilder AddScopedSession(this IRavenDBBuilder builder,
        Action<IServiceProvider, SessionOptions>? configure = null) =>
        builder.AddSession<IDocumentSession>(ServiceLifetime.Scoped,
            sp => OpenSession(sp, configure));

    /// <summary>
    /// Registers synchronous <see cref="IDocumentSession"/> as transient (new session for every injection).
    /// </summary>
    public static IRavenDBBuilder AddTransientSession(this IRavenDBBuilder builder,
        Action<IServiceProvider, SessionOptions>? configure = null) =>
        builder.AddSession<IDocumentSession>(ServiceLifetime.Transient,
            sp => OpenSession(sp, configure));

    private static IRavenDBBuilder AddSession<TSession>(this IRavenDBBuilder builder, ServiceLifetime lifetime,
        Func<IServiceProvider, TSession> factory)
        where TSession : class
    {
        if (builder.Services.Any(d => d.ServiceType == typeof(TSession)))
        {
            throw new InvalidOperationException(
                $"{typeof(TSession).Name} is already registered. Register it only once, either as scoped or as transient.");
        }

        builder.Services.Add(new ServiceDescriptor(typeof(TSession), factory, lifetime));
        return builder;
    }

    private static IAsyncDocumentSession OpenAsyncSession(IServiceProvider serviceProvider,
        Action<IServiceProvider, SessionOptions>? configure)
    {
        var store = serviceProvider.GetRequiredService<IDocumentStore>();

        if (configure == null)
            return store.OpenAsyncSession();

        var options = new SessionOptions();
        configure(serviceProvider, options);
        return store.OpenAsyncSession(options);
    }

    private static IDocumentSession OpenSession(IServiceProvider serviceProvider,
        Action<IServiceProvider, SessionOptions>? configure)
    {
        var store = serviceProvider.GetRequiredService<IDocumentStore>();

        if (configure == null)
            return store.OpenSession();

        var options = new SessionOptions();
        configure(serviceProvider, options);
        return store.OpenSession(options);
    }
}
