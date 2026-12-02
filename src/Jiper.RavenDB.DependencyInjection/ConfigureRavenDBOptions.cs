using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Jiper.RavenDB.DependencyInjection;

public class ConfigureRavenDBOptions(IConfiguration configuration) : IConfigureOptions<RavenDBOptions>
{
    public void Configure(RavenDBOptions options)
    {
        configuration.GetSection(RavenDBOptions.SectionName).Bind(options);

        if (!options.Urls.Any())
        {
            throw new Exception("RavenDB urls are not configured");
        }

        if (string.IsNullOrWhiteSpace(options.Database))
        {
            throw new Exception("RavenDB database is not configured");
        }

        var certificateSources = new (string Name, string? Value)[]
            {
                (nameof(RavenDBOptions.Certificate), options.Certificate),
                (nameof(RavenDBOptions.CertificatePath), options.CertificatePath),
                (nameof(RavenDBOptions.CertificateThumbprint), options.CertificateThumbprint)
            }
            .Where(x => !string.IsNullOrWhiteSpace(x.Value))
            .Select(x => $"RavenDB:{x.Name}")
            .ToList();

        if (certificateSources.Count > 1)
        {
            throw new Exception(
                $"RavenDB client certificate is configured more than once ({string.Join(", ", certificateSources)}). Use only one of them.");
        }
    }
}
