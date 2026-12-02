# Jiper.RavenDB.DependencyInjection

Registers a RavenDB `IDocumentStore` singleton from the `RavenDB` configuration section.

```csharp
builder.Services.AddRavenDB(options =>
{
    options.BeforeInitializeDocumentStore = store =>
    {
        store.Conventions.FindCollectionName = CollectionNameStrategy.PluralizeFromType;
    };
});
```

```json
"RavenDB": {
  "Urls": [ "https://a.xxx.ravendb.cloud" ],
  "Database": "MyDatabase"
}
```

## Document sessions

`AddRavenDB()` registers only the `IDocumentStore` singleton. Sessions are opt-in, with the lifetime in the method name:

```csharp
builder.Services.AddRavenDB()
    .AddScopedAsyncSession();      // IAsyncDocumentSession, one per request / scope
```

| Method | Service | Lifetime |
| --- | --- | --- |
| `AddScopedAsyncSession` | `IAsyncDocumentSession` | Scoped |
| `AddTransientAsyncSession` | `IAsyncDocumentSession` | Transient |
| `AddScopedSession` | `IDocumentSession` | Scoped |
| `AddTransientSession` | `IDocumentSession` | Transient |

- There is no singleton variant, sessions are not thread-safe.
- Each session type can be registered only once (scoped or transient).
- The session is disposed with its scope. `SaveChanges` / `SaveChangesAsync` is up to the application.
- In Blazor Server a scope lives as long as the circuit, so prefer opening short-lived sessions from `IDocumentStore` in interactive components.

Each method accepts an optional callback to customize RavenDB `SessionOptions`; it receives the scoped `IServiceProvider`:

```csharp
builder.Services.AddRavenDB()
    .AddScopedAsyncSession((serviceProvider, sessionOptions) =>
    {
        sessionOptions.Database = serviceProvider.GetRequiredService<ITenant>().Database;
        sessionOptions.NoTracking = true;
    });
```

Store-wide defaults (e.g. `MaxNumberOfRequestsPerSession`, `UseOptimisticConcurrency`) belong to `store.Conventions` in `BeforeInitializeDocumentStore`.

## Client certificate

Configure at most one of these keys:

| Key | Value | Typical source |
| --- | --- | --- |
| `Certificate` | Base64-encoded PKCS#12 (PFX) | Environment variable, user secrets, Azure Key Vault reference |
| `CertificatePath` | Path to a PFX/P12 file | Local development, mounted secret file |
| `CertificateThumbprint` | Thumbprint of a certificate in the `My` store | Windows / IIS, Azure App Service with `WEBSITE_LOAD_CERTIFICATES` |

Optional keys:

- `CertificatePassword` – password for `Certificate` or `CertificatePath`.
- `CertificateStoreLocation` – `CurrentUser` (default) or `LocalMachine`, used with `CertificateThumbprint`.
- `CertificateKeyStorageFlags` – e.g. `MachineKeySet, Exportable`; useful on Windows hosts without a loaded user profile.

For anything else, provide the certificate from code. The factory takes precedence over configuration:

```csharp
builder.Services.AddRavenDB(options =>
{
    options.CertificateFactory = serviceProvider => LoadMyCertificate();
});
```

### Azure App Service (recommended)

1. Import the RavenDB client `.pfx` into Azure Key Vault as a **certificate**. Key Vault exposes it as a secret
   with the same name containing the password-less PFX in Base64.
2. Enable a managed identity for the App Service and grant it the *Key Vault Secrets User* role on the vault.
3. Add an app setting:

```
RavenDB__Certificate = @Microsoft.KeyVault(SecretUri=https://<vault>.vault.azure.net/secrets/<certificate-name>)
```

On Azure App Service for Windows also set `RavenDB__CertificateKeyStorageFlags = MachineKeySet` or
`WEBSITE_LOAD_USER_PROFILE = 1`, otherwise loading the private key may fail.

Alternatively upload the certificate to the App Service, list its thumbprint in `WEBSITE_LOAD_CERTIFICATES` and set
`RavenDB__CertificateThumbprint`. On Linux the certificate is read from `/var/ssl/private/<thumbprint>.p12`.

### Migration from earlier versions

`Certificate` used to accept either a Base64 value or a file path. It now accepts only Base64; move file paths to
`CertificatePath`. A non-Base64 value fails at startup with an error pointing to `CertificatePath`.
