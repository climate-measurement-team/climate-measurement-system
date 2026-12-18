function updateMeasurement(valueElementId, timestampElementId, statusElementId, value, timestamp) {
    const valueElement = document.getElementById(valueElementId);
    const timestampElement = document.getElementById(timestampElementId);
    const statusElement = document.getElementById(statusElementId);

    valueElement.textContent = value;
    timestampElement.textContent = timestamp;
    statusElement.textContent = "Data received";
}

// Temporary test data


updateMeasurement(
    "outdoor-temperature-value",
    "outdoor-temperature-timestamp",
    "outdoor-temperature-status",
    4.2,
    "2026-12-17 14:15"
);

async function fetchIndoorHumidity() {
    const apiUrl = "https://musical-guacamole-jrgjxx6494wj2jq66-5276.app.github.dev/api/measurements/indoor/humidity/latest";

    try {
        const response = await fetch(apiUrl);

        if (!response.ok) {
            throw new Error(`HTTP error: ${response.status}`);
        }

        const measurement = await response.json();

        const formattedTimestamp = new Date(measurement.timestamp)
            .toLocaleString("sv-SE");

        updateMeasurement(
            "indoor-humidity-value",
            "indoor-humidity-timestamp",
            "indoor-humidity-status",
            measurement.value,
            formattedTimestamp
        );

    } catch (error) {
        console.error("Could not fetch indoor humidity:", error);

        document.getElementById("indoor-humidity-status").textContent =
            "Error fetching data";
    }
}

fetchIndoorHumidity();
// Update indoor humidity every minute
setInterval(fetchIndoorHumidity, 60_000);

const INDOOR_TEMPERATURE_URL =
    "http://localhost:5276/api/measurements/inside/temperature/latest";

async function fetchIndoorTemperature() {
    const valueEl = document.getElementById("indoor-temperature-value");
    const timestampEl = document.getElementById("indoor-temperature-timestamp");
    const statusEl = document.getElementById("indoor-temperature-status");

    try {
        const response = await fetch(INDOOR_TEMPERATURE_URL);

        if (response.status === 404) {
            // The API works, but no measurement has arrived yet
            valueEl.textContent = "--";
            timestampEl.textContent = "No measurement yet";
            statusEl.textContent = "Waiting for data";
            return;
        }

        if (!response.ok) {
            throw new Error(`HTTP error: ${response.status}`);
        }

        const measurement = await response.json();

        valueEl.textContent = measurement.value;
        timestampEl.textContent =
            new Date(measurement.timestamp).toLocaleString("sv-SE");
        statusEl.textContent = "Data received";
    } catch (error) {
        console.error("Could not fetch indoor temperature:", error);

        // Don't keep showing an old value as if it were current
        valueEl.textContent = "--";
        timestampEl.textContent = "No data available";
        statusEl.textContent = "Could not reach the API";
    }
}

fetchIndoorTemperature();
// Update every minute (same as the humidity card)
setInterval(fetchIndoorTemperature, 60_000);