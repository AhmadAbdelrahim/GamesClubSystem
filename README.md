# Games Club System
A Windows desktop app for running a gaming club: members, device sessions, rentals, waiting queue and reports, with a server/client setup for the club's stations.
Built with C# (.NET 8), Windows Forms and the SunnyUI control library. Data is stored locally in SQLite.

## Origin
This started from a project in the ProgrammingAdvices roadmap. I then extended it and grew it well beyond the course version. The features below describe what the app does today.

## Features
- Member management: add members, view member details
- Rent dialog and session handling per station
- Waiting queue for busy stations
- Station client that connects to the main server over the local network
- Dashboard and reports, with Excel export
- Print preview and generic printing
- Login, user management, password reset and lock screen
- First-run setup screen
- Backup manager and logging
- Parameterized SQL queries and a database security validator
- Theme colors and a screen navigator for consistent UI

## Tech stack
| Area | Choice |
| --- | --- |
| Language | C# (.NET 8) |
| UI | Windows Forms + SunnyUI |
| Database | SQLite (System.Data.SQLite) |
| Networking | TCP server and client classes |
| IDE | Visual Studio |

## Project structure
```
GamesClub/
  Classes/   database helper, network server and client, backup, logger, Excel export, printing
  Forms/     all screens (dashboard, members, rent, reports, users, station client, ...)
  Helpers/   navigator, screen types, theme colors
```

## Getting started
1. Install the .NET 8 SDK and Visual Studio 2022 or later.
2. Clone the repo.
3. Open `GamesClub.slnx` in Visual Studio.
4. Restore NuGet packages and build.
5. Run the app. The first-run setup screen creates the initial configuration.

## Status
Work in progress. The core features above are working, and I'm continuing to develop it, including a possible move from SQLite to SQL Server.

## Author
Ahmad AbdulRahim
