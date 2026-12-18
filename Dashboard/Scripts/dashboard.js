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
    "indoor-temperature-value",
    "indoor-temperature-timestamp",
    "indoor-temperature-status",
    21.5,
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

// Fetch latest outdoor temperature from API
async function fetchOutdoorTemperature() {
    const apiUrl = "http://localhost:5276/api/measurements/outside/temperature/latest";

    try {
        const response = await fetch(apiUrl);

        if (response.status === 404) {
            document.getElementById("outdoor-temperature-status").textContent =
                "No measurement yet";
            return;
        }

        if (!response.ok) {
            throw new Error(`HTTP error: ${response.status}`);
        }

        const measurement = await response.json();

        const formattedTimestamp = new Date(measurement.timestamp)
            .toLocaleString("sv-SE");

        updateMeasurement(
            "outdoor-temperature-value",
            "outdoor-temperature-timestamp",
            "outdoor-temperature-status",
            measurement.value,
            formattedTimestamp
        );

    } catch (error) {
        console.error("Could not fetch outdoor temperature:", error);

        document.getElementById("outdoor-temperature-status").textContent =
            "Error fetching data";
    }
}

// Fetch outdoor temperature immediately and update every minute
fetchOutdoorTemperature();
setInterval(fetchOutdoorTemperature, 60_000);