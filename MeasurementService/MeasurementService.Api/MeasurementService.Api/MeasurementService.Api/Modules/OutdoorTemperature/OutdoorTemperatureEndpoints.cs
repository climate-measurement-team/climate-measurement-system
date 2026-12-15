namespace MeasurementService.Api.Modules.OutdoorTemperature;

// Connects the module to the rest of the app
public static class OutdoorTemperatureEndpoints
{
    private const string BasePath = "/api/measurements/outside/temperature";

    // 1. Registration
    public static IServiceCollection AddOutdoorTemperatureModule(
        this IServiceCollection services)
    {
        services.AddSingleton<IOutdoorTemperatureRepository, OutdoorTemperatureRepository>();

        services.AddScoped<IOutdoorTemperatureService, OutdoorTemperatureService>();

        return services;
    }

    // 2. URLs
    public static WebApplication MapOutdoorTemperatureEndpoints(
        this WebApplication app)
    {
        var group = app.MapGroup(BasePath);

        group.MapPost("", ReceiveAsync);
        group.MapGet("/latest", GetLatestAsync);

        return app;
    }

    // POST: receives a measurement
    private static async Task<IResult> ReceiveAsync(
        OutdoorTemperatureRequest request,
        IOutdoorTemperatureService service)
    {
        var result = await service.SaveAsync(request);

        if (!result.IsSuccess)
        {
            return Results.ValidationProblem(
                result.Errors,
                title: "Invalid outdoor temperature");
        }

        return Results.Created(
            $"{BasePath}/latest",
            result.Measurement);
    }

    // GET: retrieves the latest measurement
    private static async Task<IResult> GetLatestAsync(
        IOutdoorTemperatureService service)
    {
        var latest = await service.GetLatestAsync();

        if (latest is null)
        {
            return Results.NotFound(new
            {
                message = "No outdoor temperature has been registered yet."
            });
        }

        return Results.Ok(latest);
    }
}