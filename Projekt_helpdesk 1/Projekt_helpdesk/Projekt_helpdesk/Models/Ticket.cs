using System.ComponentModel.DataAnnotations;
using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.Models;

public class Ticket
{
	public int Id { get; set; }

	[Required, StringLength(120)]
	public string Title { get; set; } = string.Empty;

	[Required, StringLength(4000)]
	public string Description { get; set; } = string.Empty;

	public TicketStatus Status { get; set; } = TicketStatus.Nowe;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	
	[Display(Name = "Kategoria")]
	public int CategoryId { get; set; }
	public Category? Category { get; set; }


	[Display(Name = "Placówka")]
	public int FacilityId { get; set; }
	public Facility? Facility { get; set; }

	
	public string OwnerId { get; set; } = string.Empty;
	public ApplicationUser? Owner { get; set; }

	
	public string? AssignedAdminId { get; set; }
	public ApplicationUser? AssignedAdmin { get; set; }

	public List<TicketComment> Comments { get; set; } = new();
}
