using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MobilityTicketing.Application.Abstractions.ReadModels;
using MobilityTicketing.Domain.Events;
using MobilityTicketing.Infrastructure.Events;

namespace MobilityTicketing.Worker;

public sealed class ReadModelProjectionWorker(
    BackgroundQueueEventPublisher queue,
    IJourneySearchReadStore journeySearch,
    ILogger<ReadModelProjectionWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var message in queue.ReadAllAsync(stoppingToken))
        {
            switch (message)
            {
                case TimetableChangedEvent e:
                    await journeySearch.UpsertRouteAsync(e.RouteId, stoppingToken);
                    break;
                case TicketPurchasedEvent e:
                    logger.LogInformation("Ticket purchased event projected: {TicketId}", e.TicketId);
                    break;
                case TicketValidatedEvent e:
                    logger.LogInformation("Ticket validated event projected: {TicketId}", e.TicketId);
                    break;
            }
        }
    }
}
