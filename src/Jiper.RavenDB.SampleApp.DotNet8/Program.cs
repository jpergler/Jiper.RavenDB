using Jiper.RavenDB.DependencyInjection;
using Jiper.RavenDB.SampleApp.DotNet8.Components;
using Jiper.RavenDB.SampleApp.DotNet8.Model;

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
});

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

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();