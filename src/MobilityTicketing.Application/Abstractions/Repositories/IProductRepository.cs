using MobilityTicketing.Domain.Pricing;

namespace MobilityTicketing.Application.Abstractions.Repositories;

public interface IProductRepository
{
    Task<Product?> GetActiveProductAsync(string cityId, string productCode, CancellationToken cancellationToken = default);
}
