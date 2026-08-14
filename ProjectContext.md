\# GamesClub - Project Context



\## 🏗️ Architecture

\- 3-Tier Architecture: Presentation (GamesClub) → Business (GamesClub\_BeL) → DataAccess (GamesClub\_DataAL)

\- Shared Layer (GamesClubShared) for DTOs, Interfaces, and Enums.

\- UI does NOT reference DataAL directly; only Business and Shared.



\## 🗄️ Database

\- SQLite currently → future migration to SQL Server planned.

\- Use ADO.NET (no EF Core).

\- All queries must be parameterized.



\## 📁 Project Structure

\- GamesClub (WinForms) → Forms, UserControls, Managers

\- GamesClub\_BeL → Business Logic (BL classes + RoomRepository)

\- GamesClub\_DataAL → Data Access (DA classes + DbUtilities)

\- GamesClubShared → Models, Interfaces, Enums



\## ✅ Completed Layers

\- Users (UserModel, IUserRepository, USERS\_DA, USERS\_BL, UserSession)

\- Players (PlayerModel, IPlayerRepository, PLAYERS\_DA, PLAYERS\_BL)

\- GameTypes (GameTypeModel, IGameTypeRepository, GAMETYPES\_DA, GAMETYPES\_BL)

\- Sessions (SessionModel, ISessionRepository, SESSIONS\_DA, SESSIONS\_BL)

\- Payments (PaymentModel, IPaymentRepository, Payments\_DA, Payments\_BL)

\- DailySummary, MonthlySummary, AuditLog, WaitingQueue

\- RoomRepository \& RoomState (in BeL)

\- Reports Layer (IReportRepository, Reports\_DA, Reports\_BL)

\- ExportServiceB (CSV, Excel, PDF)

\- DatabaseInitializer (DbSchemaManager)



\## 🔗 Key Dependencies

\- StationManager (UI) uses RoomRepository (BeL) and ISessionManager (BeL)

\- RoomRepository uses RoomState and calculates time via Timer.

\- WaitingQueue\_BL uses Reports\_BL for average duration.

\- Payments\_BL uses IPaymentRepository (to be extended with discount methods).



\## 📌 Current Focus

\- Implementing RecordPayment and ApplyDiscount in Payments\_BL.

\- Reviewing and refining the entire architecture.



\## ⚠️ Rules to Remember

\- Do NOT use `const` for dynamically built SQL strings.

\- Use `DbDataReader` in `Map` methods (not `SQLiteDataReader`).

\- All async methods must use `CancellationToken`.

\- Logger must be used for all exceptions.

