using Microsoft.AspNetCore.Identity;

namespace SchoolManagement.Infrastructure.Identity;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        const string adminEmail = "admin@schoolmanagement.com";
        const string adminPassword = "Admin@123";

        // Make sure Admin role exists
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(
                new IdentityRole<Guid>("Admin"));
        }

        // Check whether admin already exists
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin != null)
            return;

        // Create admin user
        admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "System",
            LastName = "Administrator",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(
            admin,
            adminPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                ", ",
                result.Errors.Select(e => e.Description));

            throw new Exception(
                $"Failed to create admin user: {errors}");
        }

        // Assign Admin role
        await userManager.AddToRoleAsync(
            admin,
            "Admin");
    }
}