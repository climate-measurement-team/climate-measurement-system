# Testdokumentation – OutdoorTemperature

## Syfte

Testerna verifierar att OutdoorTemperature-modulen kan ta emot, validera, spara och hämta utomhustemperaturer via REST API. Även integrationen med ClimateRelay och visningen i dashboarden testas.

## Testmiljö

- Operativsystem: Windows
- Utvecklingsmiljö: Visual Studio Code
- API: ASP.NET Core Minimal API
- Testverktyg: REST Client i Visual Studio Code
- Dashboard: HTML, CSS och JavaScript
- Lagring: In-memory repository

## Testfall 1 – Giltig temperatur

**Syfte:** Kontrollera att API:et accepterar och sparar en giltig utomhustemperatur.

**Metod:** POST  
**Endpoint:** `/api/measurements/outside/temperature`

**Testdata:**
```json
{
  "deviceId": "temp-outside-01",
  "type": "temperature",
  "location": "outside",
  "value": -2.5,
  "unit": "°C",
  "timestamp": "2026-12-15T08:15:00+01:00"
}
```

**Genomförande:**
1. Startade API:et lokalt.
2. Skickade en POST-förfrågan med testdata via REST Client.
3. Kontrollerade API:ets svar.

**Förväntat resultat:** API:et svarar med `201 Created` och sparar mätningen.

**Faktiskt resultat:** API:et svarade med `201 Created`. Mätningen sparades och returnerades med korrekt värde, enhet och tidsstämpel.

**Status:** GODKÄNT

## Testfall 2 – Ogiltig enhet

**Syfte:** Kontrollera att API:et avvisar en mätning med felaktig enhet.

**Metod:** POST  
**Endpoint:** `/api/measurements/outside/temperature`

**Testdata:** Samma testdata som i testfall 1, men med enheten ändrad till `F`.

**Genomförande:**
1. Skickade en POST-förfrågan med enheten `F`.
2. Kontrollerade API:ets svar.
3. Kontrollerade att den ogiltiga mätningen inte sparades.

**Förväntat resultat:** API:et svarar med `400 Bad Request` eftersom endast Celsius (`°C`) accepteras.

**Faktiskt resultat:** API:et returnerade `400 Bad Request` med ett valideringsfel. Mätningen sparades inte.

**Status:** GODKÄNT

## Testfall 3 – Hämta senaste mätningen

**Syfte:** Kontrollera att API:et kan returnera den senast sparade utomhustemperaturen.

**Metod:** GET  
**Endpoint:** `/api/measurements/outside/temperature/latest`

**Förutsättning:** En giltig mätning har tidigare sparats.

**Genomförande:**
1. Skickade en GET-förfrågan till endpointen.
2. Kontrollerade API:ets svar och returnerade mätvärde.

**Förväntat resultat:** API:et svarar med `200 OK` och returnerar den senast sparade mätningen.

**Faktiskt resultat:** API:et svarade med `200 OK` och returnerade den sparade utomhustemperaturen `-2.5 °C`.

**Status:** GODKÄNT

## Testfall 4 – Integration med ClimateRelay

**Syfte:** Verifiera att OutdoorTemperature-modulen kan ta emot riktiga mätvärden från väderstationen via lärarens ClimateRelay-applikation.

**Förutsättningar:**
- ASP.NET Core API startat lokalt.
- ClimateRelay startad med mätvärdet `outside-temp`.
- Mottagande endpoint: `http://localhost:5276/api/measurements/outside/temperature`.

**Genomförande:**
1. Startade API:et lokalt.
2. Startade ClimateRelay med följande kommando:

```powershell
.\ClimateRelay.exe -type outside-temp -url "http://localhost:5276/api/measurements/outside/temperature"
```

3. ClimateRelay hämtade en mätning från MQTT och skickade den vidare till API:et.
4. API:et tog emot och sparade mätningen.
5. Hämtade den senaste mätningen med GET-anropet `/api/measurements/outside/temperature/latest`.

**Förväntat resultat:** API:et tar emot och sparar mätningen från ClimateRelay. Mätningen ska kunna hämtas via GET-endpointen.

**Faktiskt resultat:**
- ClimateRelay visade `HTTP 201 Created`.
- GET-anropet returnerade `HTTP 200 OK`.
- Det hämtade mätvärdet var `2.0 °C`.
- Mätningen innehöll deviceId och tidsstämpel.

**Status:** GODKÄNT

Hela dataflödet från MQTT via ClimateRelay till OutdoorTemperature API och vidare till GET-endpointen fungerade.

## Testfall 5 – Visa utomhustemperatur i dashboarden

**Syfte:** Kontrollera att dashboarden hämtar och visar den senaste utomhustemperaturen från API:et.

**Förutsättningar:**
- API:et är startat lokalt.
- Dashboarden är öppnad i webbläsaren.
- En giltig utomhustemperatur finns sparad i API:et.

**Genomförande:**
1. Startade API:et lokalt.
2. Öppnade dashboarden i webbläsaren.
3. Kontrollerade kortet för Outdoor Temperature.
4. Jämförde det visade värdet med mätningen från API:et.

**Förväntat resultat:** Dashboarden hämtar den senaste mätningen och visar temperatur, enhet, tidsstämpel och status.

**Faktiskt resultat:** Dashboarden visade `3.5 °C`, tidsstämpeln `2026-12-18 01:02:23` och statusen `Data received`.

**Status:** GODKÄNT

## Sammanfattning
Samtliga fem testfall genomfördes manuellt och godkändes.

Testerna visar att OutdoorTemperature-modulen:
- Accepterar och sparar giltiga temperaturvärden.
- Avvisar ogiltiga enheter.
- Kan returnera den senaste sparade mätningen.
- Tar emot riktiga mätvärden via ClimateRelay.
- Visar aktuell utomhustemperatur i dashboarden.

Integrationen från MQTT via ClimateRelay till API och vidare till dashboarden har verifierats.