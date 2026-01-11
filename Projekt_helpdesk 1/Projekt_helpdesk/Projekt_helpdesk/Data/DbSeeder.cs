using Microsoft.AspNetCore.Identity;
using Projekt_helpdesk.Data;
using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.Data;

public static class DbSeeder
{
	public static async Task SeedAsync(IServiceProvider services)
	{
		using var scope = services.CreateScope();

		var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
		var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
		var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

		await db.Database.EnsureCreatedAsync();

		string[] roles = ["Admin", "User"];
		foreach (var r in roles)
			if (!await roleManager.RoleExistsAsync(r))
				await roleManager.CreateAsync(new IdentityRole(r));

		
		var adminEmail = "admin@local";
		var admin = await userManager.FindByEmailAsync(adminEmail);
		if (admin == null)
		{
			admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
			await userManager.CreateAsync(admin, "Admin123!");
			await userManager.AddToRoleAsync(admin, "Admin");
		}

		
		if (!db.Categories.Any())
		{
			db.Categories.AddRange(
				new Models.Category { Name = "IT" },
				new Models.Category { Name = "WWW" },
				new Models.Category { Name = "Inne" }
			);
			await db.SaveChangesAsync();
		}
		if (!db.Facilities.Any())
		{
			db.Facilities.AddRange(
				new Facility { Name = "Placówka A", Address = "ul. Przykładowa 1" },
				new Facility { Name = "Placówka B", Address = "ul. Testowa 20" }
			);
			await db.SaveChangesAsync();
		}

	}
}
