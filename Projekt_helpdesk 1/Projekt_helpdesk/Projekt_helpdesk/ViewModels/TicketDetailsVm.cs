using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.ViewModels;

public class TicketDetailsVm
{
	public Ticket Ticket { get; set; } = default!;
	public bool CanEdit { get; set; }
	public bool IsAdmin { get; set; }
}
