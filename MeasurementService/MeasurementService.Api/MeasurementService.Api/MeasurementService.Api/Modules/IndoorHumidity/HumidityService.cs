using System.Globalization;

public class HumidityService
{
    private readonly HumidityRepository _repository;

    public HumidityService(HumidityRepository repository)
    {
        _repository = repository;
    }

    public HumidityMeasurementResult AddMeasurement(HumidityMeasurement measurement)
    {
        if (string.IsNullOrWhiteSpace(measurement.DeviceId))
            {
            return new HumidityMeasurementResult
                {
                Succeeded = false,
                Message = "DeviceId invalid"
                };
            }
        
        if (string.IsNullOrWhiteSpace(measurement.Timestamp) ||
            !DateTimeOffset.TryParseExact(
            measurement.Timestamp,
            "yyyy-MM-dd'T'HH:mm:sszzz",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var timestamp))
                {
                return new HumidityMeasurementResult
                    {
                    Succeeded = false,
                    Message = "Timestamp missing or invalid"
                    };
                }
        measurement.ParsedTimestamp = timestamp;

        if (measurement.Value == null)
            {
            return new HumidityMeasurementResult
                {
                Succeeded = false,
                Message = "Humidity value missing"
                };
            }

        if (!double.IsFinite(measurement.Value.Value) ||
            measurement.Value.Value < 0 ||
            measurement.Value.Value > 100)
            {
                return new HumidityMeasurementResult
                {
                Succeeded = false,
                Message = "Humidity value invalid"
                };
            }

        if (measurement.Unit != "%")
            {
                return new HumidityMeasurementResult
                {
                Succeeded = false,
                Message = "Humidity unit invalid"
                };
            }

        _repository.AddMeasurement(measurement);
        return new HumidityMeasurementResult
                {
                Succeeded = true,
                Message = "Humidity added to repository",
                Measurement = measurement
                };
    }

    public HumidityMeasurement? GetLatestMeasurement()
    {
        return _repository.GetLatestMeasurement();
    }
}
