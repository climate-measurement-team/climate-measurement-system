# Climate Measurement System

## 1. Projektbeskrivning

Vi utvecklar ett backend-system för ett klimatmätningssystem. Systemet tar emot mätdata från sensorer via en relay-applikation, hanterar och validerar informationen via ett gemensamt REST API och presenterar de senaste mätvärdena i en dashboard.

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

Systemet består av datakällor, en MQTT-broker, en relay-applikation, en gemensam backend och en dashboard med tre mätkort som visar de tre modulernas data.

**Dataflöde:**

Datakälla → MQTT-broker → Relay-applikation → Backend API → Dashboard

Backend är uppbyggd som en modulär monolit i ASP.NET Core. Varje mätområde hanteras av en separat modul i samma applikation.

Dashboarden är implementerad som en webbsida och hämtar de senaste mätvärdena från backendens API för samtliga tre mätområden. Den visar värde, enhet, tidsstämpel och status för inomhustemperatur, utomhustemperatur och luftfuktighet inomhus. Dashboarden uppdaterar mätvärdena automatiskt med jämna intervall.

## 5. Projektstruktur

Projektet är organiserat som en ASP.NET Core-applikation med separata moduler för respektive mätområde.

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
│   ├── Integration-TestCase.md
│   ├── test-outdoor-temperature.md
│   └── testcase-indoor-temperature.md
│
├── MeasurementService/
│   └── MeasurementService.Api/
│       └── MeasurementService.Api/
│           ├── Modules/
│           │   ├── IndoorHumidity/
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

Testfall och testresultat dokumenteras i [IndoorHumidity-TestCases.md](docs/IndoorHumidity-TestCases.md).

### OutdoorTemperature

Testfall och testresultat dokumenteras i [test-outdoor-temperature.md](docs/test-outdoor-temperature.md).

### IndoorTemperature

Testning och testresultat dokumenteras i [testcase-indoor-temperature.md](docs/testcase-indoor-temperature.md).

### Integrationstest av dashboard

Ett testfall för att se att dashboarden fungerar korrekt och hämtar mätvärden från alla tre moduler har gjorts och finns dokumenterat i [Integration-TestCase.md](docs/Integration-TestCase.md).

## 8. Komma igång

### Förutsättningar

- .NET SDK som motsvarar projektets TargetFramework.
- Git.
- En utvecklingsmiljö som exempelvis Visual Studio Code eller GitHub Codespaces.

### Starta backend

Kör följande kommando från projektets rotmapp:

Bygg backend och kontrollera att projektet kompilerar utan fel:
```bash
dotnet build MeasurementService/MeasurementService.Api/MeasurementService.Api/MeasurementService.Api.csproj
```

Starta backend:
```bash
dotnet run --project MeasurementService/MeasurementService.Api/MeasurementService.Api/MeasurementService.Api.csproj
```

När applikationen startat visas vilken adress och port API:et lyssnar på i terminalen.

I utvecklingsmiljö finns även OpenAPI-dokumentation tillgänglig via `/openapi/v1.json`.

### Starta climate relay

Backend-API:et måste vara igång innan relay-applikationerna startas.

Starta varje relay i en separat terminal. Varje relay vidarebefordrar mätvärden för sitt respektive mätområde till motsvarande POST-endpoint.

Kommandona nedan använder `localhost:5276` som exempel på API-adress. Om API:et körs på en annan port eller i en annan miljö behöver URL:en uppdateras så att den stämmer överens med den aktuella konfigurationen.

#### Indoor temperature
```bash
dotnet run --project climate-relay-source/ClimateRelay.csproj -- -type inside-temp -url http://localhost:5276/api/measurements/inside/temperature
```

#### Outdoor temperature
```bash
dotnet run --project climate-relay-source/ClimateRelay.csproj -- -type outside-temp -url http://localhost:5276/api/measurements/outside/temperature
```

#### Indoor humidity
```bash
dotnet run --project climate-relay-source/ClimateRelay.csproj -- -type inside-humidity -url http://localhost:5276/api/measurements/indoor/humidity
```

### Starta dashboarden

Dashboarden kan öppnas i genom t ex Visual Studio eller Visual Studio Code.

**Visual Studio**

1. Öppna projektets solution i Visual Studio.
2. Leta upp `Dashboard/index.html` i Solution Explorer.
3. Högerklicka på filen och välj **View in Browser** för att öppna dashboarden i webbläsaren.

**Visual Studio Code**

1. Öppna projektet i Visual Studio Code.
2. Öppna `Dashboard/index.html`.
3. Om tillägget Live Server är installerat, högerklicka på filen och välj **Open with Live Server**.

Dashboarden använder den API-URL som är konfigurerad i `Dashboard/Scripts/dashboard.js`. Kontrollera att URL:en stämmer överens med den miljö där backend-API:et körs.

## 9. AI-användning

AI har använts som stöd under utvecklingen för att förstå tekniska koncept, diskutera arkitektur och kodstruktur samt få hjälp med felsökning, testning och dokumentation.

Kod och förslag har kontrollerats genom egen granskning, byggande av projektet och manuella tester av API:ets endpoints.

ChatGPT har använts som stöd vid generering av HTML- och CSS-kod för dashboardens användargränssnitt. Den genererade koden har därefter granskats, anpassats och integrerats i projektet av gruppen.

Gruppmedlemmarna ansvarar för att förstå och kunna förklara den kod och de lösningar som de har bidragit med.

## 10. Begränsningar och kända problem

- Mätvärden lagras för närvarande i minnet (in-memory storage).
- Lagrade mätvärden försvinner när backend-applikationen startas om.
- Systemet använder en enkel dashboard som hämtar och visar de senaste mätvärdena.
- Systemet har verifierats genom manuella tester av API:ets endpoints samt integrationstest av dashboarden med samtliga tre mätområden.
