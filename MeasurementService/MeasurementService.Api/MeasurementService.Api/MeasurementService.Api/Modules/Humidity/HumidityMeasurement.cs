public class HumidityMeasurement
{
    public required string DeviceId { get; set; }
    public required double Value { get; set; }
    public required string Unit { get; set; }
    public required DateTimeOffset Timestamp { get; set; }
}
