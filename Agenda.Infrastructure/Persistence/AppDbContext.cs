using Agenda.Infrastructure.Persistence;
using Agenda.Application.Common.Interfaces;
using Agenda.Domain;
using Microsoft.EntityFrameworkCore;
using MassTransit; // 🎯 ADĂUGAT: Pentru a putea folosi AddTransactionalOutboxEntities

namespace Agenda.Infrastructure.Persistence; // 🎯 CORECTAT: Lăsăm doar o singură declarare de namespace

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Tabelele noastre din Postgres
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<AgendaEvent> Events { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 🎯 ADĂUGAT: Această linie generează automat cele 3 tabele necesare pentru Outbox:
        // - OutboxMessages (stochează mesajele temporar)
        // - OutboxStates (ține evidența trimiterilor)
        // - InboxStates (previne procesarea duplicat)
        modelBuilder.AddTransactionalOutboxEntities();

        // Aici Entity Framework va ști cum să mapeze proprietățile noastre încapsulate
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired();
            entity.Property(e => e.LastName).IsRequired();
        });

        modelBuilder.Entity<AgendaEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired();
        });
    }
}