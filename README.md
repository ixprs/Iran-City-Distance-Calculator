# Iran City Distance Calculator

A Windows Forms desktop application that calculates the approximate straight-line distance between two selected cities in Iran and draws a visual connection between them on a map.

## Features

- Select any two of the 31 cities shown on the map.
- Calculate the great-circle distance between the selected cities.
- Display the distance in kilometers.
- Draw a curved visual connection and markers for the selected cities.
- Keep the completed result visible until a new city pair is selected.

## How it works

The application stores each city's latitude and longitude in `CityDatabase.cs`. Coordinates are converted from degrees to radians by the `NE` class.

`Distance.cs` uses the **Haversine formula** to calculate the great-circle distance between two points on a sphere. The result is an approximate direct distance, not a road or driving distance.

The Windows Forms interface is defined by `Form1.cs` and `Form1.Designer.cs`. The map image is embedded in `Form1.resx`.

## Technologies

- C#
- .NET Framework 4.8
- Windows Forms
- Visual Studio

## Requirements

- Windows
- Visual Studio 2019 or later with the **.NET desktop development** workload
- .NET Framework 4.8 Developer Pack / Targeting Pack

## Run the project

1. Download or clone this repository.
2. Open `MAP.sln` in Visual Studio.
3. If Visual Studio asks to retarget the project, select .NET Framework 4.8.
4. Build the solution using **Build > Build Solution**.
5. Run the application with **F5** or **Debug > Start Debugging**.

## Usage

1. Click a city name on the map to select the starting city.
2. Click another city name to select the destination.
3. The application displays the approximate distance in kilometers and draws a connection between the two cities.
4. Select another city to begin a new pair.

## Project structure

```text
MAP/
├── MAP.sln
├── README.md
├── .gitignore
└── MAP/
    ├── MAP.csproj
    ├── App.config
    ├── City.cs
    ├── CityDatabase.cs
    ├── Distance.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── ICity.cs
    ├── NE.cs
    ├── Program.cs
    └── Properties/
        ├── AssemblyInfo.cs
        ├── Resources.resx
        ├── Resources.Designer.cs
        ├── Settings.settings
        └── Settings.Designer.cs
```

## Notes

- The city coordinates are approximate, so calculated distances are approximate as well.
- The curved line is a visual indicator between the selected cities; it does not represent a real route or road network.
- If the map image or any other asset was obtained from a third party, verify its license and include the required attribution before publishing the repository publicly.


