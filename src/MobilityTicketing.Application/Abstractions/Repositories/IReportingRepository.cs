using MobilityTicketing.Application.Reporting;

namespace MobilityTicketing.Application.Abstractions.Repositories;

public interface IReportingRepository
{
    Task<IReadOnlyList<MonthlyRevenueRow>> GetMonthlyRevenueAsync(string cityId, string month, CancellationToken cancellationToken = default);
}
