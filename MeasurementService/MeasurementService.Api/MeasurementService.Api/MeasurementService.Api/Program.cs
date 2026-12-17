using MeasurementService.Api.Modules.Humidity;
using MeasurementService.Api.Modules.IndoorTemperature;
using MeasurementService.Api.Modules.OutdoorTemperature;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register services
builder.Services.AddOpenApi();

builder.Services.AddIndoorHumidityModule();
builder.Services.AddIndoorTemperatureModule();
builder.Services.AddOutdoorTemperatureModule();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseHttpsRedirection();

app.MapIndoorHumidityEndpoints();
app.MapIndoorTemperatureEndpoints();
app.MapOutdoorTemperatureEndpoints();

app.Run();
