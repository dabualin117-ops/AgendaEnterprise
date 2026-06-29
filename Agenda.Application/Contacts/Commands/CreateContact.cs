using Agenda.Domain;
using MediatR;
using Agenda.Application.Common.Interfaces; // 🎯 ADĂUGAT: Namespace-ul pentru IAppDbContext
using MassTransit; // 🎯 ADĂUGAT: Namespace-ul pentru IPublishEndpoint (MassTransit)

namespace Agenda.Application.Contacts.Commands;

// 1. COMANDA: Definește ce date primim de la Scalar/Angular
public record CreateContactCommand(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Email) : IRequest<Guid>;

// 2. HANDLER-ul: Conține logica de business conectată la Postgres + Outbox
public class CreateContactCommandHandler : IRequestHandler<CreateContactCommand, Guid>
{
    private readonly IAppDbContext _context; // 🎯 ADĂUGAT
    private readonly IPublishEndpoint _publishEndpoint; // 🎯 ADĂUGAT

    // Injectăm dependențele prin Constructor
    public CreateContactCommandHandler(IAppDbContext context, IPublishEndpoint publishEndpoint)
    {
        _context = context;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Handle(CreateContactCommand request, CancellationToken cancellationToken)
    {
        // 1. Creăm entitatea folosind logica din Domain
        var contact = Contact.Create(
            request.FirstName,
            request.LastName,
            request.PhoneNumber,
            request.Email);

        // 2. Adăugăm contactul în tracker-ul Entity Framework Core
        _context.Contacts.Add(contact);

        // 3. Trimitem un eveniment asincron în sistem (ex: pentru Worker-ul OCR sau statistici)
        // Datorită configurării noastre, MassTransit nu îl trimite direct în RabbitMQ,
        // ci îl va salva în tabelul local 'OutboxMessages' din Postgres.
        await _publishEndpoint.Publish(new ContactCreatedEvent(contact.Id, contact.Email), cancellationToken);

        // 4. Salvăm totul ATOMIC în baza de date
        // Contactul și Mesajul din Outbox sunt salvate împreună. Dacă una eșuează, se dă Rollback la ambele!
        await _context.SaveChangesAsync(cancellationToken);

        // Returnăm ID-ul noului contact creat
        return contact.Id;
    }
}

// 🎯 ADĂUGAT: Record-ul pentru evenimentul pe care îl trimiți către RabbitMQ
public record ContactCreatedEvent(Guid ContactId, string Email);