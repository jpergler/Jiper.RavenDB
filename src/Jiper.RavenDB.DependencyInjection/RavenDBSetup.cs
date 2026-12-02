using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Raven.Client.Documents;

namespace Jiper.RavenDB.DependencyInjection;

public static class RavenDBSetup
{
    public static IRavenDBBuilder AddRavenDB(this IServiceCollection services)
    {
        return services.AddRavenDB(options => { });
    }

    public static IRavenDBBuilder AddRavenDB(this IServiceCollection services, Action<RavenDBOptions> configureRavenOptions)
    {
        services.AddOptions();
        services.Configure(configureRavenOptions);
        services.ConfigureOptions<ConfigureRavenDBOptions>();

        services.AddRavenStore();

        return new RavenDBBuilder(services);
    }

    private static void AddRavenStore(this IServiceCollection services)
    {
        services.AddSingleton<IDocumentStore, DocumentStore>(x =>
        {
            var options = x.GetRequiredService<IOptions<RavenDBOptions>>().Value;

            var certificate = CertificateLoader.Load(options, x);

            var store = new DocumentStore
            {
                Urls = options.Urls.ToArray(),
                Database = options.Database,
                Certificate = certificate
            };

            if (options.BeforeInitializeDocumentStore != null)
            {
                options.BeforeInitializeDocumentStore(store);
            }

            store.Initialize();

            if (options.AfterInitializeDocumentStore != null)
            {
                options.AfterInitializeDocumentStore(store);
            }

            return store;
        });
    }
}