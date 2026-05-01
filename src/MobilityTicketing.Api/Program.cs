using MobilityTicketing.Application;
using MobilityTicketing.Application.Journeys;
using MobilityTicketing.Application.Operators;
using MobilityTicketing.Application.Services;
using MobilityTicketing.Application.Ticketing.Commands;
using MobilityTicketing.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/journeys/search", async (
    string cityId,
    string fromStopId,
    string toStopId,
    DateTime departureAfterUtc,
    int passengerCount,
    JourneySearchService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.SearchAsync(new JourneySearchRequest(cityId, fromStopId, toStopId, departureAfterUtc, passengerCount), cancellationToken);
    return Results.Ok(result);
});

app.MapPost("/tickets/purchase", async (
    PurchaseTicketCommand command,
    TicketPurchaseService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.PurchaseAsync(command, cancellationToken);
    return Results.Ok(result);
});

app.MapPost("/tickets/validate", async (
    ValidateTicketCommand command,
    TicketValidationService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.ValidateAsync(command, cancellationToken);
    return Results.Ok(result);
});

app.MapPut("/operator/{operatorId}/routes/{routeId}/timetable", async (
    string operatorId,
    string routeId,
    List<TimetableEntryDto> entries,
    TimetableService service,
    CancellationToken cancellationToken) =>
{
    await service.ReplaceRouteTimetableAsync(operatorId, routeId, entries, cancellationToken);
    return Results.NoContent();
});

app.MapGet("/reports/{cityId}/monthly-revenue/{month}", async (
    string cityId,
    string month,
    ReportingService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.GetMonthlyRevenueAsync(cityId, month, cancellationToken);
    return Results.Ok(result);
});

app.Run();
