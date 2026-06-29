using Agenda.Worker.Data;
using Agenda.Application.Common.Messages; // 🎯 Adăugat using pentru un cod mai curat
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Agenda.Application.Common.Messages
{
    public record EventCreatedEvent
    {
        public Guid EventId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string? ImageUrl { get; init; }
    }
}

namespace Agenda.Worker.Consumers
{
    public class EventCreatedConsumer : IConsumer<EventCreatedEvent>
    {
        private readonly AppDbContext _dbContext;

        public EventCreatedConsumer(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<EventCreatedEvent> context)
        {
            var message = context.Message;

            Console.WriteLine($"[WORKER] Am primit evenimentul: {message.Title} (ID: {message.EventId})");

            // 1. Căutăm entitatea salvată inițial de API în PostgreSQL
            var agendaEvent = await _dbContext.Events.FirstOrDefaultAsync(e => e.Id == message.EventId);

            if (agendaEvent == null)
            {
                Console.WriteLine($"[WORKER] [EROARE] Evenimentul cu ID-ul {message.EventId} nu a fost găsit în baza de date!");
                return;
            }

            // 🛡️ REZILIENȚĂ / IDEMPOTENȚĂ: Dacă un retry Polly ne aduce din nou aici, 
            // dar evenimentul a fost deja salvat cu succes anterior, dăm Skip.
            if (agendaEvent.Status == "Processed")
            {
                Console.WriteLine($"[WORKER] [IDEMPOTENȚĂ] Evenimentul {message.EventId} a fost deja procesat anterior. Skipping...");
                return;
            }

            Console.WriteLine($"[WORKER] Se procesează OCR pentru imaginea: {message.ImageUrl}...");
            await Task.Delay(5000); // Simulăm scanarea de 5 secunde

            // 2. Modificăm proprietățile direct (Folosind UtcNow pentru consistență globală)
            agendaEvent.OcrExtractedText = $"[OCR LIVE] Text extras automat din documentul '{message.ImageUrl}' la data de {DateTime.UtcNow:dd-MM-yyyy HH:mm} UTC. Totul a decurs perfect.";
            agendaEvent.Status = "Processed"; // Schimbăm starea în "Processed" ca să se facă VERDE în Angular

            // 3. Salvăm modificările în PostgreSQL
            // 🛡️ Datorită configurării UseMessageRetry din Program.cs, dacă linia de mai jos crapă, 
            // tot acest bloc se va executa din nou automat de 3 ori (Exponential Backoff)!
            await _dbContext.SaveChangesAsync();

            Console.WriteLine($"[WORKER] [SUCCES] Baza de date a fost actualizată pentru evenimentul: {message.Title}!");
        }
    }
}