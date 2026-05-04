using Hospital.Application.Extensions;
using Hospital.Infrastructure;
using Hospital.Web.Components;
using Hospital.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

//  Register Database (DbContext inside this)
builder.Services.AddDatabase(builder.Configuration);

//  Register Application & Infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

//  Add Razor Components (Server-side Blazor)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

//  Error handling (Production)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

//  Status code handling
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

//  Middleware
app.UseHttpsRedirection();
app.UseAntiforgery();

//Static files + Razor components
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();