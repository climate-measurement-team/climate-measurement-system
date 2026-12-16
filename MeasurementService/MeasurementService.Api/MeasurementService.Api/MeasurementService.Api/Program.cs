using MeasurementService.Api.Modules.OutdoorTemperature;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddOpenApi();

builder.Services.AddSingleton<HumidityRepository>();
builder.Services.AddScoped<HumidityService>();

builder.Services.AddOutdoorTemperatureModule();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapHumidityEndpoints();
app.MapOutdoorTemperatureEndpoints();

app.Run();
