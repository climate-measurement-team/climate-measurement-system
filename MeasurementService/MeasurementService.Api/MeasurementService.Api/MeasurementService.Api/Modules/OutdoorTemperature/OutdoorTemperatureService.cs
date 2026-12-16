using System.Globalization;
using System.Text.RegularExpressions;
namespace MeasurementService.Api.Modules.OutdoorTemperature;

public interface IOutdoorTemperatureService
{
    Task<OutdoorTemperatureSaveResult> SaveAsync(OutdoorTemperatureRequest request);
    Task<OutdoorTemperatureResponse?> GetLatestAsync();
}
public class OutdoorTemperatureSaveResult
{
    public bool IsSuccess => Errors.Count == 0;
    public OutdoorTemperatureResponse? Measurement { get; init; }
    public Dictionary<string, string[]> Errors { get; init; } = new();
}
// Validation and conversion between the models
public class OutdoorTemperatureService : IOutdoorTemperatureService
{
    private const string ExpectedUnit = "°C";
    private static readonly Regex TimeZonePattern =
    new(@"(Z|[+-]\d{2}:?\d{2})$", RegexOptions.IgnoreCase);

    private readonly IOutdoorTemperatureRepository _repository;

    public OutdoorTemperatureService(IOutdoorTemperatureRepository repository)
    {
        _repository = repository;
    }
    public async Task<OutdoorTemperatureSaveResult> SaveAsync(OutdoorTemperatureRequest request)
{
    var errors = new Dictionary<string, string[]>();
    if (string.IsNullOrWhiteSpace(request.DeviceId))
{
    errors["deviceId"] = ["deviceId is required and cannot be only whitespace."];
}
if (request.Type != "temperature")
{
    errors["type"] = ["type must be 'temperature'."];
}
if (request.Location != "outside")
{
    errors["location"] = ["location must be 'outside'."];
}
if (request.Value is null)
{
    errors["value"] = ["value is required and must be a number."];
}
else if (!double.IsFinite(request.Value.Value))
{
    errors["value"] = ["value must be a finite number."];
}
if (request.Unit != ExpectedUnit)
{
    errors["unit"] = [$"unit must be '{ExpectedUnit}'."];
}
DateTimeOffset timestamp = default;

if (string.IsNullOrWhiteSpace(request.Timestamp))
{
    errors["timestamp"] = ["timestamp is required."];
}
else
{
    var text = request.Timestamp.Trim();

    if (!DateTimeOffset.TryParse(
        text,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out timestamp))
    {
        errors["timestamp"] = ["timestamp is not a valid date and time."];
    }
    else if (!TimeZonePattern.IsMatch(text))
    {
        errors["timestamp"] = ["timestamp must include a time zone, e.g. +01:00."];
    }
}
if (errors.Count > 0)
{
    return new OutdoorTemperatureSaveResult { Errors = errors };
}
var measurement = new OutdoorTemperatureMeasurement
{
    DeviceId = request.DeviceId!.Trim(),
    Value = request.Value!.Value,
    Unit = ExpectedUnit,
    Timestamp = timestamp,
    ReceivedAt = DateTimeOffset.UtcNow
};
var saved = await _repository.AddAsync(measurement);
return new OutdoorTemperatureSaveResult
{
    Measurement = OutdoorTemperatureResponse.FromMeasurement(saved)
};
}
public async Task<OutdoorTemperatureResponse?> GetLatestAsync()
{
    var latest = await _repository.GetLatestAsync();

    if (latest is null)
    {
        return null;
    }

    return OutdoorTemperatureResponse.FromMeasurement(latest);
}
}
