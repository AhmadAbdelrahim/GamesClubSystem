# Games Club System
A Windows desktop app for running a gaming club: members, device sessions, rentals, waiting queue and reports, with a server/client setup for the club's stations.
Built with C# and Windows Forms. Data is stored locally in SQLite.

## Why this project exists
I built it for a real games club use case, as my own project after finishing the ProgrammingAdvices C# and database roadmap. It is the project where I put the layered-design habits I learned into something I actually use.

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
| Language | C# |
| UI | Windows Forms (.NET Framework) |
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
1. Clone the repo.
2. Open `GamesClub.slnx` in a recent Visual Studio.
3. Restore NuGet packages and build.
4. Run the app. The first-run setup screen creates the initial configuration.

## Status
Active personal project. Features and screens are still changing.

## Author
Ahmad AbdulRahim. Graphic designer learning software development.
