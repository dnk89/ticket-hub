using FluentValidation;

namespace TicketHub.Catalog.Application.Concerts.Commands.CreateConcert;

public class CreateConcertCommandValidator : AbstractValidator<CreateConcertCommand>
{
    public CreateConcertCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(200);
        
        RuleFor(c => c.Description)
            .NotEmpty();
        
        RuleFor(c => c.StartTime)
            .GreaterThan(DateTime.UtcNow);
        
        RuleFor(c => c.TicketPrice)
            .GreaterThan(0);
        
        RuleFor(c => c.Venue)
            .NotEmpty();
    }
}