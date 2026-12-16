namespace MeasurementService.Api.Modules.IndoorTemperature;

// The module's connection to the rest of the app:
//  1. AddIndoorTemperatureModule  → registers our classes (dependency injection)
//  2. MapIndoorTemperatureEndpoints → connects our URLs to our methods
public static class IndoorTemperatureEndpoints
{
	private const string BasePath = "/api/measurements/inside/temperature";

	// 1. Registration: tells ASP.NET which class to create when something asks for an interface
	public static IServiceCollection AddIndoorTemperatureModule(this IServiceCollection services)
	{
		// Singleton: ONE repository for the whole app, so the list survives between requests
		services.AddSingleton<IIndoorTemperatureRepository, IndoorTemperatureRepository>();

		// Scoped: a new service for every request (it stores nothing itself)
		services.AddScoped<IIndoorTemperatureService, IndoorTemperatureService>();

		return services;
	}

	// 2. URLs: which method runs for which address
	public static WebApplication MapIndoorTemperatureEndpoints(this WebApplication app)
	{
		var group = app.MapGroup(BasePath);

		group.MapPost("", ReceiveAsync);          // POST /api/measurements/inside/temperature
		group.MapGet("/latest", GetLatestAsync);  // GET  /api/measurements/inside/temperature/latest

		return app;
	}

	// POST: the relay sends a measurement here
	private static async Task<IResult> ReceiveAsync(IndoorTemperatureRequest request, IIndoorTemperatureService service)
	{
		var result = await service.SaveAsync(request);

		if (!result.IsSuccess)
		{
			// 400 Bad Request + the error messages. Nothing was saved.
			return Results.ValidationProblem(result.Errors, title: "Invalid indoor temperature");
		}

		// 201 Created + the saved measurement
		return Results.Created($"{BasePath}/latest", result.Measurement);
	}

	// GET: the dashboard asks for the newest measurement here
	private static async Task<IResult> GetLatestAsync(IIndoorTemperatureService service)
	{
		var latest = await service.GetLatestAsync();

		if (latest is null)
		{
			// 404 + explanation. Not a crash, so the dashboard can show "No measurement yet".
			return Results.NotFound(new { message = "No indoor temperature has been registered yet." });
		}

		// 200 OK + the measurement
		return Results.Ok(latest);
	}
}