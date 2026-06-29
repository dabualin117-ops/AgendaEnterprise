using MediatR;
using Microsoft.EntityFrameworkCore;
using Agenda.Infrastructure.Persistence; // <-- Dacă dă eroare aici, șterge linia sau pune namespace-ul corect unde se află AppDbContext

namespace Agenda.Application.Events.Queries;

// 1. Cererea (Trebuie să fie PUBLICĂ)
public record GetAllEventsQuery : IRequest<List<EventDto>>;

// 2. DTO-ul (Trebuie să fie PUBLIC)
public class EventDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "PendingOCR";
    public string? ExtractedText { get; set; }
}

// 3. Handler-ul (Trebuie să fie PUBLIC și să aibă exact aceleași tipuri în IRequestHandler)
public class GetAllEventsQueryHandler : IRequestHandler<GetAllEventsQuery, List<EventDto>>
{
    private readonly AppDbContext _context; // Schimbă cu numele exact al clasei tale de DbContext dacă diferă

    public GetAllEventsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EventDto>> Handle(GetAllEventsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Events
            .Select(e => new EventDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                ImageUrl = e.ImageUrl,
                Status = e.Status,
                // Mapăm din proprietatea ta reală "OcrExtractedText" în DTO-ul "ExtractedText"
                ExtractedText = e.OcrExtractedText
            })
            .ToListAsync(cancellationToken);
    }
}