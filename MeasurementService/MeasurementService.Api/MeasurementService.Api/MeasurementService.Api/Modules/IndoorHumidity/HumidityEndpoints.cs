namespace MeasurementService.Api.Modules.Humidity;

public static class HumidityEndpoints
{
    private const string BasePath = "/api/measurements/indoor/humidity";

    // 1. Register module services
    public static IServiceCollection AddIndoorHumidityModule(
        this IServiceCollection services)
    {
        services.AddSingleton<HumidityRepository>();
        services.AddScoped<HumidityService>();

        return services;
    }

    // 2. Map endpoints
    public static WebApplication MapIndoorHumidityEndpoints(
        this WebApplication app)
    {
        app.MapPost(BasePath,
            (HumidityMeasurement measurement, HumidityService service) =>
            {
                var result = service.AddMeasurement(measurement);

                if (result.Succeeded)
                {
                    return Results.Created(
                        $"{BasePath}/latest",
                        result.Measurement);
                }

                return Results.BadRequest(new
                {
                    message = result.Message
                });
            });

        app.MapGet($"{BasePath}/latest",
            (HumidityService service) =>
            {
                var measurement = service.GetLatestMeasurement();

                if (measurement == null)
                {
                    return Results.NotFound(new
                    {
                        message = "No humidity measurements found"
                    });
                }

                return Results.Ok(measurement);
            });

        return app;
    }
}
