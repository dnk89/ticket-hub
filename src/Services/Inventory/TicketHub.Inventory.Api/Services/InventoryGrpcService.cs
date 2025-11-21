using Grpc.Core;
using TicketHub.Inventory.Api.Grpc;

namespace TicketHub.Inventory.Api.Services;

public class InventoryGrpcService(ILogger<InventoryGrpcService> logger) : InventoryService.InventoryServiceBase
{
    public override Task<CheckStockResponse> CheckStock(CheckStockRequest request, ServerCallContext context)
    {
        logger.LogInformation("Checking stock for Concert: {ConcertId}", request.ConcertId);
        
        // ToDo: Later we should query the database for the stock. For now we just mock it.
        
        // Mock logic: Even IDs are sold out, odd IDs are available.
        var isAvailable = request.ConcertId.GetHashCode() % 2 != 0;
        
        return Task.FromResult(new CheckStockResponse
        {
            IsAvailable = isAvailable,
            AvailableCount = isAvailable ? 100 : 0
        });
    }
}