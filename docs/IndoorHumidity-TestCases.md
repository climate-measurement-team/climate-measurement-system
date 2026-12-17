# Testfallsbeskrivningar – IndoorHumidity

## TC-HUM-01 – Registrera och hämta giltig luftfuktighetsmätning

### Syfte

Kontrollera att API:et accepterar en giltig luftfuktighetsmätning, sparar den i repositoryt och kan returnera den vid ett GET-anrop med korrekt mätvärde, enhet och tidsstämpel.

### Förutsättningar

- API:et är igång.
- Repositoryt är tomt, eller så vet vi vilken mätning som senast registrerades.

### Testdata

```json
{
  "deviceId": "humidity-indoor-01",
  "value": 45.5,
  "unit": "%",
  "timestamp": "2026-12-15T10:00:00+01:00"
}
```

### Genomförandesteg

1. Skicka ett POST-anrop till `/api/measurements/indoor/humidity` med testdatan.
2. Kontrollera att API:et returnerar HTTP-statuskoden `201 Created` och att svaret innehåller den registrerade mätningen.
3. Skicka ett GET-anrop till `/api/measurements/indoor/humidity/latest`.
4. Kontrollera att API:et returnerar HTTP-statuskoden `200 OK`.
5. Kontrollera att den hämtade mätningen innehåller korrekt DeviceId, Value, Unit och Timestamp.

### Förväntat resultat

- POST returnerar HTTP `201 Created`.
- Mätningen godkänns av valideringen och sparas i repositoryt.
- GET returnerar HTTP `200 OK`.
- Den hämtade mätningen innehåller:

| Fält | Förväntat värde |
|---|---|
| DeviceId | `humidity-indoor-01` |
| Value | `45.5` |
| Unit | `%` |
| Timestamp | `2026-12-15T10:00:00+01:00` |

### Faktiskt resultat

- POST returnerade HTTP `201 Created`.
- Mätningen accepterades och sparades.
- GET returnerade HTTP `200 OK`.
- API:et returnerade samma DeviceId, värde (45.5), enhet (%) och tidsstämpel som skickades i POST-anropet.

**Status: Godkänd**

---

## TC-HUM-02 – Avvisa ogiltig luftfuktighetsmätning

### Syfte

Kontrollera att API:et avvisar en ogiltig luftfuktighetsmätning och att den ogiltiga mätningen inte förändrar den senast giltiga mätningen i repositoryt.

### Förutsättningar

- API:et är igång.
- En giltig luftfuktighetsmätning har tidigare registrerats och sparats i repositoryt.
- Den senast registrerade giltiga mätningen har värdet 45.5 %.

### Testdata

```json
{
  "deviceId": "humidity-indoor-01",
  "value": 150,
  "unit": "%",
  "timestamp": "2026-12-15T10:05:00+01:00"
}
```

### Genomförandesteg

1. Skicka ett POST-anrop till `/api/measurements/indoor/humidity` med testdatan.
2. Kontrollera HTTP-statuskoden och felmeddelandet.
3. Skicka ett GET-anrop till `/api/measurements/indoor/humidity/latest`.
4. Kontrollera HTTP-statuskoden och att den returnerade mätningen fortfarande innehåller den tidigare giltiga mätningen.

### Förväntat resultat

- POST returnerar HTTP `400 Bad Request`.
- API:et returnerar felmeddelandet `Humidity value invalid`.
- Den ogiltiga mätningen sparas inte i repositoryt.
- GET returnerar HTTP `200 OK`.
- Den senast giltiga mätningen är fortfarande oförändrad:

| Fält | Förväntat värde |
|---|---|
| DeviceId | `humidity-indoor-01` |
| Value | `45.5` |
| Unit | `%` |
| Timestamp | `2026-12-15T10:00:00+01:00` |

### Faktiskt resultat

- POST returnerade HTTP `400 Bad Request` med felmeddelandet `Humidity value invalid`.
- GET returnerade HTTP `200 OK`.
- Den tidigare giltiga mätningen med värdet 45.5 %, enheten % och korrekt tidsstämpel fanns fortfarande kvar i repositoryt.

**Status: Godkänd**