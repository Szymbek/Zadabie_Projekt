namespace Projekt_helpdesk.ViewModels;

public class DashboardVm
{
	public bool IsAdmin { get; set; }

	public int? LastTicketId { get; set; }
	public int TicketsCount { get; set; }
	public int OpenTicketsCount { get; set; }
}
