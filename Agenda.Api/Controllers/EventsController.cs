using Agenda.Application.Events.Commands;
using Agenda.Application.Events.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    // Observă diferența: Am eliminat complet AppDbContext și IPublishEndpoint din API!
    public EventsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventCommand command)
    {
        // Pasăm obiectul (comanda) primit din Scalar direct către MediatR
        Guid eventId = await _mediator.Send(command);

        // Returnăm ID-ul evenimentului creat
        return Ok(new { id = eventId, message = "Evenimentul a fost trimis spre procesare!" });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllEvents()
    {
        // 1. Trimitem cererea (Query-ul) către MediatR
        var result = await _mediator.Send(new GetAllEventsQuery());

        // 2. Returnăm lista reală primită din baza de date
        return Ok(result);
    }
}