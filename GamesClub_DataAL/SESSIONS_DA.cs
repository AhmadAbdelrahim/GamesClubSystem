
using System;
using System.Diagnostics;
using System.Threading;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using System.Collections.Generic;
using GamesClubShared;

namespace GamesClub_DataAL
{
    public sealed class SESSIONS_DA : DbUtilities
    {
        public void InitSessionsDatabase()
        {
            using var conn = OpenConnection();
            // جدول واحد بكل الأعمدة الضرورية + فهرس للبحث السريع
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS Sessions(
                                    SessionId           INTEGER PRIMARY KEY AUTOINCREMENT,
                                    GameTableId         INTEGER NOT NULL, --FK to GameTables.Id
                                    PlayerId            INTEGER,  --FK to Players.Id(NULL for walk -in)
                                    PlayerName          TEXT    NOT NULL,  --Name(cached or walk -in name)
                                    SessionStartTime    TEXT    NOT NULL,  --ISO 8601 timestamp
                                    SessionEndTime      TEXT,              --ISO 8601 timestamp(NULL if still running)
                                    DurationSeconds     INTEGER DEFAULT 0,
                                    HourlyRate          REAL    NOT NULL,  --Cached rate
                                    TotalFees           REAL    NOT NULL DEFAULT 0.0,
                                    DiscountAmount      REAL    DEFAULT 0.0,
                                    NetAmount           REAL    NOT NULL DEFAULT 0.0,  --TotalFees - DiscountAmount
                                    PaymentStatus       TEXT    DEFAULT 'Pending',  --'Pending', 'Paid', 'Partially Paid', 'Cancelled'
                                    PaymentMethod       TEXT,  --'Cash', 'Card', 'Digital'
                                    Notes               TEXT,
                                    IsCancelled         INTEGER DEFAULT 0,
                                    CanceledAt          TEXT,
                                    CanceledByUserId    INTEGER, --FK to Users.Id
                                    CancellationReason  TEXT,
                                    CreatedAt           TEXT    NOT NULL DEFAULT(strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
                                    UpdatedAt           TEXT    NOT NULL DEFAULT(strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),

                                    FOREIGN KEY(GameTableId) REFERENCES GameTables(Id),
                                    FOREIGN KEY(PlayerId) REFERENCES Players(Id),
                                    FOREIGN KEY(CanceledByUserId) REFERENCES Users(Id)
                                );
                                CREATE INDEX idx_sessions_table ON Sessions(GameTableId);
                                CREATE INDEX idx_sessions_player ON Sessions(PlayerId);
                                CREATE INDEX idx_sessions_date ON Sessions(SessionStartTime);
                                CREATE INDEX idx_sessions_status ON Sessions(PaymentStatus);
                                CREATE INDEX idx_sessions_cancelled ON Sessions(IsCancelled);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ Database initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Database initialization failed: {ex.Message}");
                throw;
            }
        }

