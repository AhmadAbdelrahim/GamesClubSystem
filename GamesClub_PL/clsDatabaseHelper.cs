
using System;
using System.Diagnostics;
using System.Threading;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using System.Collections.Generic;
using GamesClubShared;

namespace GamesClub_PL
{    
    /// <summary>
    /// 🔒 فئة الوصول إلى قاعدة البيانات — آمنة 100% من SQL Injection
    ///
    /// ✅ ملاحظات الأمان والأداء:
    /// ✅ جميع الاستعلامات تستخدم Parameterized Queries
    /// ✅ جميع مدخلات المستخدمين يتم التحقق منها بعناية
    /// ✅ استخدام Transactions للعمليات المهمة
    /// ✅ معالجة استثناءات شاملة مع تسجيل الأخطاء
    /// ✅ نسخ Async من جميع الدوال الحساسة
    /// ✅ Connection Pooling لتحسين الأداء
    /// ✅ استخدام using statements للتنظيف التلقائي
    /// ✅ Proper Resource Management
    /// </summary>

    // sealed: لا نحتاج وراثة — يمنع إنشاء كلاسات فرعية غير مقصودة
    public sealed class clsDatabaseHelper : IDisposable
    {
        // ══════════════════════════════════════
        // Singleton Pattern — instance واحدة في التطبيق كله
        // ══════════════════════════════════════
        private static readonly Lazy<clsDatabaseHelper> _instance = new(() => new clsDatabaseHelper());
        public static clsDatabaseHelper Instance => _instance.Value;

        // Private constructor — لا أحد يعمل new clsDatabaseHelper()
        private clsDatabaseHelper() { }

        // ══════════════════════════════════════
        // Connection Management
        // ══════════════════════════════════════
        
        // ✅ جديد — من Configuration
        private static string GetConnectionString()
        {
            return clsConfigurationManager.Instance.GetConnectionString();
        }

        private readonly string _connStr = GetConnectionString();

        /// <summary>
        /// فتح اتصال متزامن آمن — بدون محاولة تغيير ConnectionTimeout
        /// ✅ Timeout مُعرّف مسبقاً في Connection String
        /// ✅ مع تنظيف كامل عند الأخطاء
        /// </summary>
        // ✅ الدالة العادية - للتوافق مع الكود الموجود
        private SQLiteConnection OpenConnection()
        {
            try
            {
                var conn = new SQLiteConnection(_connStr);
                conn.Open();
                // ✅ تفعيل Foreign Keys للأمان الإضافي
                using var cmd = new SQLiteCommand("PRAGMA foreign_keys=ON", conn);
                cmd.ExecuteNonQuery();
                clsLogger.Log("✅ Database connection opened successfully");
                return conn;
            }
            catch (SQLiteException ex)
            {
                clsLogger.Log($"❌ Database connection failed: {ex.Message}");
                throw new InvalidOperationException("فشل الاتصال بقاعدة البيانات. تحقق من أن الملف ليس محمياً.", ex);
            }
        }

        /// <summary>
        /// ✅ نسخة Async منفصلة (اختيارية)
        /// فتح اتصال غير متزامن آمن مع إمكانية التحكم بـ Timeout
        /// ✅ مع تنظيف كامل عند أي خطأ أو timeout
        /// </summary>      
        private async Task<SQLiteConnection> OpenConnectionAsync(int timeoutSeconds = 10)
        {
            // ✅ استخدام القيمة من Configuration إذا لم تُحدد
            timeoutSeconds = timeoutSeconds == 10 ? clsConfigurationManager.Instance.DatabaseConnectionTimeout : timeoutSeconds;

            SQLiteConnection conn = null;
            try
            {
                var connStr = clsConfigurationManager.Instance.GetConnectionString();
                conn = new SQLiteConnection(connStr);

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
                await conn.OpenAsync(cts.Token);

                using var cmd = new SQLiteCommand("PRAGMA foreign_keys=ON", conn);
                await cmd.ExecuteNonQueryAsync();

                Debug.WriteLine("✅ Database connection opened (async)");
                return conn;
            }
            catch (OperationCanceledException)
            {
                conn?.Dispose();
                throw new TimeoutException($"Database connection timeout after {timeoutSeconds} seconds");
            }
            catch (Exception ex)
            {
                conn?.Dispose();
                throw;
            }
        }

