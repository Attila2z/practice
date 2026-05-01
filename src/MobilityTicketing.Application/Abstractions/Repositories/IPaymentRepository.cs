using MobilityTicketing.Domain.Ticketing;

namespace MobilityTicketing.Application.Abstractions.Repositories;

public interface IPaymentRepository
{
    Task SaveAsync(Payment payment, CancellationToken cancellationToken = default);
    Task<Payment?> GetByExternalReferenceAsync(string externalReference, CancellationToken cancellationToken = default);
}
