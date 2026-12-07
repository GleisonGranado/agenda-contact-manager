
using Agenda.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Infrastructure.Data;

public class AgendaDbContext(DbContextOptions<AgendaDbContext> options)
    : DbContext(options)
{
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var contact = modelBuilder.Entity<Contact>();

        contact.HasKey(c => c.Id);

        contact.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        contact.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(254);

        contact.Property(c => c.Phone)
            .IsRequired()
            .HasMaxLength(30);

        contact.HasIndex(c => c.Email)
            .IsUnique();
    }
}
