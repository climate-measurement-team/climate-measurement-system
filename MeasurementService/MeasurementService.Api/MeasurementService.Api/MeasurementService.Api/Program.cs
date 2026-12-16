using MeasurementService.Api.Modules.IndoorTemperature;
using MeasurementService.Api.Modules.OutdoorTemperature;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddOpenApi();
builder.Services.AddIndoorTemperatureModule();
builder.Services.AddOutdoorTemperatureModule();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapIndoorTemperatureEndpoints();
app.MapOutdoorTemperatureEndpoints();

app.Run();