using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Catalog.Application.Concerts.Commands.CreateConcert;
using TicketHub.Catalog.Application.Concerts.Queries.GetConcert;
using TicketHub.Catalog.Application.Concerts.Queries.GetConcerts;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConcertsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Concert>>> GetConcerts()
    {
        var query = new GetConcertsQuery();
        var result = await mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Concert>> GetConcert(Guid id)
    {
        var query = new GetConcertQuery(id);
        var result = await mediator.Send(query);
        if (result is null)
            return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateConcert(CreateConcertCommand command)
    {
        var createdConcertId = await mediator.Send(command);
        return CreatedAtAction(nameof(GetConcert), new { id = createdConcertId }, createdConcertId);
    }
}