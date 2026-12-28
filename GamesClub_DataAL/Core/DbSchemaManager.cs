using GamesClubShared.Logging;
using System;
using System.Data.SQLite;
using GamesClub_DataAL.Repositories;

namespace GamesClub_DataAL.Core
{
    /// <summary>
    /// مسؤول عن تهيئة هيكل قاعدة البيانات (الجداول، الفهارس، الـ Views).
    /// يتم استدعاؤه مرة واحدة عند أول تشغيل للتطبيق.
    /// </summary>
    public static class DbSchemaManager
    {
        /// <summary>
        /// ينشئ جميع الجداول، الفهارس، والـ Views.
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                // ─── 1. تهيئة الجداول ───
                CreateTables();

                // ─── 2. تهيئة الـ Views ───
                CreateViews();

                Logger.Log("✅ Database schema initialized successfully.");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Database schema initialization failed: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// ينشئ جميع الجداول والفهارس باستخدام دوال Init من كل كلاس DA.
        /// </summary>
        private static void CreateTables()
        {
            try
            {               
                // الجداول الأساسية أولًا
                new GAMETYPES_DA().InitGameTypesDatabase();
                new GameTables_DA().InitGameTablesDatabase();
                new PLAYERS_DA().InitPlayersDatabase();
                new USERS_DA().InitUsersDatabase();

                // الجداول المعتمدة على الجداول الأساسية
                new SESSIONS_DA().InitSessionsDatabase();
                new Payments_DA().InitPaymentsDatabase();
                new WaitingQueue_DA().InitWaitingQueueDatabase();
                new PlayerStatistics_DA().InitPlayerStatisticsDatabase();
                new PlayerHistory_DA().InitPlayerHistoryDatabase();

                // جداول الملخصات والتدقيق
                new DailySummary_DA().InitDailySummaryDatabase();
                new MonthlySummary_DA().InitMonthlySummaryDatabase();
                new AuditLog_DA().InitAuditLogDatabase();

                Logger.Log("✅ All tables created successfully.");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Error creating tables: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// ينشئ الـ Views باستخدام اتصال من DbUtilities، مع try-catch حول كل View.
        /// </summary>
        private static void CreateViews()
        {
            using var conn = DbUtilities.OpenConnectionPublic();
            using var cmd = new SQLiteCommand(conn);

            // ─── View 1: آخر الجلسات ───
            try
            {
                cmd.CommandText = @"
                    CREATE VIEW IF NOT EXISTS vw_LatestSessions AS
                    SELECT
                        s.Id,
                        gt.Name AS GameType,
                        gt.Icon,
                        t.TableName,
                        s.PlayerName,
                        p.PlayerId AS PlayerId,
                        s.SessionStartTime,
                        s.SessionEndTime,
                        s.DurationSeconds,
                        s.HourlyRate,
                        s.TotalFees,
                        s.DiscountAmount,
                        s.NetAmount,
                        s.PaymentStatus,
                        s.PaymentMethod
                    FROM Sessions s
                    INNER JOIN GameTables t ON s.GameTableId = t.Id
                    INNER JOIN GameTypes gt ON t.GameTypeId = gt.Id
                    LEFT JOIN Players p ON s.PlayerId = p.PlayerId
                    ORDER BY s.SessionStartTime DESC;";
                cmd.ExecuteNonQuery();
                Logger.Log("✅ View vw_LatestSessions created successfully.");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Failed to create vw_LatestSessions: {ex.Message}");
            }

            // ─── View 2: الإيرادات حسب نوع اللعبة ───
            try
            {
                cmd.CommandText = @"
                    CREATE VIEW IF NOT EXISTS vw_RevenueByGameType AS
                    SELECT
                        gt.Id AS GameTypeId,
                        gt.Name AS GameType,
                        COUNT(s.Id) AS SessionCount,
                        SUM(s.NetAmount) AS TotalRevenue,
                        SUM(s.DiscountAmount) AS TotalDiscount,
                        AVG(s.NetAmount) AS AverageSessionFee,
                        MAX(s.SessionStartTime) AS LastSessionTime
                    FROM GameTypes gt
                    LEFT JOIN GameTables t ON gt.Id = t.GameTypeId
                    LEFT JOIN Sessions s ON t.Id = s.GameTableId
                        AND DATE(s.SessionStartTime) = DATE('now', 'localtime')
                        AND s.IsCancelled = 0
                    GROUP BY gt.Id, gt.Name
                    ORDER BY TotalRevenue DESC;";
                cmd.ExecuteNonQuery();
                Logger.Log("✅ View vw_RevenueByGameType created successfully.");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Failed to create vw_RevenueByGameType: {ex.Message}");
            }

            // ─── View 3: أداء اللاعبين ───
            try
            {
                cmd.CommandText = @"
                    CREATE VIEW IF NOT EXISTS vw_PlayerPerformance AS
                    SELECT
                        p.PlayerId AS PlayerId,
                        p.PlayerName,
                        p.TotalSessions,
                        p.TotalSpent,
                        ROUND(p.TotalSpent / NULLIF(p.TotalSessions, 0), 2) AS AverageSessionFee,
                        p.LastSessionDate AS LastVisitDate,
                        COUNT(s.Id) AS TotalVisits,
                        COUNT(CASE WHEN s.IsCancelled = 0 THEN 1 END) AS CompletedSessions,
                        COUNT(CASE WHEN s.IsCancelled = 1 THEN 1 END) AS CancelledSessions
                    FROM Players p
                    LEFT JOIN Sessions s ON p.PlayerId = s.PlayerId
                    GROUP BY p.PlayerId
                    ORDER BY p.TotalSpent DESC;";
                cmd.ExecuteNonQuery();
                Logger.Log("✅ View vw_PlayerPerformance created successfully.");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Failed to create vw_PlayerPerformance: {ex.Message}");
            }

            // ─── View 4: حالة الطاولات ───
            try
            {
                cmd.CommandText = @"
                    CREATE VIEW IF NOT EXISTS vw_TableStatus AS
                    SELECT
                        t.Id AS TableId,
                        t.TableName,
                        gt.Name AS GameType,
                        t.IsAvailable,
                        t.HourlyRate,
                        COUNT(s.Id) AS SessionsToday,
                        SUM(s.NetAmount) AS RevenueToday,
                        MAX(s.SessionStartTime) AS LastSessionTime,
                        CASE
                            WHEN EXISTS (
                                SELECT 1 FROM Sessions s2
                                WHERE s2.GameTableId = t.Id
                                  AND s2.SessionEndTime IS NULL
                                  AND s2.IsCancelled = 0
                            ) THEN 1
                            ELSE 0
                        END AS IsActive
                    FROM GameTables t
                    INNER JOIN GameTypes gt ON t.GameTypeId = gt.Id
                    LEFT JOIN Sessions s ON t.Id = s.GameTableId
                        AND DATE(s.SessionStartTime) = DATE('now', 'localtime')
                        AND s.IsCancelled = 0
                    GROUP BY t.Id
                    ORDER BY t.TableName;";
                cmd.ExecuteNonQuery();
                Logger.Log("✅ View vw_TableStatus created successfully.");
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Failed to create vw_TableStatus: {ex.Message}");
            }
        }
    }
}