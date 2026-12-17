using MeasurementService.Api.Modules.Humidity;
using MeasurementService.Api.Modules.OutdoorTemperature;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddOpenApi();

builder.Services.AddIndoorHumidityModule();
builder.Services.AddOutdoorTemperatureModule();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapIndoorHumidityEndpoints();
app.MapOutdoorTemperatureEndpoints();

app.Run();
