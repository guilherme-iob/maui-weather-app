# WeatherApp

**English** | [Português (Brasil)](README.pt-br.md)

[![Continuous Integration](https://github.com/guilherme-iob/maui-weather-app/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/guilherme-iob/maui-weather-app/actions/workflows/ci-cd.yml)
![C#](https://img.shields.io/badge/C%23-512BD4)
![.NET 11](https://img.shields.io/badge/.NET-11.0-512BD4)
![.NET MAUI](https://img.shields.io/badge/.NET-MAUI-512BD4)
![xUnit](https://img.shields.io/badge/Tests-xUnit-25A162)

## Overview

WeatherApp is a cross-platform application built with C# and .NET MAUI for viewing current weather conditions in multiple cities. It integrates the OpenWeather API for weather data and the Open-Meteo Geocoding API for city search and autocomplete.

The project uses the Model-View-ViewModel (MVVM) pattern, separates the MAUI application from its core logic, and includes automated unit tests and a continuous integration pipeline.

## Features

- Search for cities with autocomplete suggestions.
- Identify cities by name, region and country.
- Add and remove cities from the weather list.
- View current weather conditions, temperature in Celsius and weather icons.
- Display the local time for each city.
- Portuguese (Brazil) user interface.

## Screenshots

<p align="center">
  <img src="screenshots/screenshot1.png" alt="Weather list" width="220" height="450"/>
  <img src="screenshots/screenshot2.png" alt="City search and autocomplete" width="220" height="450"/>
  <img src="screenshots/screenshot3.png" alt="Application splash screen" width="220" height="450"/>
</p>

## Technologies

| Technology | Purpose |
| --- | --- |
| C# / .NET 11 | Application development |
| .NET MAUI / XAML | Cross-platform user interface |
| MVVM | Presentation architecture |
| OpenWeather API | Current weather data |
| Open-Meteo Geocoding API | City search and geocoding |
| xUnit | Automated unit testing |
| GitHub Actions | Continuous integration |

## Project Structure

```text
maui-weather-app/
├── .github/
│   └── workflows/
│       └── ci-cd.yml
├── screenshots/
├── src/
│   ├── WeatherApp/
│   └── WeatherApp.Core/
├── tests/
│   └── WeatherApp.Tests/
├── .gitignore
├── global.json
└── WeatherApp.sln
```

- **WeatherApp:** MAUI application containing views, view models, resources, platform-specific code and application configuration.
- **WeatherApp.Core:** Shared library containing models, DTOs, interfaces, helpers and services.
- **WeatherApp.Tests:** xUnit project containing automated tests for helpers and services.

The MAUI project references the Core library, keeping shared logic separate from the user interface.

## Getting Started

### Prerequisites

- .NET 11 SDK (version 11.0.101, as used by CI).
- .NET MAUI Android workload.
- Android SDK and JDK 21.
- An Android emulator or physical Android device.
- An OpenWeather API key.

The project targets Android, iOS, Mac Catalyst and Windows. Android is the platform currently validated by the CI workflow. Android requires API level 24 or later (Android 7.0 or later).

### 1. Clone the Repository

```bash
git clone https://github.com/guilherme-iob/maui-weather-app.git
cd maui-weather-app
```

Install the Android workload if needed:

```bash
dotnet workload install maui-android
```

### 2. Configure the API Key

Obtain an API key from OpenWeather and create the following file:

```text
src/WeatherApp/Resources/Raw/secrets.json
```

Add your key using this format:

```json
{
  "OpenWeatherApiKey": "YOUR_API_KEY"
}
```

This file is excluded from Git. Do not commit your API key. A key bundled into a mobile application should not be treated as a confidential server-side secret.

### 3. Run the Application

Open `WeatherApp.sln` in Visual Studio with the .NET MAUI development tools installed. Select the WeatherApp Android target, choose an emulator or connected device, and run the application.

Alternatively, to build the Android project from the command line with the Android dependencies configured:

```bash
dotnet build src/WeatherApp/WeatherApp.csproj -f net11.0-android -c Release -p:BuildAndroidOnly=true
```

## Running Tests

Run the unit tests from the repository root:

```bash
dotnet test tests/WeatherApp.Tests/WeatherApp.Tests.csproj --configuration Release
```

## Continuous Integration

The [GitHub Actions workflow](.github/workflows/ci-cd.yml) runs on pushes to the `master` branch, pull requests targeting `master`, and manual dispatch.

1. **Unit Tests (Ubuntu):** Restores dependencies and runs the unit tests in Release configuration.
2. **Android Build (Windows):** Runs only after the tests pass. Sets up .NET 11 and JDK 21, installs the MAUI Android workload and Android dependencies, and builds the Android application in Release configuration.
3. **Artifact Upload:** Uploads the generated APK as `WeatherApp-Android-CI`, available for 7 days in the workflow run.

The workflow validates the build and tests without requiring an OpenWeather API key. The APK is a CI artifact, not a production release configured with a private signing key.
