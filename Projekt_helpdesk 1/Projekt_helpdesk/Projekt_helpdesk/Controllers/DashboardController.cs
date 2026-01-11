using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_helpdesk.Data;
using Projekt_helpdesk.Models;
using Projekt_helpdesk.ViewModels;


namespace Projekt_helpdesk.Controllers;

[Authorize]
public class DashboardController : Controller
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public async Task<IActionResult> Index()
	{
		var user = await _userManager.GetUserAsync(User);
		var isAdmin = user != null && await _userManager.IsInRoleAsync(user, "Admin");
		var userId = _userManager.GetUserId(User)!;

		IQueryable<Ticket> q = _db.Tickets;

		// Admin widzi wszystkie zgłoszenia, User tylko swoje
		if (!isAdmin)
			q = q.Where(t => t.OwnerId == userId);

		var lastTicketId = await q
			.OrderByDescending(t => t.CreatedAt)
			.Select(t => (int?)t.Id)
			.FirstOrDefaultAsync();

		var ticketsCount = await q.CountAsync();

		var openTicketsCount = await q.CountAsync(t =>
			t.Status == TicketStatus.Nowe || t.Status == TicketStatus.WTrakcie);

		var vm = new DashboardVm
		{
			IsAdmin = isAdmin,
			LastTicketId = lastTicketId,
			TicketsCount = ticketsCount,
			OpenTicketsCount = openTicketsCount
		};

		return View(vm);
	}
}
