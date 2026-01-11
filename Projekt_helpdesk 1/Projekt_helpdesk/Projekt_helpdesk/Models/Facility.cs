using System.ComponentModel.DataAnnotations;
using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.Models;

public class Facility
{
	public int Id { get; set; }

	[Required, StringLength(120)]
	public string Name { get; set; } = string.Empty;

	[StringLength(250)]
	public string? Address { get; set; }

	public List<Ticket> Tickets { get; set; } = new();
}
