using Agenda.Application.Events.Commands;
using Agenda.Application.Events.Queries;
using Agenda.Infrastructure;
using Agenda.Infrastructure.Persistence;
using MassTransit;
using Prometheus;
using Scalar.AspNetCore;
// 🎯 ADĂUGAT: Folosirea pachetelor de securitate pentru JWT
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. CONFIGURARE SERVICII ȘI CORS
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddInfrastructureServices(builder.Configuration);

// 🎯 ADĂUGAT: Configurare Autentificare și Autorizare JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey)
    };
});

builder.Services.AddAuthorization();

// ==========================================
// 2. CONFIGURARE MASSTRANSIT (RABBITMQ + OUTBOX)
// ==========================================
builder.Services.AddMassTransit(x =>
{
    x.AddEntityFrameworkOutbox<AppDbContext>(o =>
    {
        o.UsePostgres();
        o.UseBusOutbox();
    });

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddControllers();

// ==========================================
// 3. CONFIGURARE MEDIATR & OPENAPI
// ==========================================
builder.Services.AddOpenApi();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(GetAllEventsQuery).Assembly,
    typeof(CreateEventCommand).Assembly
));

var app = builder.Build();

// ==========================================
// 4. PIPELINE-UL DE EXECUȚIE (MIDDLEWARE)
// ==========================================
app.MapOpenApi();
app.MapScalarApiReference();

app.UseHttpsRedirection();
app.UseCors("AllowAngular");

app.UseHttpMetrics();
app.MapMetrics();

// 🎯 CORECTAT (ORDINE CRUCIALĂ PENTRU SECURITATE):
// Întâi verificăm cine este utilizatorul, apoi ce are voie să facă, și abia la final rutăm request-ul.
app.UseAuthentication(); // 🔒 1. Adăugat aici!
app.UseAuthorization();  // 🔒 2. Există deja, dar ordinea contează!

app.MapControllers();
app.Run();