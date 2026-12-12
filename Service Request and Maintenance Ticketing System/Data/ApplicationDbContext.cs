using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Ticket> Tickets { get; set; } = default!;
    public DbSet<TicketCategory> TicketCategory { get; set; } = default!;
    public DbSet<TicketComment> TicketComments { get; set; } = default!;
    public DbSet<TicketAttachment> TicketAttachments { get; set; } = default!;
    public DbSet<TicketStatusHistory> TicketStatusHistories { get; set; } = default!;
    public DbSet<Notification> Notifications { get; set; } = default!;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Ticket>()
            .HasOne(ticket => ticket.Category)
            .WithMany()
            .HasForeignKey(ticket => ticket.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Ticket>()
            .HasOne(ticket => ticket.Requester)
            .WithMany()
            .HasForeignKey(ticket => ticket.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Ticket>()
            .HasOne(ticket => ticket.AssignedAgent)
            .WithMany()
            .HasForeignKey(ticket => ticket.AssignedAgentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TicketComment>()
            .HasOne(comment => comment.Ticket)
            .WithMany(ticket => ticket.Comments)
            .HasForeignKey(comment => comment.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TicketComment>()
            .HasOne(comment => comment.Author)
            .WithMany()
            .HasForeignKey(comment => comment.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TicketAttachment>()
            .HasOne(attachment => attachment.Ticket)
            .WithMany(ticket => ticket.Attachments)
            .HasForeignKey(attachment => attachment.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TicketAttachment>()
            .HasOne(attachment => attachment.UploadedBy)
            .WithMany()
            .HasForeignKey(attachment => attachment.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TicketStatusHistory>()
            .HasOne(history => history.Ticket)
            .WithMany(ticket => ticket.StatusHistory)
            .HasForeignKey(history => history.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TicketStatusHistory>()
            .HasOne(history => history.ChangedBy)
            .WithMany()
            .HasForeignKey(history => history.ChangedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Notification>()
            .HasOne(notification => notification.User)
            .WithMany()
            .HasForeignKey(notification => notification.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Notification>()
            .HasOne(notification => notification.Ticket)
            .WithMany()
            .HasForeignKey(notification => notification.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Ticket>()
            .Property(ticket => ticket.TicketNumber)
            .HasMaxLength(50);

        builder.Entity<Ticket>()
            .HasIndex(ticket => ticket.TicketNumber)
            .IsUnique();

        builder.Entity<TicketCategory>()
            .HasIndex(category => category.Name)
            .IsUnique();
    }
}
