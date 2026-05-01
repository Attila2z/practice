using MobilityTicketing.Application.Abstractions;
using MobilityTicketing.Application.Abstractions.Caching;
using MobilityTicketing.Application.Abstractions.Payments;
using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Application.Ticketing.Commands;
using MobilityTicketing.Application.Ticketing.Models;
using MobilityTicketing.Domain.Events;
using MobilityTicketing.Domain.Ticketing;

namespace MobilityTicketing.Application.Services;

public sealed class TicketPurchaseService(
    ITripRepository trips,
    IProductRepository products,
    ITicketRepository tickets,
    IPaymentRepository payments,
    IPaymentGateway paymentGateway,
    IAvailabilityCache availability,
    IEventPublisher events,
    IClock clock)
{
    public async Task<PurchaseTicketResult> PurchaseAsync(PurchaseTicketCommand command, CancellationToken cancellationToken = default)
    {
        var trip = await trips.GetByIdAsync(command.TripId, cancellationToken)
            ?? throw new InvalidOperationException("Trip not found.");

        var product = await products.GetActiveProductAsync("CPH", command.ProductCode, cancellationToken)
            ?? throw new InvalidOperationException("Product not found.");

        var remaining = await availability.GetRemainingSeatsAsync(trip.RouteId, trip.ServiceDate, cancellationToken);
        if (remaining is not null && remaining <= 0)
            throw new InvalidOperationException("Trip has no remaining capacity.");

        var amount = command.ClientQuotedPrice ?? product.Price;
        var charge = await paymentGateway.ChargeAsync(command.UserId, command.PaymentToken, amount, command.Currency, cancellationToken);
        if (!charge.Status.Equals("Captured", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Payment failed.");

        var now = clock.UtcNow;
        var ticket = new Ticket
        {
            UserId = command.UserId,
            TripId = trip.Id,
            ProductCode = product.ProductCode,
            TicketCode = CreateTicketCode(command.UserId, now),
            Status = "Paid",
            Price = amount,
            Currency = command.Currency,
            ValidFromUtc = now,
            ValidUntilUtc = now.AddMinutes(product.ValidMinutes),
            PurchasedUtc = now
        };

        await tickets.SaveAsync(ticket, cancellationToken);

        var payment = new Payment
        {
            UserId = command.UserId,
            TicketId = ticket.Id,
            ExternalPaymentReference = charge.ExternalReference,
            Amount = amount,
            Currency = command.Currency,
            Status = charge.Status,
            CreatedUtc = now
        };

        await payments.SaveAsync(payment, cancellationToken);
        await trips.IncrementReservedSeatsAsync(trip.Id, 1, cancellationToken);

        if (remaining.HasValue)
            await availability.SetRemainingSeatsAsync(trip.RouteId, trip.ServiceDate, remaining.Value - 1, cancellationToken);

        await events.PublishAsync(new TicketPurchasedEvent(
            ticket.Id,
            ticket.UserId,
            ticket.TripId,
            ticket.ProductCode,
            ticket.Price,
            ticket.Currency,
            ticket.PurchasedUtc), cancellationToken);

        return new PurchaseTicketResult(ticket.Id, ticket.TicketCode, ticket.Status, ticket.ValidFromUtc, ticket.ValidUntilUtc);
    }

    private static string CreateTicketCode(string userId, DateTime now)
        => $"{userId[..Math.Min(6, userId.Length)]}-{now:yyyyMMddHHmmss}";
}
