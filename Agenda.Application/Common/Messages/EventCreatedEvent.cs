namespace Agenda.Application.Common.Messages;

public record EventCreatedEvent
{
    public Guid EventId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string ImageUrl { get; init; } = string.Empty;
}