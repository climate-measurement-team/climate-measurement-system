namespace MeasurementService.Api.Modules.OutdoorTemperature;

public class OutdoorTemperatureRequest
{
    public string? DeviceId { get; set; }
    public string? Type { get; set; }
    public string? Location { get; set; }
    public double? Value { get; set; }
    public string? Unit { get; set; }
    public string? Timestamp { get; set; }
}
public class OutdoorTemperatureMeasurement
{

public int Id { get; set; }
public double Value { get; set; }
public string DeviceId { get; set; } = string.Empty;
public DateTimeOffset Timestamp { get; set; }
public DateTimeOffset ReceivedAt { get; set; }
public string Unit { get; set; } = string.Empty;

}
public record OutdoorTemperatureResponse(
    string Area,
    string DeviceId,
    double Value,
    string Unit,
    DateTimeOffset Timestamp,
    DateTimeOffset ReceivedAt)
{
    public static OutdoorTemperatureResponse FromMeasurement(OutdoorTemperatureMeasurement measurement) =>
        new(
            Area: "Outside",
            DeviceId: measurement.DeviceId,
            Value: measurement.Value,
            Unit: measurement.Unit,
            Timestamp: measurement.Timestamp,
            ReceivedAt: measurement.ReceivedAt
        );
}

