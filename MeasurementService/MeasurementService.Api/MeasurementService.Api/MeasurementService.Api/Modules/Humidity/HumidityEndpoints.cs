public static class HumidityEndpoints
{
    public static void MapHumidityEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/measurements/indoor/humidity",
            (HumidityMeasurement measurement, HumidityService service) =>
            {
                var result = service.AddMeasurement(measurement);

                if (result.Succeeded)
                    {
                    return Results.Created(
                        "/api/measurements/indoor/humidity/latest",
                        result.Measurement
                        );
                    }
                return Results.BadRequest(new
                    {
                    message = result.Message
                    });
            });
        
        app.MapGet("/api/measurements/indoor/humidity/latest",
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
    }
}
