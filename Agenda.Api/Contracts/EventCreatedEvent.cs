namespace Agenda.Api.Contracts;

public record EventCreatedEvent
{
    public Guid EventId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? ImageUrl { get; init; }
}