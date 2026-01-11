using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_helpdesk.Data;
using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.Controllers;

[Authorize(Roles = "Admin")]
public class FacilitiesController : Controller
{
	private readonly ApplicationDbContext _db;
	public FacilitiesController(ApplicationDbContext db) => _db = db;

	public async Task<IActionResult> Index()
		=> View(await _db.Facilities.OrderBy(f => f.Name).ToListAsync());

	public async Task<IActionResult> Details(int id)
	{
		var facility = await _db.Facilities.FirstOrDefaultAsync(f => f.Id == id);
		if (facility == null) return NotFound();

		
		var tickets = await _db.Tickets
			.Where(t => t.FacilityId == id)
			.Include(t => t.Category)
			.Include(t => t.Owner)
			.Include(t => t.AssignedAdmin)
			.OrderByDescending(t => t.CreatedAt)
			.ToListAsync();

		ViewBag.TicketsCount = tickets.Count;
		ViewBag.Tickets = tickets;

		return View(facility);
	}


	public IActionResult Create() => View(new Facility());

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(Facility model)
	{
		if (!ModelState.IsValid) return View(model);
		_db.Facilities.Add(model);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}

	public async Task<IActionResult> Edit(int id)
	{
		var facility = await _db.Facilities.FindAsync(id);
		return facility == null ? NotFound() : View(facility);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(Facility model)
	{
		if (!ModelState.IsValid) return View(model);
		_db.Facilities.Update(model);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}

	public async Task<IActionResult> Delete(int id)
	{
		var facility = await _db.Facilities.FindAsync(id);
		return facility == null ? NotFound() : View(facility);
	}

	[HttpPost, ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		var facility = await _db.Facilities.FindAsync(id);
		if (facility == null) return NotFound();

		
		var hasTickets = await _db.Tickets.AnyAsync(t => t.FacilityId == id);
		if (hasTickets)
		{
			ModelState.AddModelError("", "Nie można usunąć placówki, ponieważ istnieją powiązane zgłoszenia.");
			return View("Delete", facility);
		}

		_db.Facilities.Remove(facility);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}
}
