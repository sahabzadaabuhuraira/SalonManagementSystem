using Microsoft.AspNetCore.Identity;

namespace SalonManagementSystem.Data
{
    public static class IdentityDataSeeder
    {
        public static async Task SeedRolesAndAdminUserAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Manager", "Receptionist" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminEmail = "admin@cinderella.com";
            var defaultAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (defaultAdmin == null)
            {
                var user = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Cinderella@786");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Manager");
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(defaultAdmin, "Manager"))
                {
                    await userManager.AddToRoleAsync(defaultAdmin, "Manager");
                }
            }


            string staffEmail = "reception@cinderella.com";
            var defaultStaff = await userManager.FindByEmailAsync(staffEmail);

            if (defaultStaff == null)
            {
                var staffUser = new IdentityUser
                {
                    UserName = staffEmail,
                    Email = staffEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(staffUser, "Cinderella@786");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(staffUser, "Receptionist");
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(defaultStaff, "Receptionist"))
                {
                    await userManager.AddToRoleAsync(defaultStaff, "Receptionist");
                }
            }
        }
    }
}