        // ══════════════════════════════════════
        // CRUD Operations
        // ══════════════════════════════════════
        /// <summary>
        /// حفظ جلسة جديدة — محمي من SQL Injection
        /// </summary>
        public bool SaveSession(SessionCompletedEventArgs e)
        {
            if (!ValidateSessionData(e))
                return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO Sessions
                                        (TableName, PlayerName, Duration, TotalSeconds, HourlyRate, TotalFees, GameType, SessionDate)
                                    VALUES
                                        (@table, @player, @duration, @seconds, @rate, @fees, @gameType, @SessionDate)";

                using var cmd = new SQLiteCommand(sql, conn);
                BindSessionParameters(cmd, e);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SQLiteException ex)
            {
                // سجّل الخطأ بدلاً من إخفائه               
                clsLogger.Log($"❌ Database error while saving session: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// حفظ جلسة جديدة (غير متزامن) ⭐ الأفضل للتطبيقات الحديثة
        /// </summary>
        public async Task<bool> SaveSessionAsync(SessionCompletedEventArgs e)
        {
            if (!ValidateSessionData(e))
                return false;

            using var conn = await OpenConnectionAsync();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
            INSERT INTO Sessions (TableName, PlayerName, Duration, TotalSeconds, HourlyRate, TotalFees, GameType, SessionDate)
            VALUES (@table, @player, @duration, @seconds, @rate, @fees, @gameType, @SessionDate)";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                BindSessionParameters(cmd, e);

                await cmd.ExecuteNonQueryAsync();
                transaction.Commit();

                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error saving session: {ex.Message}");
                return false;
            }
        }

        // ✅ دالة مساعدة للتحقق من بيانات الجلسة
        //private static bool ValidateSessionData(SessionCompletedEventArgs e)
        //{
        //    return e != null && !string.IsNullOrWhiteSpace(e.TableTitle) && !string.IsNullOrWhiteSpace(e.TablePlayer);
        //}

        private static bool ValidateSessionData(SessionCompletedEventArgs e)
        {
            if (e == null) return false;
            if (string.IsNullOrWhiteSpace(e.TableTitle)) return false;
            if (string.IsNullOrWhiteSpace(e.TablePlayer)) return false;
            if (e.RatePerHour <= 0) return false;
            if (e.TotalFees < 0) return false;
            if (e.TimeInSecond <= 0) return false;
            //if (!ValidGameTypes.Contains(e.GameType)) return false;

            return true;
        }

        // ✅ دالة مساعدة لربط المعاملات
        private static void BindSessionParameters(SQLiteCommand cmd, SessionCompletedEventArgs e)
        {
            // ✅ Parameterized Query — آمن 100%
            cmd.Parameters.AddWithValue("@table", e.TableTitle.Trim());
            cmd.Parameters.AddWithValue("@player", e.TablePlayer.Trim());
            cmd.Parameters.AddWithValue("@duration", e.TimeText);
            cmd.Parameters.AddWithValue("@seconds", e.TimeInSecond);
            cmd.Parameters.AddWithValue("@rate", (decimal)e.RatePerHour);
            cmd.Parameters.AddWithValue("@fees", (decimal)e.TotalFees);
            cmd.Parameters.AddWithValue("@gameType", e.GameType);
            cmd.Parameters.AddWithValue("@SessionDate", e.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        /// <summary>
        /// جلب آخر N جلسة (متزامن)
        /// </summary>
        public DataTable GetRecentSessions(int count = 100)
        {
            count = ClampCount(count);

            try
            {
                using var conn = OpenConnection();

                const string sql = @"
                                    SELECT  TableName   AS 'الجهاز',
                                            PlayerName  AS 'اللاعب',
                                            Duration    AS 'المدة',
                                            HourlyRate  AS 'السعر/ساعة',
                                            TotalFees   AS 'الإجمالي',
                                            SessionDate AS 'التاريخ'
                                    FROM    Sessions
                                    ORDER BY Id DESC
                                    LIMIT   @count";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error fetching recent sessions: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب آخر N جلسة (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetRecentSessionsAsync(int count = 100)
        {
            count = ClampCount(count);

            try
            {
                using var conn = await OpenConnectionAsync();  // ✅ استخدام آمن

                const string sql = @"
                                    SELECT  TableName   AS 'الجهاز',
                                            PlayerName  AS 'اللاعب',
                                            Duration    AS 'المدة',
                                            HourlyRate  AS 'السعر/ساعة',
                                            TotalFees   AS 'الإجمالي',
                                            SessionDate AS 'التاريخ'
                                    FROM    Sessions
                                    ORDER BY Id DESC
                                    LIMIT   @count";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error fetching sessions: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب الجلسات حسب نوع اللعبة - متزامن — محمي من SQL Injection
        /// </summary>
        public DataTable GetSessionsByGameType(string gameType)
        {
            if (string.IsNullOrWhiteSpace(gameType))
                return new DataTable();

            try
            {
                using var conn = OpenConnection();

                const string sql = @"
                    SELECT  TableName AS 'الجهاز', 
                            PlayerName AS 'اللاعب',
                            Duration AS 'المدة', 
                            TotalFees AS 'الرسوم',
                            SessionDate AS 'التاريخ'
                    FROM    Sessions
                    WHERE   GameType = @type
                    ORDER BY Id DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@type", gameType.Trim());

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error fetching sessions by game type: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب الجلسات حسب نوع اللعبة (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetSessionsByGameTypeAsync(string gameType)
        {
            if (string.IsNullOrWhiteSpace(gameType))
                return new DataTable();

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    SELECT  TableName AS 'الجهاز',
                            PlayerName AS 'اللاعب',
                            Duration AS 'المدة',
                            TotalFees AS 'الرسوم',
                            SessionDate AS 'التاريخ'
                    FROM    Sessions
                    WHERE   GameType = @type
                    ORDER BY Id DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@type", gameType.Trim());

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error fetching sessions by game type: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب الجلسات في نطاق تاريخي - متزامن — محمي من SQL Injection
        /// </summary>
        public DataTable GetSessionsByDateRange(DateTime from, DateTime to)
        {
            NormalizeDateRange(ref from, ref to);

            try
            {
                using var conn = OpenConnection();

                const string sql = @"
                                    SELECT  TableName   AS 'الجهاز',
                                            PlayerName  AS 'اللاعب',
                                            Duration    AS 'المدة',
                                            HourlyRate  AS 'السعر',
                                            TotalFees   AS 'الإجمالي',
                                            SessionDate AS 'التاريخ'
                                    FROM    Sessions
                                    WHERE   DATE(SessionDate) BETWEEN DATE(@from) AND DATE(@to)
                                    ORDER BY SessionDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error fetching sessions by date range: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// جلب الجلسات في نطاق تاريخي (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetSessionsByDateRangeAsync(DateTime from, DateTime to)
        {
            NormalizeDateRange(ref from, ref to);

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT  TableName   AS 'الجهاز',
                                            PlayerName  AS 'اللاعب',
                                            Duration    AS 'المدة',
                                            HourlyRate  AS 'السعر',
                                            TotalFees   AS 'الإجمالي',
                                            SessionDate AS 'التاريخ'
                                    FROM    Sessions
                                    WHERE   DATE(SessionDate) BETWEEN DATE(@from) AND DATE(@to)
                                    ORDER BY SessionDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);

                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error fetching sessions by date range: {ex.Message}");
                return new DataTable();
            }
        }

        // ✅ دالة مساعدة لتوحيد نطاق التواريخ
        private static void NormalizeDateRange(ref DateTime from, ref DateTime to)
        {
            if (from > to)
            {
                var temp = from;
                from = to;
                to = temp;
            }
        }

        // ✅ دالة مساعدة لضبط حد العدد
        private static int ClampCount(int count)
        {
            return count <= 0 || count > 10000 ? 100 : count;
        }

        /// <summary>
        /// عدد الجلسات الكلي (متزامن)
        /// </summary>
        public int GetSessionsCount()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM Sessions";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error counting sessions: {ex.Message}");
                return 0;
            }
        }
        /// <summary>
        /// عدد الجلسات الكلي (غير متزامن) ⭐
        /// </summary>
        public async Task<int> GetSessionsCountAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "SELECT COUNT(*) FROM Sessions";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error counting sessions: {ex.Message}");
                return 0;
            }
        }
        /// <summary>
        /// حذف جميع الجلسات (متزامن)
        /// ⚠️ عملية حساسة — استخدم بحذر
        /// </summary>
        public bool DeleteAllSessions()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd = new SQLiteCommand("DELETE FROM Sessions", conn, transaction);
                int rows = cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log($"✅ Deleted {rows} sessions");
                return rows > 0;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error deleting sessions: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// حذف جميع الجلسات (غير متزامن) ⭐
        /// ⚠️ عملية حساسة — استخدم بحذر
        /// </summary>
        public async Task<bool> DeleteAllSessionsAsync()
        {
            using var conn = await OpenConnectionAsync();
            using var transaction = conn.BeginTransaction();

            try
            {
                using var cmd = new SQLiteCommand("DELETE FROM Sessions", conn, transaction);
                int rows = await cmd.ExecuteNonQueryAsync();

                transaction.Commit();
                clsLogger.Log($"✅ Deleted {rows} sessions");
                return rows > 0;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error deleting sessions: {ex.Message}");
                return false;
            }
        }

    }
}
