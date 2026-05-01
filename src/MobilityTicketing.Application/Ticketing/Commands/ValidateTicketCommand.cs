namespace MobilityTicketing.Application.Ticketing.Commands;

public sealed record ValidateTicketCommand(
    string TicketCode,
    string VehicleId,
    string StopId,
    string DeviceId);