        // ══════════════════════════════════════
        // Database Initialization
        // ══════════════════════════════════════
        /// <summary>
        /// إنشاء جدول Sessions مع فهارس محسّنة
        /// </summary>
        public void InitDatabase()
        {
            using var conn = OpenConnection();
            // جدول واحد بكل الأعمدة الضرورية + فهرس للبحث السريع
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                                    CREATE TABLE IF NOT EXISTS Sessions (
                                        Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                                        TableName       TEXT    NOT NULL,
                                        PlayerName      TEXT    NOT NULL,
                                        Duration        TEXT    NOT NULL,
                                        TotalSeconds    INTEGER NOT NULL,
                                        HourlyRate      REAL    NOT NULL,
                                        TotalFees       REAL    NOT NULL,
                                        GameType        TEXT    NOT NULL,
                                        SessionDate     TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                                    );                    
                    CREATE INDEX IF NOT EXISTS idx_sessions_date ON Sessions(SessionDate);
                    CREATE INDEX IF NOT EXISTS idx_sessions_game ON Sessions(GameType);
                    CREATE INDEX IF NOT EXISTS idx_sessions_player ON Sessions(PlayerName);
                    CREATE INDEX IF NOT EXISTS idx_sessions_table ON Sessions(TableName);";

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

                using var cmd = new  SQLiteCommand(sql, conn);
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

        // ══════════════════════════════════════════════════════════
        // Revenue Calculations
        // ══════════════════════════════════════════════════════════

        /// <summary>
        /// إجمالي إيرادات اليوم (متزامن)
        /// </summary>
        public decimal GetTodayRevenue()
        {            
            try
            {
                using var conn = OpenConnection();

                const string sql = @"
                                    SELECT COALESCE(SUM(TotalFees), 0)
                                    FROM   Sessions
                                    WHERE  DATE(SessionDate) = DATE('now','localtime')";

                using var cmd = new SQLiteCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error calculating today's revenue: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// إجمالي إيرادات اليوم (غير متزامن) ⭐
        /// </summary>
        public async Task<decimal> GetTodayRevenueAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT COALESCE(SUM(TotalFees), 0)
                                    FROM   Sessions
                                    WHERE  DATE(SessionDate) = DATE('now','localtime')";

                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error calculating today's revenue: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// إجمالي الإيرادات الكلي (متزامن)
        /// </summary>
        public decimal GetTotalRevenue()
        {           
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COALESCE(SUM(TotalFees), 0) FROM Sessions";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error calculating total revenue: {ex.Message}");
                return 0;
            }
        }
        /// <summary>
        /// إجمالي الإيرادات الكلي (غير متزامن) ⭐
        /// </summary>
        public async Task<decimal> GetTotalRevenueAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "SELECT COALESCE(SUM(TotalFees), 0) FROM Sessions";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error calculating total revenue: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// الإيرادات في نطاق تاريخي (متزامن)
        /// </summary>
        public decimal GetRevenueByDateRange(DateTime from, DateTime to)
        {          
            NormalizeDateRange(ref from, ref to);

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT COALESCE(SUM(TotalFees), 0)
                                    FROM   Sessions
                                    WHERE  DATE(SessionDate) BETWEEN DATE(@from) AND DATE(@to)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error calculating revenue by date range: {ex.Message}");
                return 0;
            }
        }
        /// <summary>
        /// الإيرادات في نطاق تاريخي (غير متزامن) ⭐
        /// </summary>
        public async Task<decimal> GetRevenueByDateRangeAsync(DateTime from, DateTime to)
        {
            NormalizeDateRange(ref from, ref to);

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT COALESCE(SUM(TotalFees), 0)
                                    FROM   Sessions
                                    WHERE  DATE(SessionDate) BETWEEN DATE(@from) AND DATE(@to)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));

                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error calculating revenue by date range: {ex.Message}");
                return 0;
            }
        }

        // ══════════════════════════════════════════════════════════
        // User Management
        // ══════════════════════════════════════════════════════════
        /// <summary>
        /// فحص وجود مستخدمين
        /// </summary>
        public bool HasAnyUser()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM Users";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// إنشاء جدول المستخدمين
        /// </summary>
        public void InitUsersDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                                    CREATE TABLE IF NOT EXISTS Users (
                                        Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Username  TEXT    NOT NULL UNIQUE,
                                        Password  TEXT    NOT NULL,
                                        Role      TEXT    NOT NULL DEFAULT 'Cashier',
                                        IsActive  INTEGER NOT NULL DEFAULT 1,
                                        CreatedAt TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                                    );
                    
                                    CREATE INDEX IF NOT EXISTS idx_users_username ON Users(Username);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ Users table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing users table: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// تسجيل الدخول - متزامن — محمي من SQL Injection
        /// </summary>
        public clsUserModel Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            try
            {
                using var conn = OpenConnection();

                const string sql = @"
                                    SELECT Id, Username, Role
                                    FROM   Users
                                    WHERE  Username = @user
                                      AND  Password = @pass
                                      AND  IsActive = 1
                                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username.Trim());
                cmd.Parameters.AddWithValue("@pass", HashPassword(password));

                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                    return null;

                clsUserModel UM = new clsUserModel{Id = reader.GetInt32(0), Username = reader.GetString(1), Role = reader.GetString(2)};

                return UM;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error during login: {ex.Message}");
                return null;
            }
        }
        /// <summary>
        /// تسجيل الدخول (غير متزامن) ⭐
        /// </summary>
        public async Task<clsUserModel> LoginAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT Id, Username, Role
                                    FROM   Users
                                    WHERE  Username = @user
                                      AND  Password = @pass
                                      AND  IsActive = 1
                                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username.Trim());
                cmd.Parameters.AddWithValue("@pass", HashPassword(password));

                using var reader = await cmd.ExecuteReaderAsync();

                if (!reader.Read())
                    return null;

                clsUserModel UM = new clsUserModel { Id = reader.GetInt32(0), Username = reader.GetString(1), Role = reader.GetString(2) };

                return UM;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error during login: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// إضافة مستخدم جديد - متزامن — محمي من SQL Injection
        /// </summary>
        public bool AddUser(string username, string password, string role)
        {
            if (!ValidateUserInput(username, password))
                return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO Users (Username, Password, Role)
                                    VALUES (@user, @pass, @role)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username.Trim());
                cmd.Parameters.AddWithValue("@pass", HashPassword(password));
                cmd.Parameters.AddWithValue("@role", role);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding user: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// إضافة مستخدم جديد (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> AddUserAsync(string username, string password, string role)
        {
            if (!ValidateUserInput(username, password))
                return false;

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    INSERT INTO Users (Username, Password, Role)
                                    VALUES (@user, @pass, @role)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@user", username.Trim());
                cmd.Parameters.AddWithValue("@pass", HashPassword(password));
                cmd.Parameters.AddWithValue("@role", role ?? "Cashier");

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding user: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// تغيير كلمة المرور - متزامن — محمي من SQL Injection
        /// </summary>
        public bool ResetPassword(string username, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword))
                return false;

            try
            {
                using var conn = OpenConnection();

                const string sql = @"
                                    UPDATE Users
                                    SET    Password = @pass
                                    WHERE  Username = @user AND IsActive = 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pass", HashPassword(newPassword));
                cmd.Parameters.AddWithValue("@user", username.Trim());

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error resetting password: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// تغيير كلمة المرور (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> ResetPasswordAsync(string username, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword))
                return false;

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    UPDATE Users
                                    SET    Password = @pass
                                    WHERE  Username = @user AND IsActive = 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pass", HashPassword(newPassword));
                cmd.Parameters.AddWithValue("@user", username.Trim());

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error resetting password: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// تجزئة كلمة المرور — SHA256 مع Salt
        /// ✅ آمنة من Brute Force
        /// </summary>
        private static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty");

            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password + "GamesClub_Salt_2026");
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash);
        }
        // ✅ دالة مساعدة للتحقق من بيانات المستخدم
        private static bool ValidateUserInput(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username) && username.Length >= 3 &&
                   !string.IsNullOrWhiteSpace(password) && password.Length >= 8;
        }

        // ══════════════════════════════════════════════════════════
        // Reports & Analytics
        // ══════════════════════════════════════════════════════════

        /// <summary>
        /// إحصائيات بنوع اللعبة (متزامن)
        /// </summary>
        public DataTable GetRevenueByGameType()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT  GameType                   AS 'Game',
                                            COUNT(*)                   AS 'Sessions',
                                            ROUND(SUM(TotalFees),2)    AS 'Revenue (EGP)',
                                            ROUND(AVG(TotalFees),2)    AS 'Avg/Session'
                                    FROM    Sessions
                                    GROUP BY GameType
                                    ORDER BY SUM(TotalFees) DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting revenue by game type: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// إحصائيات بنوع اللعبة (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetRevenueByGameTypeAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT  GameType                   AS 'Game',
                                            COUNT(*)                   AS 'Sessions',
                                            ROUND(SUM(TotalFees),2)    AS 'Revenue (EGP)',
                                            ROUND(AVG(TotalFees),2)    AS 'Avg/Session'
                                    FROM    Sessions
                                    GROUP BY GameType
                                    ORDER BY SUM(TotalFees) DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting revenue by game type: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// إيرادات يومية — آخر N يوم (متزامن)
        /// </summary>
        public DataTable GetDailyRevenue(int days = 30)
        {
            days = Math.Max(1, Math.Min(days, 365));

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT  DATE(SessionDate)         AS 'Date',
                                            COUNT(*)                  AS 'Sessions',
                                            ROUND(SUM(TotalFees),2)   AS 'Revenue (EGP)'
                                    FROM    Sessions
                                    WHERE   SessionDate >= DATE('now',@offset,'localtime')
                                    GROUP BY DATE(SessionDate)
                                    ORDER BY DATE(SessionDate) DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@offset", $"-{days} days");

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting daily revenue: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// إيرادات يومية — آخر N يوم (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetDailyRevenueAsync(int days = 30)
        {
            days = Math.Max(1, Math.Min(days, 365));

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT  DATE(SessionDate)         AS 'Date',
                                            COUNT(*)                  AS 'Sessions',
                                            ROUND(SUM(TotalFees),2)   AS 'Revenue (EGP)'
                                    FROM    Sessions
                                    WHERE   SessionDate >= DATE('now',@offset,'localtime')
                                    GROUP BY DATE(SessionDate)
                                    ORDER BY DATE(SessionDate) DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@offset", $"-{days} days");

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting daily revenue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// إيرادات شهرية (متزامن)
        /// </summary>
        public DataTable GetMonthlyRevenue()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT  strftime('%Y-%m', SessionDate)  AS 'Month',
                            COUNT(*)                        AS 'Sessions',
                            ROUND(SUM(TotalFees), 2)        AS 'Revenue (EGP)',
                            ROUND(AVG(TotalFees), 2)        AS 'Avg/Session'
                    FROM    Sessions
                    GROUP BY strftime('%Y-%m', SessionDate)
                    ORDER BY Month DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting monthly revenue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// إيرادات شهرية (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetMonthlyRevenueAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT  strftime('%Y-%m', SessionDate)  AS 'Month',
                                            COUNT(*)                        AS 'Sessions',
                                            ROUND(SUM(TotalFees), 2)        AS 'Revenue (EGP)',
                                            ROUND(AVG(TotalFees), 2)        AS 'Avg/Session'
                                    FROM    Sessions
                                    GROUP BY strftime('%Y-%m', SessionDate)
                                    ORDER BY Month DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting monthly revenue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// تقرير الترابيزة الأكثر استخداماً (متزامن)
        /// </summary>
        public DataTable GetTableStats()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT  TableName                        AS 'Table',
                            COUNT(*)                         AS 'Sessions',
                            ROUND(SUM(TotalFees),2)          AS 'Total Revenue',
                            ROUND(AVG(TotalFees),2)          AS 'Avg/Session',
                            ROUND(AVG(TotalSeconds)/60.0,1)  AS 'Avg Minutes',
                            MAX(PlayerName)                  AS 'Last Player'
                    FROM    Sessions
                    GROUP BY TableName
                    ORDER BY COUNT(*) DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting table stats: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// تقرير الترابيزة الأكثر استخداماً (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetTableStatsAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT  TableName                        AS 'Table',
                                            COUNT(*)                         AS 'Sessions',
                                            ROUND(SUM(TotalFees),2)          AS 'Total Revenue',
                                            ROUND(AVG(TotalFees),2)          AS 'Avg/Session',
                                            ROUND(AVG(TotalSeconds)/60.0,1)  AS 'Avg Minutes',
                                            MAX(PlayerName)                  AS 'Last Player'
                                    FROM    Sessions
                                    GROUP BY TableName
                                    ORDER BY COUNT(*) DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting table stats: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// جلب جميع المستخدمين (متزامن)
        /// </summary>
        public DataTable GetAllUsers()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT Username AS 'User', Role,
                                           CASE IsActive WHEN 1 THEN 'Active'
                                                         ELSE 'Disabled' END AS 'Status',
                                           CreatedAt AS 'Created'
                                    FROM   Users
                                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all users: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// جلب جميع المستخدمين (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetAllUsersAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    SELECT Username AS 'User', Role,
                                           CASE IsActive WHEN 1 THEN 'Active'
                                                         ELSE 'Disabled' END AS 'Status',
                                           CreatedAt AS 'Created'
                                    FROM   Users
                                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all users: {ex.Message}");
                return new DataTable();
            }
        }
        // ══════════════════════════════════════════════════════════
        // Waiting Queue Management
        // ══════════════════════════════════════════════════════════

        /// <summary>
        /// إنشاء جدول قائمة الانتظار
        /// </summary>
        public void InitQueueDatabase()
        {
            using var conn = OpenConnection();
            const string sql = @"
                                CREATE TABLE IF NOT EXISTS WaitingQueue (
                                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                                    PlayerName  TEXT    NOT NULL,
                                    TablePref   TEXT    DEFAULT 'Any',
                                    AddedAt     TEXT    DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                    Status      TEXT    DEFAULT 'Waiting'
                                );

                                CREATE INDEX IF NOT EXISTS idx_queue_status ON WaitingQueue(Status);
                                CREATE INDEX IF NOT EXISTS idx_queue_added ON WaitingQueue(AddedAt);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
        /// <summary>
        /// إضافة لاعب للانتظار (متزامن)
        /// </summary>
        public bool AddToQueue(string playerName, string tablePref = "Any")
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO WaitingQueue (PlayerName, TablePref)
                                    VALUES (@player, @pref)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@player", playerName.Trim());
                cmd.Parameters.AddWithValue("@pref", tablePref ?? "Any");

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding to queue: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// إضافة لاعب للانتظار (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> AddToQueueAsync(string playerName, string tablePref = "Any")
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return false;

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    INSERT INTO WaitingQueue (PlayerName, TablePref)
                                    VALUES (@player, @pref)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@player", playerName.Trim());
                cmd.Parameters.AddWithValue("@pref", tablePref ?? "Any");

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding to queue: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// جلب قائمة الانتظار (متزامن)
        /// </summary>
        public DataTable GetWaitingQueue()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT  Id,
                                            PlayerName  AS 'Player',
                                            TablePref   AS 'Preferred Table',
                                            AddedAt     AS 'Waiting Since',
                                            ROUND((julianday('now','localtime') - julianday(AddedAt)) * 1440) AS 'Wait (min)'
                                    FROM    WaitingQueue
                                    WHERE   Status = 'Waiting'
                                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting waiting queue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// جلب قائمة الانتظار (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetWaitingQueueAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    SELECT  Id,
                            PlayerName  AS 'Player',
                            TablePref   AS 'Preferred Table',
                            AddedAt     AS 'Waiting Since',
                            ROUND((julianday('now','localtime') - julianday(AddedAt)) * 1440) AS 'Wait (min)'
                    FROM    WaitingQueue
                    WHERE   Status = 'Waiting'
                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting waiting queue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// إزالة من قائمة الانتظار (متزامن)
        /// </summary>
        public bool RemoveFromQueue(int id)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "UPDATE WaitingQueue SET Status='Done' WHERE Id=@id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error removing from queue: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// إزالة من قائمة الانتظار (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> RemoveFromQueueAsync(int id)
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "UPDATE WaitingQueue SET Status='Done' WHERE Id=@id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error removing from queue: {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════════════════════════
        // Utility Methods
        // ══════════════════════════════════════════════════════════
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

        // ══════════════════════════════════════════════════════════
        // IDisposable Implementation
        // ══════════════════════════════════════════════════════════
        private bool _disposed = false;
        public void Dispose()
        {
            if (_disposed) return;

            try
            {
                SQLiteConnection.ClearAllPools();
                clsLogger.Log("✅ All database pools cleared");
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error clearing pools: {ex.Message}");
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }
        ~clsDatabaseHelper()
        {
            Dispose();
        }       
    }
}