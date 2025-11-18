namespace TicketHub.Catalog.Domain.Entities;

public class Concert
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public decimal TicketPrice { get; set; }

    public bool IsDeleted { get; set; } = false;
}