using Microsoft.AspNetCore.Identity;

namespace SchoolManagement.Infrastructure.Identity;

public static class RoleSeeder
{
    public static async Task SeedAsync(
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        var roles = new[]
        {
            ApplicationRoles.Admin,
            ApplicationRoles.Registrar,
            ApplicationRoles.SchoolPrincipal,
            ApplicationRoles.Teacher,
            ApplicationRoles.Student,
            ApplicationRoles.Parent,
            ApplicationRoles.Accountant,
            ApplicationRoles.Librarian
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole<Guid>(role));
            }
        }
    }
}