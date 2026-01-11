using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projekt_helpdesk.Data;
using Projekt_helpdesk.Models;


namespace Projekt_helpdesk.Controllers;

[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
	private readonly ApplicationDbContext _db;
	public CategoriesController(ApplicationDbContext db) => _db = db;

	public async Task<IActionResult> Index()
		=> View(await _db.Categories.OrderBy(c => c.Name).ToListAsync());

	public IActionResult Create() => View(new Category());

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Create(Category model)
	{
		if (!ModelState.IsValid) return View(model);
		_db.Categories.Add(model);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}

	public async Task<IActionResult> Edit(int id)
	{
		var cat = await _db.Categories.FindAsync(id);
		return cat == null ? NotFound() : View(cat);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Edit(Category model)
	{
		if (!ModelState.IsValid) return View(model);
		_db.Categories.Update(model);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}

	public async Task<IActionResult> Delete(int id)
	{
		var cat = await _db.Categories.FindAsync(id);
		return cat == null ? NotFound() : View(cat);
	}

	[HttpPost, ActionName("Delete")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> DeleteConfirmed(int id)
	{
		var cat = await _db.Categories.FindAsync(id);
		if (cat == null) return NotFound();

		_db.Categories.Remove(cat);
		await _db.SaveChangesAsync();
		return RedirectToAction(nameof(Index));
	}
}
