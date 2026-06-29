using Agenda.Worker.Data;
using Agenda.Worker.Consumers;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

var builder = Host.CreateApplicationBuilder(args);

// ==========================================
// 1. ÎNREGISTRARE BAZĂ DE DATE (POSTGRES)
// ==========================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// 2. CONFIGURARE MASSTRANSIT (RABBITMQ + REZILIENȚĂ)
// ==========================================
builder.Services.AddMassTransit(x =>
{
    // Înregistrăm consumer-ul în containerul de DI
    x.AddConsumer<EventCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Creăm o coadă fixă și legăm EventCreatedConsumer de ea.
        cfg.ReceiveEndpoint("create-event-queue", e =>
        {
            // 🛡️ REZOLVARE GARANTATĂ (Fără nume de parametri):
            // Ordinea: (Număr reîncercări, Timp minim, Timp maxim, Variație Jitter)
            e.UseMessageRetry(r => r.Exponential(
                3,
                TimeSpan.FromSeconds(2),
                TimeSpan.FromSeconds(10),
                TimeSpan.FromSeconds(2)
            ));

            e.ConfigureConsumer<EventCreatedConsumer>(context);
        });
    });
});

var app = builder.Build();
app.Run();