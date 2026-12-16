namespace MeasurementService.Api.Modules.OutdoorTemperature;

public interface IOutdoorTemperatureRepository
{
	Task<OutdoorTemperatureMeasurement> AddAsync(OutdoorTemperatureMeasurement measurement);

	Task<OutdoorTemperatureMeasurement?> GetLatestAsync();
    }
public class OutdoorTemperatureRepository : IOutdoorTemperatureRepository
{
    private readonly List<OutdoorTemperatureMeasurement> _measurements = new();
    private readonly object _lock = new();
    private int _nextId = 1;
    public Task<OutdoorTemperatureMeasurement> AddAsync(OutdoorTemperatureMeasurement measurement)
{
    lock (_lock)
    {
        measurement.Id = _nextId;
        _nextId++;

        _measurements.Add(measurement);
    }

    return Task.FromResult(measurement);
}
public Task<OutdoorTemperatureMeasurement?> GetLatestAsync()
{
    lock (_lock)
    {
        var latest = _measurements
            .OrderByDescending(m => m.Timestamp)
            .ThenByDescending(m => m.Id)
            .FirstOrDefault();

        return Task.FromResult(latest);
    }
}
}

