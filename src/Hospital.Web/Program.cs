using Hospital.Web.Components;
using Hospital.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Hospital.Application.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// TODO: Commented out due to missing ApplicationUser and HospitalDbContext classes
// builder.Services.AddIdentityCore<ApplicationUser>(options =>
//     {
//         options.Password.RequireDigit = true;
//         options.Password.RequireUppercase = false;
//         options.Password.RequireNonAlphanumeric = false;
//         options.Password.RequiredLength = 6;
//     })
//     .AddRoles<IdentityRole>()
//     .AddEntityFrameworkStores<HospitalDbContext>()
//     .AddSignInManager()
//     .AddDefaultTokenProviders();

// TODO: Commented out due to missing Identity configuration
// builder.Services.AddAuthentication();
// builder.Services.AddAuthorization();
// builder.Services.AddCascadingAuthenticationState();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    await IdentitySeeder.SeedAsync(services);
//}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

// TODO: Commented out due to missing Identity configuration
// app.UseAuthentication();
// app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
