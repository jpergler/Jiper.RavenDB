using System.Security.Cryptography.X509Certificates;
using Raven.Client.Documents;

namespace Jiper.RavenDB.DependencyInjection;

public class RavenDBOptions
{
    public const string SectionName = "RavenDB";

    public ICollection<string> Urls { get; set; } = [];

    public required string Database { get; set; }

    /// <summary>
    /// Client certificate as a Base64-encoded PKCS#12 (PFX) value.
    /// Typical sources: environment variable <c>RavenDB__Certificate</c>, user secrets,
    /// or an Azure App Service Key Vault reference
    /// (<c>@Microsoft.KeyVault(SecretUri=https://&lt;vault&gt;.vault.azure.net/secrets/&lt;certificate-name&gt;)</c>).
    /// Mutually exclusive with <see cref="CertificatePath"/> and <see cref="CertificateThumbprint"/>.
    /// </summary>
    public string? Certificate { get; set; }

    /// <summary>
    /// Path to a PKCS#12 (PFX/P12) client certificate file.
    /// Mutually exclusive with <see cref="Certificate"/> and <see cref="CertificateThumbprint"/>.
    /// </summary>
    public string? CertificatePath { get; set; }

    /// <summary>
    /// Thumbprint of a client certificate in the <c>My</c> certificate store
    /// (see <see cref="CertificateStoreLocation"/>). On Linux it also falls back to
    /// <c>/var/ssl/private/&lt;thumbprint&gt;.p12</c>, where Azure App Service places certificates
    /// listed in <c>WEBSITE_LOAD_CERTIFICATES</c>.
    /// Mutually exclusive with <see cref="Certificate"/> and <see cref="CertificatePath"/>.
    /// </summary>
    public string? CertificateThumbprint { get; set; }

    /// <summary>
    /// Password for <see cref="Certificate"/> or <see cref="CertificatePath"/>. Leave empty for password-less PFX.
    /// </summary>
    public string? CertificatePassword { get; set; }

    /// <summary>
    /// Store location used with <see cref="CertificateThumbprint"/>. Defaults to <see cref="StoreLocation.CurrentUser"/>.
    /// </summary>
    public StoreLocation CertificateStoreLocation { get; set; } = StoreLocation.CurrentUser;

    /// <summary>
    /// Key storage flags used when loading <see cref="Certificate"/> or <see cref="CertificatePath"/>.
    /// When not set, <see cref="X509KeyStorageFlags.DefaultKeySet"/> is used. On Windows hosts without
    /// a loaded user profile (e.g. Azure App Service on Windows) use <c>MachineKeySet</c>
    /// or set <c>WEBSITE_LOAD_USER_PROFILE=1</c>.
    /// </summary>
    public X509KeyStorageFlags? CertificateKeyStorageFlags { get; set; }

    /// <summary>
    /// Provides the client certificate from code (e.g. Azure Key Vault SDK, an already loaded certificate).
    /// When set, it takes precedence over <see cref="Certificate"/>, <see cref="CertificatePath"/>
    /// and <see cref="CertificateThumbprint"/>. Returning <c>null</c> means no client certificate.
    /// </summary>
    public Func<IServiceProvider, X509Certificate2?>? CertificateFactory { get; set; }

    public Action<IDocumentStore>? BeforeInitializeDocumentStore { get; set; }

    public Action<IDocumentStore>? AfterInitializeDocumentStore { get; set; }
}
