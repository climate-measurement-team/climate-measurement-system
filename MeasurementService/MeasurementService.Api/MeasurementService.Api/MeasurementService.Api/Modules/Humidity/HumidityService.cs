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

        if (!double.IsFinite(measurement.Value) ||
            measurement.Value < 0 ||
            measurement.Value > 100)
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

        //add validation of timestamp here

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
