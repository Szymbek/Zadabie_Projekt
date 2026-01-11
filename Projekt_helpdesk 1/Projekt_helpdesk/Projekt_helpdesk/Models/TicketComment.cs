using System.ComponentModel.DataAnnotations;
using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.Models;

public class TicketComment
{
	public int Id { get; set; }

	[Required, StringLength(2000)]
	public string Content { get; set; } = string.Empty;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public int TicketId { get; set; }
	public Ticket? Ticket { get; set; }

	public string AuthorId { get; set; } = string.Empty;
	public ApplicationUser? Author { get; set; }

	
	public bool IsAdmin { get; set; }
}
