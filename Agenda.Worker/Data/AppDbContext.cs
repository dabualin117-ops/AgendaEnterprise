using Agenda.Worker.Models;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Worker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AgendaEvent> Events { get; set; }
}