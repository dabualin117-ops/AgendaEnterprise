namespace Agenda.Worker.Models;

public class AgendaEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    //public DateTime EventDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Proprietăți pentru OCR și Notificări
    public string? ImageUrl { get; set; }       // Calea către poza urcată
    public string? OcrExtractedText { get; set; } // Aici va scrie Worker-ul textul citit din poză
    public string Status { get; set; } = "PendingOCR"; // Starea procesării: PendingOCR, Processed, Failed
}
