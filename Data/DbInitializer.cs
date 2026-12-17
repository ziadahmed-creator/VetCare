using Microsoft.AspNetCore.Identity;

namespace VetCare.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<IdentityUser>>();

            var configuration =
                services.GetRequiredService<IConfiguration>();

            var environment =
                services.GetRequiredService<IWebHostEnvironment>();

            string[] roles = { "Admin", "Veteriner", "Üye" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            $"Could not create role: {role}");
                }
            }

            if (!environment.IsDevelopment())
                return;

            var email = configuration["DemoAdmin:Email"];
            var password = configuration["DemoAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                return;

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                admin.PasswordHash = userManager.PasswordHasher
                    .HashPassword(admin, password);

                var result = await userManager.CreateAsync(admin);

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        "Could not create administrator.");

                var roleResult = await userManager
                    .AddToRoleAsync(admin, "Admin");

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        "Could not assign administrator role.");
            }
            else if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                throw new InvalidOperationException(
                    "Administrator email is already in use.");
            }
        }
    }
}