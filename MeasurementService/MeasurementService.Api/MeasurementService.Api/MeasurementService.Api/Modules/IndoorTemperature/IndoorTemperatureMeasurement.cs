namespace MeasurementService.Api.Modules.IndoorTemperature;

// Incoming JSON file from relay:
public class IndoorTemperatureRequest
{
	public string? DeviceId { get; set; }
	public string? Type { get; set; }
	public string? Location { get; set; }
	public double? Value { get; set; }
	public string? Unit { get; set; }
	public string? Timestamp { get; set; }
}

// What is stored in the repository (database):
public class IndoorTemperatureMeasurement
{
	public int Id { get; set; }
	public string DeviceId { get; set; } = string.Empty;
	public double Value { get; set; }
	public string Unit { get; set; } = string.Empty;
	public DateTimeOffset Timestamp { get; set; }   // when the sensor measured
	public DateTimeOffset ReceivedAt { get; set; }  // when our API received it
}

// The outgoing JSON file to the dashboard:
public record IndoorTemperatureResponse(
	string Area,
	string DeviceId,
	double Value,
	string Unit,
	DateTimeOffset Timestamp,
	DateTimeOffset ReceivedAt)
{
	public static IndoorTemperatureResponse FromMeasurement(IndoorTemperatureMeasurement m) =>
		new("IndoorTemperature", m.DeviceId, m.Value, m.Unit, m.Timestamp, m.ReceivedAt);
}