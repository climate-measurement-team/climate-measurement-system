# Testfall: Inomhustemperatur (IndoorTemperature)

Ansvarig: Vilmer
Modul: IndoorTemperature
Verktyg: manuella anrop i IndoorTemperature.http (Visual Studio) och ClimateRelay

Adresser:
- POST http://localhost:5276/api/measurements/inside/temperature
- GET http://localhost:5276/api/measurements/inside/temperature/latest

---

## TF-IT-01: Giltig mätning

**Syfte:** Verifiera att en giltig mätning accepteras, lagras och kan hämtas med rätt värde, enhet och tidpunkt.

**Förutsättningar:**
- API:et är nystartat med http-profilen, så ingen mätning är sparad.

**Testdata:**
```json
{
  "deviceId": "temp-inside-01",
  "type": "temperature",
  "location": "inside",
  "value": 21.4,
  "unit": "°C",
  "timestamp": "2026-12-11 15:00 +01:00"
}
```

**Genomförande:**
1. Skicka GET /latest.
2. Skicka POST med testdatan.
3. Skicka GET /latest igen.

**Förväntat resultat:**
1. 404 Not Found med meddelandet att ingen mätning finns ännu.
2. 201 Created. Svaret innehåller mätningen.
3. 200 OK med value 21.4, unit "°C" och timestamp 2026-12-11T15:00:00+01:00.

**Faktiskt resultat:** Som förväntat.

**Godkänt:** Ja


### Variant med riktig data via ClimateRelay

**Genomförande:**
1. Starta API:et med http-profilen.
2. Starta relayn: `.\ClimateRelay.exe -type inside-temp -url "http://localhost:5276/api/measurements/inside/temperature"`
3. Skicka GET /latest.

**Förväntat resultat:** Relayn visar "Skickat vidare: HTTP 201". GET /latest returnerar den senaste mätningen med enhet "°C" och tidpunkt med tidszon.

**Faktiskt resultat:** Relayn visade "Skickat vidare: HTTP 201" för deviceId inside-temp-bmp180 (value 24.0, timestamp 2026-12-13T22:56:57+01:00). GET /latest returnerade det senaste värdet som förväntat.

**Godkänt:** Ja


---

## TF-IT-02: Ogiltig mätning

**Syfte:** Verifiera att felaktig indata avvisas med ett begripligt felsvar, inte sparas och inte ändrar den senaste giltiga mätningen.

**Förutsättningar:**
- TF-IT-01 är genomfört, så den senaste mätningen är 21.4 °C kl 15:00.

**Testdata A (negativt värde och fel enhet):**
```json
{ "deviceId": "temp-inside-01", "value": -3.0, "unit": "%", "timestamp": "2026-12-11 15:05 +01:00" }
```

**Testdata B (tomt deviceId och tidpunkt utan tidszon):**
```json
{ "deviceId": "   ", "value": 22.0, "unit": "°C", "timestamp": "2026-12-11 15:05" }
```

**Genomförande:**
1. Skicka POST med testdata A.
2. Skicka POST med testdata B.
3. Skicka GET /latest.

**Förväntat resultat:**
1. 400 Bad Request med fel för "value" (negativ temperatur) och "unit" (måste vara °C).
2. 400 Bad Request med fel för "deviceId" och "timestamp" (tidszon saknas).
3. 200 OK. Senaste mätningen är fortfarande 21.4 °C med tidpunkt 15:00, alltså oförändrad.

**Faktiskt resultat:** Som förväntat.

**Godkänt:** Ja


---

## TF-IT-03: Gränsvärde 0 °C (extra)

**Syfte:** Verifiera att 0 °C accepteras, eftersom endast negativa värden ska avvisas inomhus.

**Förutsättningar:** API:et körs.

**Testdata:**
```json
{ "deviceId": "temp-inside-01", "value": 0, "unit": "°C", "timestamp": "2026-12-11 15:10 +01:00" }
```

**Genomförande:** Skicka POST med testdatan.

**Förväntat resultat:** 201 Created.

**Faktiskt resultat:** Som förväntat.

**Godkänt:** Ja
