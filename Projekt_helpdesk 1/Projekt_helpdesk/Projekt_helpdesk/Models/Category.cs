using System.ComponentModel.DataAnnotations;

namespace Projekt_helpdesk.Models;

public class Category
{
	public int Id { get; set; }

	[Required, StringLength(60)]
	public string Name { get; set; } = string.Empty;
}
