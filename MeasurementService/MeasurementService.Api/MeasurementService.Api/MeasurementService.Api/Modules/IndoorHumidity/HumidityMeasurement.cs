public class HumidityMeasurement
{
    public string? DeviceId { get; set; }
    public double? Value { get; set; }
    public string? Unit { get; set; }
    public string? Timestamp { get; set; }
    public DateTimeOffset? ParsedTimestamp { get; set; }
}
