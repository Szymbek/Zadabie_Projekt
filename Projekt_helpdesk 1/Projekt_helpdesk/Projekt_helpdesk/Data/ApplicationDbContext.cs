using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Projekt_helpdesk.Models;

namespace Projekt_helpdesk.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base(options) { }

	public DbSet<Ticket> Tickets => Set<Ticket>();
	public DbSet<Category> Categories => Set<Category>();
	public DbSet<TicketComment> TicketComments => Set<TicketComment>();
	public DbSet<Facility> Facilities => Set<Facility>();

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		builder.Entity<Ticket>()
			.HasOne(t => t.Owner)
			.WithMany()
			.HasForeignKey(t => t.OwnerId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Entity<Ticket>()
			.HasOne(t => t.AssignedAdmin)
			.WithMany()
			.HasForeignKey(t => t.AssignedAdminId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Entity<TicketComment>()
			.HasOne(c => c.Author)
			.WithMany()
			.HasForeignKey(c => c.AuthorId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.Entity<Ticket>()
			.HasOne(t => t.Facility)
			.WithMany(f => f.Tickets)
			.HasForeignKey(t => t.FacilityId)
			.OnDelete(DeleteBehavior.Restrict);

	}
}
