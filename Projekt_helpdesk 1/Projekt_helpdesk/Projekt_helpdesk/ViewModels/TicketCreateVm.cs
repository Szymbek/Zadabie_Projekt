using System.ComponentModel.DataAnnotations;

namespace Projekt_helpdesk.ViewModels;

public class TicketCreateVm
{
	[Required, StringLength(120)]
	public string Title { get; set; } = string.Empty;

	[Required, StringLength(4000)]
	public string Description { get; set; } = string.Empty;

	[Required]
	public int CategoryId { get; set; }

	[Required]
	public int FacilityId { get; set; }

}
