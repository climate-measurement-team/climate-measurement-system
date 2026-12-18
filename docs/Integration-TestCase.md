# Integration Test – Climate Measurement Dashboard

**Date:** 2026-12-18  
**Test result:** Passed

## Objective
To verify that all three measurement modules are correctly integrated with the API, climate relay, and dashboard, and that the dashboard displays the latest measurements received by the API.

## Test Environment
- ASP.NET Core Measurement API running in GitHub Codespaces
- Climate relay running in the terminal
- Dashboard accessed through the Codespaces port-forwarded URL
- All three measurement modules enabled:
  - Indoor Temperature
  - Outdoor Temperature
  - Indoor Humidity

## Test Procedure
1. Started the Measurement API.
2. Started the climate relay using the correct POST endpoint URLs.
3. Allowed the relay to receive and forward measurements from all three measurement areas.
4. Opened the dashboard in the browser.
5. Verified that all three measurement cards displayed values, units, timestamps, and the status message "Data received".
6. Confirmed that the displayed measurements were updated when new data was received by the API.

## Expected Result
The dashboard should display the latest available measurement for each measurement area, including the correct value, unit, timestamp, and status. The dashboard should update when new measurements are received.

## Actual Result
All three measurement cards displayed measurement data successfully:

- **Indoor Temperature:** 23 °C
- **Outdoor Temperature:** 4 °C
- **Indoor Humidity:** 29 %

All cards displayed timestamps and the status message "Data received". The displayed values and timestamps were updated as new measurements were received.

## Conclusion
The integration test passed. All three measurement modules were successfully connected to the API and climate relay, and the dashboard correctly displayed the latest available measurements.

This confirms that the three measurement modules work together as expected in the integrated Climate Measurement System.