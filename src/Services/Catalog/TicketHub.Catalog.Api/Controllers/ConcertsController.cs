using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Catalog.Application.Concerts.Queries.GetConcerts;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConcertsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<Concert>> GetConcerts()
    {
        var query = new GetConcertsQuery();
        var result = await mediator.Send(query);
        return result;
    }
}