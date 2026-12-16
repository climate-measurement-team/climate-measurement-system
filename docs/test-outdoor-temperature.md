# Testdokumentation – OutdoorTemperature

## Syfte
Testerna kontrollerar att OutdoorTemperature-modulen kan ta emot, validera, spara och hämta utomhustemperaturer via REST API.

## Testfall 1 – Giltig temperatur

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

**Förväntat resultat:**  
API:et ska svara med `201 Created` och spara mätningen.

**Faktiskt resultat:**  
`201 Created`. Mätningen sparades och returnerades med korrekt värde, enhet och tidsstämpel.

**Status:** Godkänt.

## Testfall 2 – Ogiltig enhet

**Metod:** POST  
**Endpoint:** `/api/measurements/outside/temperature`

**Testdata:**  
Samma data som i testfall 1, men med `"unit": "F"`.

**Förväntat resultat:**  
API:et ska svara med `400 Bad Request` eftersom endast Celsius (`°C`) accepteras.

**Faktiskt resultat:**  
`400 Bad Request`. API:et returnerade ett valideringsfel och mätningen sparades inte.

**Status:** Godkänt.

## Testfall 3 – Hämta senaste mätningen

**Metod:** GET  
**Endpoint:** `/api/measurements/outside/temperature/latest`

**Förväntat resultat:**  
API:et ska svara med `200 OK` och returnera den senast sparade mätningen.

**Faktiskt resultat:**  
`200 OK`. API:et returnerade den sparade utomhustemperaturen `-2.5 °C`.

**Status:** Godkänt.

## Sammanfattning

Samtliga tre tester genomfördes manuellt med REST Client i Visual Studio Code. Testerna visar att modulen kan ta emot giltiga temperaturvärden, avvisa ogiltiga enheter och hämta den senaste sparade mätningen.
### Test 4 – Integration med ClimateRelay

**Syfte:**  
Verifiera att OutdoorTemperature-modulen kan ta emot riktiga mätvärden från väderstationen via lärarens ClimateRelay-applikation.

**Testförutsättningar:**
- ASP.NET Core API startat lokalt.
- ClimateRelay startad med mätvärdet `outside-temp`.
- Mottagande endpoint: `http://localhost:5276/api/measurements/outside/temperature`.

**Genomförande:**
1. Startade API:et lokalt.
2. Startade ClimateRelay med följande kommando:

   `.\ClimateRelay.exe -type outside-temp -url "http://localhost:5276/api/measurements/outside/temperature"`

3. ClimateRelay hämtade en mätning från MQTT och skickade den vidare till API:et.
4. API:et tog emot och sparade mätningen.
5. Hämtade den senaste mätningen med GET-anropet `/api/measurements/outside/temperature/latest`.

**Resultat:**
- ClimateRelay visade `HTTP 201 Created`.
- GET-anropet returnerade `HTTP 200 OK`.
- Det hämtade mätvärdet var `2.0 °C`.
- Mätningen innehöll deviceId och tidsstämpel.

**Testresultat: GODKÄNT**

Hela dataflödet från MQTT via ClimateRelay till OutdoorTemperature API och vidare till GET-endpointen fungerade.