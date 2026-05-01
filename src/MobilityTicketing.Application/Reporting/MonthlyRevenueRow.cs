namespace MobilityTicketing.Application.Reporting;

public sealed record MonthlyRevenueRow(
    string OperatorId,
    string OperatorName,
    string Month,
    double GrossRevenue,
    string Currency,
    long TicketCount);
