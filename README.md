# Solar System Console Application – TenForce Exercise

## Overview

A C# console application that retrieves Solar System data from the Solar System OpenData API and generates four reports:

- All planets and their moons.
- All moons and their mass.
- Planets with moons and their average moon temperature (K).
- Planets with moons and their average moon gravity (m/s²).

The reports are displayed in the console and written to a text file.

## Prerequisites

- .NET SDK compatible with the project's .NET 5 target framework.
- .NET 5 runtime (the original project targets .NET 5, which is no longer supported).
- Internet connection and a valid Solar System API key.

## Setup and execution

### 1. Clone the repository

Clone this repository using its GitHub URL and navigate to the directory containing the console application's `.csproj` file.

### 2. Generate an API key

Visit [Solar System API – Generate API Key](https://api.le-systeme-solaire.net/generatekey.html), enter your email address and complete the captcha to obtain a free API key.

### 3. Configure the environment variable

In Windows PowerShell, run:

```powershell
$env:SOLAR_SYSTEM_API_KEY = "YOUR_API_KEY"
```

This sets the key for the current terminal session. To persist it for your Windows user account, optionally run:

```powershell
[Environment]::SetEnvironmentVariable("SOLAR_SYSTEM_API_KEY", "YOUR_API_KEY", "User")
```

Restart Visual Studio or open a new terminal after setting the persistent variable.

On Linux or macOS:

```bash
export SOLAR_SYSTEM_API_KEY="YOUR_API_KEY"
```

The application reads this environment variable and sends the key in the `Authorization: Bearer` HTTP header. No API key is hardcoded or required in the repository.

### 4. Build and run

From the directory containing the console project's `.csproj` file:

```bash
dotnet restore
dotnet build
dotnet run
```

Alternatively, open the solution in Visual Studio and run the console project.

## Sample output

The following is an illustrative output template. Actual values and planet identifiers depend on the API response.

```text
Loading planet data from the API...
Loading moon details...

Average Moon Temperature
--------------------+-----------------------------------
Planet Id           |Average Moon Temperature (K)
--------------------+-----------------------------------
terre               |N/A
mars                |N/A
jupiter             |N/A
--------------------+-----------------------------------

Average Moon Gravity
--------------------+-----------------------------------
Planet Id           |Average Moon Gravity (m/s²)
--------------------+-----------------------------------
terre               |1.6200
mars                |0.0044
--------------------+-----------------------------------

All Moons and Their Mass
Moon Id             |Mass Value       |Mass Exponent
...

All Planets and Their Moons
Planet Id           |Moon Count
...

Report generated successfully.
```

The generated report is saved in the following directory relative to the console project when run using the standard build layout:

```text
Domain/FileOutPut/SolarSystemReport.txt
```

The report directory is created automatically if it does not exist. The report is overwritten on each run.

## Implementation decisions

- **API authentication:** Updated the HTTP client configuration to read the API key from an environment variable and include the required Bearer token on every request.
- **Domain model:** Extended the moon DTO and domain object with nullable temperature and gravity properties. The Planet domain object calculates averages using available moon values, keeping calculation logic separate from presentation logic.
- **Temperature and gravity:** The written exercise specifies temperature, while the supplied code contains a gravity placeholder. Both are implemented as separate reports. Zero or missing values are treated as unavailable based on the observed API data; averages exclude unavailable values and display `N/A` when no valid measurements exist.
- **Performance:** Moon details are retrieved using `Parallel.ForEach` with a maximum degree of parallelism of 10, reducing sequential network waiting time. A `ConcurrentBag` ensures thread-safe collection updates. The concurrency limit is a chosen trade-off, not a verified API rate limit.
- **Output:** A custom `DualOutputWriter` writes the existing formatted console output to both the screen and a text file without additional API requests for file output.
- **Error handling:** HTTP response checks, exception handling, logging and progress messages help users understand execution and identify failures.

## Testing and limitations

The application was manually tested during development, including console and file output.

Individual failed moon requests may result in incomplete averages. The application also retrieves planet data separately for multiple reports. Bulk retrieval, caching and asynchronous HTTP operations are possible future improvements.

## API reference

- [Solar System OpenData API](https://api.le-systeme-solaire.net/en/)
- [Swagger documentation](https://api.le-systeme-solaire.net/swagger/)
