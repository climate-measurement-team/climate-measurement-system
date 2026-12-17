namespace MeasurementService.Api.Modules.IndoorTemperature;

// Tells the repository what methods every indoor temperature repository must have
public interface IIndoorTemperatureRepository
{
	Task<IndoorTemperatureMeasurement> AddAsync(IndoorTemperatureMeasurement measurement);
	Task<IndoorTemperatureMeasurement?> GetLatestAsync();
}

// Creates the repository for indoor temperature measurements
public class IndoorTemperatureRepository : IIndoorTemperatureRepository
{
	private readonly List<IndoorTemperatureMeasurement> _measurements = new();
	private readonly object _lock = new();
	private int _nextId = 1;

	public Task<IndoorTemperatureMeasurement> AddAsync(IndoorTemperatureMeasurement measurement)
	{
		lock (_lock)
		{
			measurement.Id = _nextId;
			_nextId++;
			_measurements.Add(measurement);
		}
		return Task.FromResult(measurement);
	}

	public Task<IndoorTemperatureMeasurement?> GetLatestAsync()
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