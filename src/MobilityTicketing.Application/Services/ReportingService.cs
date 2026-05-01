using MobilityTicketing.Application.Abstractions.Repositories;
using MobilityTicketing.Application.Reporting;

namespace MobilityTicketing.Application.Services;

public sealed class ReportingService(IReportingRepository reporting)
{
    public Task<IReadOnlyList<MonthlyRevenueRow>> GetMonthlyRevenueAsync(string cityId, string month, CancellationToken cancellationToken = default)
        => reporting.GetMonthlyRevenueAsync(cityId, month, cancellationToken);
}
