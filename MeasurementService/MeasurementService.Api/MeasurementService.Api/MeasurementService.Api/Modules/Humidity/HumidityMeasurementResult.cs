public class HumidityMeasurementResult
{
    public required bool Succeeded { get; set; }
    public string? Message { get; set; }
    public HumidityMeasurement? Measurement { get; set; }
}
