namespace Portfolio.API.Seeds
{
    public static class DefaultUsers
    {
        public static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
        {
            ApplicationUser admin = new()
            {
                UserName = "admin@gmail.com",   // <-- MUST MATCH EMAIL
                Email = "admin@gmail.com",
                FullName = "Admin",
                EmailConfirmed = true,
                
            };


            var user = await userManager.FindByEmailAsync(admin.Email);

            if (user is null)
            {
                await userManager.CreateAsync(admin, "P@ssword123");
            }
        }
    }
}