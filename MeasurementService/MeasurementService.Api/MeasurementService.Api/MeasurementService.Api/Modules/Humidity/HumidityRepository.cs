public class HumidityRepository
{
    private readonly List<HumidityMeasurement> _measurements = new();

    public void AddMeasurement(HumidityMeasurement measurement)
    {
        _measurements.Add(measurement);
    }

    public HumidityMeasurement? GetLatestMeasurement()
    {
        return _measurements
            .OrderByDescending(m => m.Timestamp)
            .FirstOrDefault();
    }

}
