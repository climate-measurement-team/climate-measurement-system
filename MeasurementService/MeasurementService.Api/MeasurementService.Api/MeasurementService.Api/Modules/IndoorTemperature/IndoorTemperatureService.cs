using System.Globalization;
using System.Text.RegularExpressions;

namespace MeasurementService.Api.Modules.IndoorTemperature;

public interface IIndoorTemperatureService
{
	Task<IndoorTemperatureSaveResult> SaveAsync(IndoorTemperatureRequest request);
	Task<IndoorTemperatureResponse?> GetLatestAsync();
}

// The result of trying to save. Will return the saved measurement if successful, or a list of errors if not.
public class IndoorTemperatureSaveResult
{
	public bool IsSuccess => Errors.Count == 0;
	public IndoorTemperatureResponse? Measurement { get; init; }
	public Dictionary<string, string[]> Errors { get; init; } = new();
}

// Validation, and converting between the models.
public class IndoorTemperatureService : IIndoorTemperatureService
{
	private const string ExpectedUnit = "°C";

	// Matches a time zone at the END of the text: "Z", "+01:00", "-0500" etc.
	private static readonly Regex TimeZonePattern =
		new(@"(Z|[+-]\d{2}:?\d{2})$", RegexOptions.IgnoreCase);

	private readonly IIndoorTemperatureRepository _repository;

	// Call on startup to create the service with a repository.
	public IndoorTemperatureService(IIndoorTemperatureRepository repository)
	{
		_repository = repository;
	}

	public async Task<IndoorTemperatureSaveResult> SaveAsync(IndoorTemperatureRequest request)
	{
		var errors = new Dictionary<string, string[]>();

		// 1. deviceId: must exist and not be only spaces
		if (string.IsNullOrWhiteSpace(request.DeviceId))
		{
			errors["deviceId"] = ["deviceId is required and cannot be only whitespace."];
		}

		// 2. value: must exist, be a real finite number, and not be negative 
		if (request.Value is null)
		{
			errors["value"] = ["value is required and must be a number."];
		}
		else if (!double.IsFinite(request.Value.Value))
		{
			errors["value"] = ["value must be a finite number."];
		}
		else if (request.Value.Value < 0)
		{
			errors["value"] = ["Negative temperatures are not accepted indoors."];
		}

		// 3. unit: must be exactly °C
		if (request.Unit != ExpectedUnit)
		{
			errors["unit"] = [$"unit must be '{ExpectedUnit}'."];
		}

		// 4. timestamp: must be a valid time and include a time zone
		DateTimeOffset timestamp = default;
		if (string.IsNullOrWhiteSpace(request.Timestamp))
		{
			errors["timestamp"] = ["timestamp is required."];
		}
		else
		{
			var text = request.Timestamp.Trim();

			if (!DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp))
			{
				errors["timestamp"] = ["timestamp is not a valid date and time."];
			}
			else if (!TimeZonePattern.IsMatch(text))
			{
				errors["timestamp"] = ["timestamp must include a time zone, e.g. +01:00."];
			}
		}

		// If any errors were found, return them without saving anything.
		if (errors.Count > 0)
		{
			return new IndoorTemperatureSaveResult { Errors = errors };
		}

		// If no errors, create a new measurement and save it to the repository.
		var measurement = new IndoorTemperatureMeasurement
		{
			DeviceId = request.DeviceId!.Trim(),
			Value = request.Value!.Value,
			Unit = ExpectedUnit,
			Timestamp = timestamp,
			ReceivedAt = DateTimeOffset.UtcNow
		};

		var saved = await _repository.AddAsync(measurement);

		return new IndoorTemperatureSaveResult
		{
			Measurement = IndoorTemperatureResponse.FromMeasurement(saved)
		};
	}

	public async Task<IndoorTemperatureResponse?> GetLatestAsync()
	{
		var latest = await _repository.GetLatestAsync();

		if (latest is null)
		{
			return null;
		}

		return IndoorTemperatureResponse.FromMeasurement(latest);
	}
}