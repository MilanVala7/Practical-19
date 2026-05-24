namespace Practical19.Data
{
    public class SeedingData
    {
        public async Task SeedRolesAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<User> userManager)
        {
            string[] roleNames = { "Admin", "User", "Manager" };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            // Seed Admin user
            var adminEmail = "admin123@gmail.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var newAdmin = new User
                {
                    UserName = adminEmail,
                    Email    = adminEmail,
                    FullName = "Admin User"
                };
                var result = await userManager.CreateAsync(newAdmin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
            }

            // Seed Manager user
            var managerEmail = "manager123@gmail.com";
            if (await userManager.FindByEmailAsync(managerEmail) == null)
            {
                var newManager = new User
                {
                    UserName = managerEmail,
                    Email    = managerEmail,
                    FullName = "Manager User"
                };
                var result = await userManager.CreateAsync(newManager, "Manager@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(newManager, "Manager");
            }
        }
    }
}
