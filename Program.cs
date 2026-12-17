using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetCare.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddScoped<VetCare.Services.BookingService>();
builder.Services.AddScoped<VetCare.Services.PatientRecordsService>();
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication()
    .AddBearerToken("VetCareMcp", options =>
    {
        options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("McpMember", policy =>
    {
        policy.AddAuthenticationSchemes("VetCareMcp");
        policy.RequireAuthenticatedUser();
        policy.RequireRole("Üye");
    });
});

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<VetCare.Mcp.VetCareTools>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.InitializeAsync(
        scope.ServiceProvider);
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();

app.MapRazorPages()
    .WithStaticAssets();

app.MapMcp("/mcp").RequireAuthorization("McpMember");

app.Run();


