using System.Security.Cryptography.X509Certificates;

namespace Jiper.RavenDB.DependencyInjection;

public static class CertificateLoader
{
    /// <summary>
    /// Directory where Azure App Service on Linux places private certificates listed in <c>WEBSITE_LOAD_CERTIFICATES</c>.
    /// </summary>
    public const string AppServiceLinuxPrivateCertificatesDirectory = "/var/ssl/private";

    /// <summary>
    /// Resolves the client certificate for the given options.
    /// Order: <see cref="RavenDBOptions.CertificateFactory"/>, <see cref="RavenDBOptions.Certificate"/> (Base64),
    /// <see cref="RavenDBOptions.CertificatePath"/>, <see cref="RavenDBOptions.CertificateThumbprint"/>.
    /// Returns <c>null</c> when no certificate is configured.
    /// </summary>
    public static X509Certificate2? Load(RavenDBOptions options, IServiceProvider serviceProvider)
    {
        if (options.CertificateFactory != null)
            return options.CertificateFactory(serviceProvider);

        var flags = options.CertificateKeyStorageFlags ?? X509KeyStorageFlags.DefaultKeySet;

        if (!string.IsNullOrWhiteSpace(options.Certificate))
            return LoadFromBase64(options.Certificate, options.CertificatePassword, flags);

        if (!string.IsNullOrWhiteSpace(options.CertificatePath))
            return LoadFromFile(options.CertificatePath, options.CertificatePassword, flags);

        if (!string.IsNullOrWhiteSpace(options.CertificateThumbprint))
            return LoadFromStore(options.CertificateThumbprint, options.CertificateStoreLocation);

        return null;
    }

    /// <summary>
    /// Loads a certificate from a Base64-encoded PKCS#12 (PFX) value.
    /// </summary>
    public static X509Certificate2 LoadFromBase64(string base64, string? password,
        X509KeyStorageFlags flags = X509KeyStorageFlags.DefaultKeySet)
    {
        var value = base64.Trim();
        var buffer = new byte[value.Length];

        if (!Convert.TryFromBase64String(value, buffer, out var length))
        {
            throw new InvalidOperationException(
                $"RavenDB:{nameof(RavenDBOptions.Certificate)} must be a Base64-encoded PKCS#12 (PFX) value. " +
                $"To load a certificate from a file use RavenDB:{nameof(RavenDBOptions.CertificatePath)}, " +
                $"to load it from a certificate store use RavenDB:{nameof(RavenDBOptions.CertificateThumbprint)}.");
        }

        return new X509Certificate2(buffer.AsSpan(0, length).ToArray(), password, flags);
    }

    /// <summary>
    /// Loads a certificate from a PKCS#12 (PFX/P12) file.
    /// </summary>
    public static X509Certificate2 LoadFromFile(string path, string? password,
        X509KeyStorageFlags flags = X509KeyStorageFlags.DefaultKeySet)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"RavenDB client certificate file '{path}' (RavenDB:{nameof(RavenDBOptions.CertificatePath)}) was not found.",
                path);
        }

        return new X509Certificate2(File.ReadAllBytes(path), password, flags);
    }

    /// <summary>
    /// Loads a certificate with a private key from the <c>My</c> store by thumbprint.
    /// On Linux falls back to <c>/var/ssl/private/&lt;thumbprint&gt;.p12</c> (Azure App Service).
    /// </summary>
    public static X509Certificate2 LoadFromStore(string thumbprint, StoreLocation location = StoreLocation.CurrentUser)
    {
        var normalized = NormalizeThumbprint(thumbprint);

        using (var store = new X509Store(StoreName.My, location))
        {
            store.Open(OpenFlags.ReadOnly);
            var found = store.Certificates.Find(X509FindType.FindByThumbprint, normalized, validOnly: false);

            var certificate = found.FirstOrDefault(c => c.HasPrivateKey);
            if (certificate != null)
                return certificate;
        }

        if (OperatingSystem.IsLinux())
        {
            var appServicePath = Path.Combine(AppServiceLinuxPrivateCertificatesDirectory, normalized + ".p12");
            if (File.Exists(appServicePath))
                return new X509Certificate2(File.ReadAllBytes(appServicePath), (string?)null);
        }

        throw new InvalidOperationException(
            $"RavenDB client certificate with thumbprint '{normalized}' and a private key was not found " +
            $"in the {location}\\My certificate store.");
    }

    private static string NormalizeThumbprint(string thumbprint) =>
        new string(thumbprint.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
}
