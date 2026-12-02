using Jiper.RavenDB.DependencyInjection;
using Jiper.RavenDB.SampleApp.DotNet8.Components;
using Jiper.RavenDB.SampleApp.DotNet8.Model;
using Raven.Client.Documents;
using Raven.Client.Documents.Session;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRavenDB(options =>
{
    options.BeforeInitializeDocumentStore = store =>
    {
        store.Conventions.FindCollectionName = CollectionNameStrategy.PluralizeFromType;
    };
})
.AddScopedAsyncSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

// Scoped session injected per HTTP request
app.MapGet("/api/sample-documents", async (IAsyncDocumentSession session) =>
    await session.Query<SampleDocument>().ToListAsync());

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();