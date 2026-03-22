
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpContextAccessor();



/*
This registers the database connection with the app's dependency injection system. Breaking it down:

builder.Services.AddDbContext<ApplicationDbContext>(...)

Registers ApplicationDbContext as a service so it can be injected anywhere in the app (like in SocialFeedService)
EF Core will manage its lifetime automatically (created per request, disposed after)
options.UseSqlServer(...)

Tells EF Core to use SQL Server as the database engine
builder.Configuration.GetConnectionString("DefaultConnection")

Reads the connection string named "DefaultConnection" from appsettings.json, which looks like:


*/
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<SocialFeedService>();

var app = builder.Build();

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

app.MapStaticAssets();
app.MapRazorComponents<MiniSocialFeed.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
