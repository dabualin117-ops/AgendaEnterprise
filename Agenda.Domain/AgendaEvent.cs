namespace Agenda.Domain;

public class AgendaEvent
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; } // Adăugat: util pentru evenimente
    public string ImageUrl { get; private set; } = string.Empty;
    public string? OcrExtractedText { get; private set; } // Adăugat: unde va scrie Worker-ul textul
    public string Status { get; set; } = "PendingOCR";
    public DateTime CreatedAt { get; private set; }

    // Constructor privat cerut de Entity Framework pentru materializare
    private AgendaEvent() { }

    // Constructor intern complet, folosit de Factory pentru a respecta "private set"
    private AgendaEvent(Guid id, string title, string? description, string imageUrl, string status, DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        ImageUrl = imageUrl;
        Status = status;
        CreatedAt = createdAt;
    }

    // Fabrica (Factory) oficială care controlează cum se naște un eveniment valid
    public static AgendaEvent Create(string title, string imageUrl, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Titlul nu poate fi gol!", nameof(title));

        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Calea imaginii este obligatorie!", nameof(imageUrl));

        return new AgendaEvent(
            Guid.NewGuid(),
            title,
            description,
            imageUrl,
            "PendingOCR",
            DateTime.UtcNow
        );
    }

    // Metodă dedicată pe care o va apela Worker-ul tău după ce termină OCR-ul
    public void UpdateOcrResult(string extractedText, string status)
    {
        OcrExtractedText = extractedText;
        Status = status;
    }
}