using Agenda.Application.Common.Interfaces;
using Agenda.Application.Common.Messages; // 🎯 CORECTAT: Folosim mesajul local din Application!
using Agenda.Domain;
using MassTransit;
using MediatR;

namespace Agenda.Application.Events.Commands;

// 1. COMANDA CQRS
public record CreateEventCommand(string Title, string ImageUrl) : IRequest<Guid>;

// 2. HANDLER-UL
public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, Guid>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IAppDbContext _context;

    public CreateEventCommandHandler(IPublishEndpoint publishEndpoint, IAppDbContext context)
    {
        _publishEndpoint = publishEndpoint;
        _context = context;
    }

    // 🎯 CORECTAT: Semnătura metodei este acum curată (fără acel "Guid" duplicat)
    public async Task<Guid> Handle(CreateEventCommand request, CancellationToken cancellationToken)
    {
        // 1. Aplicăm logica de business din Domain
        var newEvent = AgendaEvent.Create(request.Title, request.ImageUrl);

        // 2. Salvarea în Postgres
        _context.Events.Add(newEvent);
        await _context.SaveChangesAsync(cancellationToken);

        // 3. Trimitem mesajul pe coada RabbitMQ prin MassTransit
        // 🎯 CORECTAT: Trimitem EventCreatedEvent-ul definit local în Application.Common.Messages
        await _publishEndpoint.Publish(new EventCreatedEvent
        {
            EventId = newEvent.Id,
            Title = newEvent.Title,
            ImageUrl = newEvent.ImageUrl
        }, cancellationToken);

        // 4. Returnăm ID-ul generat
        return newEvent.Id;
    }
}