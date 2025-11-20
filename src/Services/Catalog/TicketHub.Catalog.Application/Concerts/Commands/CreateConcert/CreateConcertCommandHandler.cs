using FluentValidation;
using MediatR;
using TicketHub.Catalog.Application.Common.Interfaces;
using TicketHub.Catalog.Domain.Entities;

namespace TicketHub.Catalog.Application.Concerts.Commands.CreateConcert;

public class CreateConcertCommandHandler(
    ICatalogDbContext context, 
    IValidator<CreateConcertCommand> validator) : IRequestHandler<CreateConcertCommand, Guid>
{
    public async Task<Guid> Handle(CreateConcertCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            // ToDo: Later, use a custom ValidationException that middleware catches and turns into 400 Bad Request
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
        
        return concert.Id;
    }
}