using Microsoft.AspNetCore.Authorization;
using Agenda.Application.Contacts.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")] // Aceasta va genera ruta automată: api/contacts
public class ContactsController : ControllerBase
{
    private readonly IMediator _mediator;

    // Injectăm dispecerul MediatR pe care l-am configurat în Program.cs
    public ContactsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContactCommand command)
    {
        // Trimitem comanda către MediatR, care o va pasa automat handler-ului din Application
        Guid contactId = await _mediator.Send(command);

        // Returnăm un status 200 OK împreună cu ID-ul contactului simulat
        return Ok(new { id = contactId });
    }
}