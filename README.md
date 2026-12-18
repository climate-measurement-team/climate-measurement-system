# Climate Measurement System

## 1. Projektbeskrivning

Vi utvecklar ett backend-system för ett klimatmätningssystem. Systemet tar emot mätdata från sensorer via en relay-applikation, hanterar och validerar informationen via ett gemensamt REST API och ska senare presentera mätvärden i en dashboard.

Projektet är uppbyggt som en modulär monolit där varje mätområde har en separat modul med egna endpoints, services och repositories.

## 2. Gruppmedlemmar och ansvarsområden

| Gruppmedlem | Mätområde | Modul |
|---|---|---|
| Kim | Utomhustemperatur | OutdoorTemperature |
| Vilmer | Inomhustemperatur | IndoorTemperature |
| Hanna | Luftfuktighet inomhus | IndoorHumidity |

## 3. Teknik och verktyg

- Programmeringsspråk: C#
- Backend: ASP.NET Core
- API: REST API med Minimal APIs
- Lagring: In-memory storage
- Dependency Injection: ASP.NET Core DI
- Versionshantering: Git och GitHub
- Projektplanering: Jira
- Utvecklingsmiljö: Visual Studio Code och GitHub Codespaces

## 4. Systemöversikt

Systemet består av datakällor, en MQTT-broker, en relay-applikation, en gemensam backend och en planerad dashboard.

**Dataflöde:**

Datakälla → MQTT-broker → Relay-applikation → Backend API → Dashboard

Backend är uppbyggd som en modulär monolit i ASP.NET Core. Varje mätområde hanteras av en separat modul i samma applikation.

Dashboarden är implementerad som en webbsida och hämtar mätvärden från backendens API. Den visar bland annat den senaste utomhustemperaturen med värde, enhet, tidsstämpel och status.

## 5. Projektstruktur

Projektet är organiserat som en ASP.NET Core-applikation med separata moduler för respektive mätområde.

```text
```text
climate-measurement-system/
│
├── Dashboard/
│   ├── Scripts/
│   │   └── dashboard.js
│   ├── index.html
│   └── styles.css
│
├── docs/
│   ├── IndoorHumidity-TestCases.md
│   └── test-outdoor-temperature.md
│
├── MeasurementService/
│   └── MeasurementService.Api/
│       └── MeasurementService.Api/
│           ├── Modules/
│           │   ├── Humidity/
│           │   │   ├── HumidityEndpoints.cs
│           │   │   ├── HumidityMeasurement.cs
│           │   │   ├── HumidityMeasurementResult.cs
│           │   │   ├── HumidityRepository.cs
│           │   │   └── HumidityService.cs
│           │   │
│           │   ├── IndoorTemperature/
│           │   │   ├── IndoorTemperatureEndpoints.cs
│           │   │   ├── IndoorTemperatureMeasurement.cs
│           │   │   ├── IndoorTemperatureRepository.cs
│           │   │   ├── IndoorTemperatureService.cs
│           │   │   └── IndoorTemperature.http
│           │   │
│           │   └── OutdoorTemperature/
│           │       ├── OutdoorTemperatureEndpoints.cs
│           │       ├── OutdoorTemperatureMeasurement.cs
│           │       ├── OutdoorTemperatureRepository.cs
│           │       └── OutdoorTemperatureService.cs
│           │
│           ├── Properties/
│           ├── Program.cs
│           ├── appsettings.json
│           └── MeasurementService.Api.csproj
│
├── .gitignore
└── README.md
```

### Modulernas ansvar

Varje mätområde har en egen modul med separata ansvarsområden:

- **Endpoints:** Hanterar inkommande HTTP-anrop och API-rutter.
- **Measurement:** Innehåller datamodeller för mätvärden.
- **Service:** Hanterar validering, affärslogik och kommunikation med repository.
- **Repository:** Hanterar lagring och hämtning av mätvärden.

Varje modul ansvarar även för att registrera sina egna beroenden och koppla in sina endpoints.

`Program.cs` ansvarar för att konfigurera applikationen, registrera de gemensamma funktionerna och koppla in modulerna.

## 6. API-endpoints

### IndoorHumidity – Hanna

| Method | Endpoint | Beskrivning |
|---|---|---|
| POST | `/api/measurements/indoor/humidity` | Registrerar en luftfuktighetsmätning |
| GET | `/api/measurements/indoor/humidity/latest` | Hämtar den senaste luftfuktighetsmätningen |

### IndoorTemperature – Vilmer

| Method | Endpoint | Beskrivning |
|---|---|---|
| POST | `/api/measurements/inside/temperature` | Registrerar en inomhustemperaturmätning |
| GET | `/api/measurements/inside/temperature/latest` | Hämtar den senaste inomhustemperaturmätningen |

### OutdoorTemperature – Kim

| Method | Endpoint | Beskrivning |
|---|---|---|
| POST | `/api/measurements/outside/temperature` | Registrerar en utomhustemperaturmätning |
| GET | `/api/measurements/outside/temperature/latest` | Hämtar den senaste utomhustemperaturmätningen |

## 7. Testning

Testfall och testresultat dokumenteras i mappen `docs`.

### IndoorHumidity

Testfallen för luftfuktighetsmodulen finns i [IndoorHumidity-TestCases.md](docs/IndoorHumidity-TestCases.md).

Två manuella testfall har genomförts:

- TC-HUM-01: Registrera och hämta giltig luftfuktighetsmätning.
- TC-HUM-02: Avvisa ogiltig luftfuktighetsmätning och kontrollera att tidigare giltig mätning finns kvar.

### OutdoorTemperature

Testfall och testresultat dokumenteras i [test-outdoor-temperature.md](docs/test-outdoor-temperature.md).

### IndoorTemperature

Testning och testresultat dokumenteras när modulens verifiering är genomförd.

## 8. Komma igång

### Förutsättningar

- .NET SDK som motsvarar projektets TargetFramework.
- Git.
- En utvecklingsmiljö som exempelvis Visual Studio Code eller GitHub Codespaces.

### Starta backend

Kör följande kommando från projektets rotmapp:

```bash
dotnet run --project MeasurementService/MeasurementService.Api/MeasurementService.Api/MeasurementService.Api.csproj
```

När applikationen startat visas vilken adress och port API:et lyssnar på i terminalen.

I utvecklingsmiljö finns även OpenAPI-dokumentation tillgänglig via `/openapi/v1.json`.

## 9. AI-användning

AI har använts som stöd under utvecklingen för att förstå tekniska koncept, diskutera arkitektur och kodstruktur samt få hjälp med felsökning, testning och dokumentation.

Kod och förslag har kontrollerats genom egen granskning, byggande av projektet och manuella tester av API:ets endpoints.

Gruppmedlemmarna ansvarar för att förstå och kunna förklara den kod och de lösningar som de har bidragit med.

## 10. Begränsningar och kända problem

- Mätvärden lagras för närvarande i minnet (in-memory storage).
- Lagrade mätvärden försvinner när backend-applikationen startas om.
- Dashboarden är ännu inte implementerad.
- Integration med relay-applikationen behöver verifieras för samtliga mätområden.
- Hela systemet behöver testas tillsammans efter att gruppens moduler har integrerats.
