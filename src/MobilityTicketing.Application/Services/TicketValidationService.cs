using MobilityTicketing.Application.Abstractions;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Application.Ticketing.Commands;
using MobilityTicketing.Application.Ticketing.Models;
using MobilityTicketing.Domain.Events;
using MobilityTicketing.Domain.Ticketing;

namespace MobilityTicketing.Application.Services;

public sealed class TicketValidationService(
    ITicketRepository tickets,
    IEventPublisher events,
    IClock clock)
{
    public async Task<TicketValidationResult> ValidateAsync(ValidateTicketCommand command, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var ticket = await tickets.GetByCodeAsync(command.TicketCode, cancellationToken);

        if (ticket is null)
            return new TicketValidationResult("unknown", false, "Ticket not found", now);

        if (ticket.Status != "Paid")
            return new TicketValidationResult(ticket.Id, false, "Ticket is not paid", now);

        if (ticket.ValidUntilUtc < now)
            return new TicketValidationResult(ticket.Id, false, "Ticket has expired", now);

        var validation = new ValidationRecord
        {
            TicketId = ticket.Id,
            TicketCode = command.TicketCode,
            VehicleId = command.VehicleId,
            StopId = command.StopId,
            DeviceId = command.DeviceId,
            Result = "Accepted",
            ValidationUtc = now
        };

        await tickets.AddValidationAsync(validation, cancellationToken);
        await tickets.UpdateStatusAsync(ticket.Id, "Validated", cancellationToken);

        await events.PublishAsync(new TicketValidatedEvent(
            ticket.Id,
            ticket.TicketCode,
            command.VehicleId,
            command.StopId,
            command.DeviceId,
            validation.Result,
            validation.ValidationUtc), cancellationToken);

        return new TicketValidationResult(ticket.Id, true, "Accepted", now);
    }
}
