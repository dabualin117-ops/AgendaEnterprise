using Agenda.Domain;
using Microsoft.EntityFrameworkCore;

namespace Agenda.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Contact> Contacts { get; }
    DbSet<AgendaEvent> Events { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}