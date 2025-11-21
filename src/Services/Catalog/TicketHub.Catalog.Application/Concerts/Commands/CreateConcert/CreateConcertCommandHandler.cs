using FluentValidation;
using MediatR;
using TicketHub.Catalog.Application.Common.Interfaces;
using TicketHub.Catalog.Application.Concerts.Notifications.ConcertCreated;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Application.Concerts.Commands.CreateConcert;

public class CreateConcertCommandHandler(
    ICatalogDbContext context, 
    IValidator<CreateConcertCommand> validator,
    IMediator mediator) : IRequestHandler<CreateConcertCommand, Guid>
{
    public async Task<Guid> Handle(CreateConcertCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        var concert = new Concert
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            StartTime = request.StartTime,
            Description = request.Description,
            Venue = request.Venue,
            TicketPrice = request.TicketPrice
        };
        
        context.Concerts.Add(concert);
        
        await context.SaveChangesAsync(cancellationToken);
        
        await mediator.Publish(new ConcertCreatedNotification(concert.Id), cancellationToken); // for simplification, we're not using the outbox pattern here
        
        return concert.Id;
    }
}