using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_helpdesk.Data;
using Projekt_helpdesk.Models;
using Projekt_helpdesk.ViewModels;


namespace Projekt_helpdesk.Controllers;

[Authorize]
public class TicketsController : Controller
{
	private readonly ApplicationDbContext _db;
	private readonly UserManager<ApplicationUser> _userManager;

	public TicketsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
	{
		_db = db;
		_userManager = userManager;
	}

	public async Task<IActionResult> My()
	{
		var userId = _userManager.GetUserId(User)!;

		var tickets = await _db.Tickets
			.Include(t => t.Category)
			.Where(t => t.OwnerId == userId)
			.OrderByDescending(t => t.CreatedAt)
			.ToListAsync();

		return View(tickets);
	}

	public async Task<IActionResult> Create()
	{
		ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
		ViewBag.Facilities = await _db.Facilities.OrderBy(f => f.Name).ToListAsync();
		return View(new TicketCreateVm());
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(TicketCreateVm vm)
	{
		if (!ModelState.IsValid)
		{
			ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
			return View(vm);
		}

		var userId = _userManager.GetUserId(User)!;

		var ticket = new Ticket
		{
			Title = vm.Title,
			Description = vm.Description,
			CategoryId = vm.CategoryId,
			FacilityId = vm.FacilityId,
			OwnerId = userId,
			Status = TicketStatus.Nowe,
			CreatedAt = DateTime.UtcNow
		};

		_db.Tickets.Add(ticket);
		await _db.SaveChangesAsync();

		return RedirectToAction(nameof(My));
	}

	public async Task<IActionResult> Details(int id)
	{
		var userId = _userManager.GetUserId(User)!;

		var ticket = await _db.Tickets
			.Include(t => t.Category)
			.Include(t => t.Owner)
			.Include(t => t.AssignedAdmin)
			.Include(t => t.Facility)
			.Include(t => t.Comments).ThenInclude(c => c.Author)
			.FirstOrDefaultAsync(t => t.Id == id);

		if (ticket == null) return NotFound();
		if (ticket.OwnerId != userId) return Forbid();

		var canEdit = ticket.Status == TicketStatus.Nowe;

		return View(new TicketDetailsVm
		{
			Ticket = ticket,
			CanEdit = canEdit,
			IsAdmin = false
		});
	}

	public async Task<IActionResult> Edit(int id)
	{
		var userId = _userManager.GetUserId(User)!;

		var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
		if (ticket == null) return NotFound();
		if (ticket.OwnerId != userId) return Forbid();
		if (ticket.Status != TicketStatus.Nowe) return BadRequest("Możesz edytować tylko zgłoszenia ze statusem 'Nowe'.");

		ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
		ViewBag.Facilities = await _db.Facilities.OrderBy(f => f.Name).ToListAsync();

		return View(new TicketCreateVm
		{
			Title = ticket.Title,
			Description = ticket.Description,
			CategoryId = ticket.CategoryId,
			FacilityId = ticket.FacilityId

		});
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(int id, TicketCreateVm vm)
	{
		var userId = _userManager.GetUserId(User)!;

		var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
		if (ticket == null) return NotFound();
		if (ticket.OwnerId != userId) return Forbid();
		if (ticket.Status != TicketStatus.Nowe) return BadRequest();

		if (!ModelState.IsValid)
		{
			ViewBag.Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
			ViewBag.Facilities = await _db.Facilities.OrderBy(f => f.Name).ToListAsync();
			return View(vm);
		}

		ticket.Title = vm.Title;
		ticket.Description = vm.Description;
		ticket.CategoryId = vm.CategoryId;
		ticket.FacilityId = vm.FacilityId;


		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Details), new { id });
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> AddComment(int ticketId, string content)
	{
		var userId = _userManager.GetUserId(User)!;

		var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == ticketId);
		if (ticket == null) return NotFound();
		if (ticket.OwnerId != userId) return Forbid();

		if (!string.IsNullOrWhiteSpace(content))
		{
			_db.TicketComments.Add(new TicketComment
			{
				TicketId = ticketId,
				AuthorId = userId,
				Content = content.Trim(),
				CreatedAt = DateTime.UtcNow,
				IsAdmin = false
			});
			await _db.SaveChangesAsync();
		}

		return RedirectToAction(nameof(Details), new { id = ticketId });
	}
}
