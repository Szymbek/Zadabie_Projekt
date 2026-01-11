using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_helpdesk.Data;
using Projekt_helpdesk.Models;
using Projekt_helpdesk.ViewModels;


namespace Projekt_helpdesk.Controllers;

[Authorize(Roles = "Admin")]
public class AdminTicketsController : Controller
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public AdminTicketsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public async Task<IActionResult> Index()
	{
		var tickets = await _db.Tickets
			.Include(t => t.Category)
			.Include(t => t.Owner)
			.Include(t => t.AssignedAdmin)
			.OrderByDescending(t => t.CreatedAt)
			.ToListAsync();

		return View(tickets);
	}

	public async Task<IActionResult> Details(int id)
	{
		var ticket = await _db.Tickets
			.Include(t => t.Category)
			.Include(t => t.Owner)
			.Include(t => t.AssignedAdmin)
			.Include(t => t.Facility)
			.Include(t => t.Comments).ThenInclude(c => c.Author)
			.FirstOrDefaultAsync(t => t.Id == id);

		if (ticket == null) return NotFound();

		return View(new TicketDetailsVm
		{
			Ticket = ticket,
			CanEdit = false,
			IsAdmin = true
		});
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> AssignToMe(int ticketId)
	{
		var adminId = _userManager.GetUserId(User)!;

		var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
		if (ticket == null) return NotFound();

		ticket.AssignedAdminId = adminId;
		await _db.SaveChangesAsync();

		return RedirectToAction(nameof(Details), new { id = ticketId });
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> ChangeStatus(int ticketId, TicketStatus status)
	{
		var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
		if (ticket == null) return NotFound();

		ticket.Status = status;
		await _db.SaveChangesAsync();

		return RedirectToAction(nameof(Details), new { id = ticketId });
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> AddComment(int ticketId, string content)
	{
		var adminId = _userManager.GetUserId(User)!;

		if (!string.IsNullOrWhiteSpace(content))
		{
			_db.TicketComments.Add(new TicketComment
			{
				TicketId = ticketId,
				AuthorId = adminId,
				Content = content.Trim(),
				CreatedAt = DateTime.UtcNow,
				IsAdmin = true
			});
			await _db.SaveChangesAsync();
		}

		return RedirectToAction(nameof(Details), new { id = ticketId });
	}
}
