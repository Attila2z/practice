using MobilityTicketing.Domain.Ticketing;

namespace MobilityTicketing.Application.Abstractions.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(string ticketId, CancellationToken cancellationToken = default);
    Task<Ticket?> GetByCodeAsync(string ticketCode, CancellationToken cancellationToken = default);
    Task SaveAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(string ticketId, string status, CancellationToken cancellationToken = default);
    Task AddValidationAsync(ValidationRecord validation, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ValidationRecord>> GetValidationsByTicketCodeAsync(string ticketCode, CancellationToken cancellationToken = default);
}
