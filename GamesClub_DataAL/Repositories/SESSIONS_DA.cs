using GamesClub_DataAL.Core;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using GamesClubShared.Session;
using GamesClubShared.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClub_DataAL.Repositories
{
    public sealed class SESSIONS_DA : DbUtilities, ISessionRepository
    {
        public void InitSessionsDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();
            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS Sessions (
                        Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                        GameTableId         INTEGER NOT NULL,
                        PlayerId            INTEGER,
                        PlayerName          TEXT NOT NULL,
                        SessionStartTime    TEXT NOT NULL,
                        SessionEndTime      TEXT,
                        DurationSeconds     INTEGER DEFAULT 0,
                        HourlyRate          REAL NOT NULL,
                        TotalFees           REAL NOT NULL DEFAULT 0.0,
                        DiscountAmount      REAL DEFAULT 0.0,
                        NetAmount           REAL NOT NULL DEFAULT 0.0,
                        PaymentStatus       TEXT DEFAULT 'Pending',
                        PaymentMethod       TEXT,
                        Notes               TEXT,
                        IsCancelled         INTEGER DEFAULT 0,
                        CanceledAt          TEXT,
                        CanceledByUserId    INTEGER,
                        UpdatedBy           INTEGER,
                        CancellationReason  TEXT,
                        CreatedAt           TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        UpdatedAt           TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        FOREIGN KEY (GameTableId) REFERENCES GameTables(Id),
                        FOREIGN KEY (PlayerId) REFERENCES Players(PlayerId),
                        FOREIGN KEY (CanceledByUserId) REFERENCES Users(UserId),
                        FOREIGN KEY (UpdatedBy) REFERENCES Users(UserId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_sessions_table ON Sessions(GameTableId);
                    CREATE INDEX IF NOT EXISTS idx_sessions_player ON Sessions(PlayerId);
                    CREATE INDEX IF NOT EXISTS idx_sessions_date ON Sessions(SessionStartTime);
                    CREATE INDEX IF NOT EXISTS idx_sessions_status ON Sessions(PaymentStatus);
                    CREATE INDEX IF NOT EXISTS idx_sessions_cancelled ON Sessions(IsCancelled);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var pragmaCmd = new SQLiteCommand("PRAGMA table_info(Sessions)", conn, transaction))
                using (var reader = pragmaCmd.ExecuteReader())
                {
                    while (reader.Read())
                        existingColumns.Add(reader.GetString(reader.GetOrdinal("name")));
                }

                var requiredColumns = new Dictionary<string, string>
                {
                    ["DiscountAmount"] = "REAL DEFAULT 0.0",
                    ["PaymentMethod"] = "TEXT",
                    ["Notes"] = "TEXT",
                    ["CanceledAt"] = "TEXT",
                    ["CanceledByUserId"] = "INTEGER",
                    ["UpdatedBy"] = "INTEGER",
                    ["CancellationReason"] = "TEXT",
                    ["ExternalId"] = "TEXT"
                };

                foreach (var column in requiredColumns)
                {
                    if (!existingColumns.Contains(column.Key))
                    {
                        using var alterCmd = new SQLiteCommand($"ALTER TABLE Sessions ADD COLUMN {column.Key} {column.Value}", conn, transaction);
                        alterCmd.ExecuteNonQuery();
                    }
                }

                using (var index = new SQLiteCommand(
                    "CREATE UNIQUE INDEX IF NOT EXISTS ux_sessions_external ON Sessions(ExternalId);" +
                    "CREATE UNIQUE INDEX IF NOT EXISTS ux_sessions_open ON Sessions(GameTableId) " +
                    "WHERE SessionEndTime IS NULL AND IsCancelled=0;", conn, transaction))
                    index.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ Sessions table initialized");
            }
            catch { transaction.Rollback(); throw; }
        }

        // ─── READ (Sync) ───
        public SessionModel? GetSessionById(int id)
        {
            try 
            { 
                using var conn = OpenConnection();
                const string sql = "SELECT * FROM Sessions WHERE Id=@id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id); 
                using var r = cmd.ExecuteReader();
                return r.Read() ? MapSession(r) : null; 
            }
            catch (Exception ex)
            { 
                Logger.Log($"❌ GetSessionById: {ex.Message}");
                return null; 
            }
        }

        public DataTable GetActiveSessions()
        {
            try 
            { 
                var dt = new DataTable();
                using var conn = OpenConnection();
                //وقت بدء الجلسة محفوظ بالتوقيت المحلي، فلازم الوقت الحالي يتحسب بنفس التوقيت، وإلا مدة اللعب تطلع غلط.
                const string sql = "SELECT Id, GameTableId, PlayerName, SessionStartTime, HourlyRate, (strftime('%s','now','localtime') - strftime('%s', SessionStartTime)) AS ElapsedSeconds FROM Sessions WHERE SessionEndTime IS NULL AND IsCancelled=0 ORDER BY SessionStartTime";
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn)); 
                adapter.Fill(dt); 
                return dt; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetActiveSessions: {ex.Message}"); 
                return new DataTable(); 
            }
        }

        public DataTable GetSessionsByDateRange(DateTime from, DateTime to)
        {
            try 
            { 
                var dt = new DataTable(); 
                using var conn = OpenConnection(); 
                const string sql = "SELECT Id, GameTableId, PlayerName, SessionStartTime, SessionEndTime, DurationSeconds, NetAmount, PaymentStatus FROM Sessions WHERE DATE(SessionStartTime) BETWEEN DATE(@from) AND DATE(@to) ORDER BY SessionStartTime DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd")); 
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd")); 
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetSessionsByDateRange: {ex.Message}"); 
                return new DataTable(); 
            }
        }

        public DataTable GetSessionsByTable(int tableId)
        {
            try 
            { 
                var dt = new DataTable(); 
                using var conn = OpenConnection();
                const string sql = "SELECT Id, PlayerName, SessionStartTime, SessionEndTime, DurationSeconds, NetAmount, PaymentStatus FROM Sessions WHERE GameTableId=@tableId ORDER BY SessionStartTime DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tableId", tableId); 
                using var adapter = new SQLiteDataAdapter(cmd); 
                adapter.Fill(dt);
                return dt; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetSessionsByTable: {ex.Message}"); 
                return new DataTable(); 
            }
        }

        public DataTable GetSessionsByPlayer(int playerId)
        {
            try 
            { 
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = "SELECT Id, GameTableId, SessionStartTime, SessionEndTime, DurationSeconds, NetAmount, PaymentStatus FROM Sessions WHERE PlayerId=@playerId ORDER BY SessionStartTime DESC"; 
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@playerId", playerId); 
                using var adapter = new SQLiteDataAdapter(cmd); 
                adapter.Fill(dt); 
                return dt; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetSessionsByPlayer: {ex.Message}");
                return new DataTable(); 
            }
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
                Logger.Log($"❌ Error counting sessions: {ex.Message}");
                return 0;
            }
        }


        // ─── READ (Async) ───
        public async Task<SessionModel?> GetSessionByIdAsync(int id, CancellationToken ct = default)
        {
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM Sessions WHERE Id=@id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@id", id); 
                using var r = await cmd.ExecuteReaderAsync(ct); 
                return r.Read() ? MapSession(r) : null; 
            }
            catch (OperationCanceledException) 
            { 
                return null; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetSessionByIdAsync: {ex.Message}");
                return null; 
            }
        }

        public async Task<DataTable> GetActiveSessionsAsync(CancellationToken ct = default)
        {
            try 
            { 
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                //نفس تعديل النسخة العادية، مدة اللعب تتحسب بالتوقيت المحلي زي وقت البدء
                const string sql = "SELECT Id, GameTableId, PlayerName, SessionStartTime, HourlyRate, (strftime('%s','now','localtime') - strftime('%s', SessionStartTime)) AS ElapsedSeconds FROM Sessions WHERE SessionEndTime IS NULL AND IsCancelled=0 ORDER BY SessionStartTime";
                using var cmd = new SQLiteCommand(sql, conn);
                using var r = await cmd.ExecuteReaderAsync(ct); 
                dt.Load(r);
                return dt; 
            }
            catch (OperationCanceledException) 
            { 
                return new DataTable(); 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetActiveSessionsAsync: {ex.Message}"); 
                return new DataTable(); 
            }
        }

        public async Task<DataTable> GetSessionsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            try 
            { 
                var dt = new DataTable(); 
                using var conn = await OpenConnectionAsync(ct); 
                const string sql = "SELECT Id, GameTableId, PlayerName, SessionStartTime, SessionEndTime, DurationSeconds, NetAmount, PaymentStatus FROM Sessions WHERE DATE(SessionStartTime) BETWEEN DATE(@from) AND DATE(@to) ORDER BY SessionStartTime DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var r = await cmd.ExecuteReaderAsync(ct);
                dt.Load(r);
                return dt; 
            }
            catch (OperationCanceledException) 
            { 
                return new DataTable(); 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetSessionsByDateRangeAsync: {ex.Message}"); 
                return new DataTable();
            }
        }

        public async Task<DataTable> GetSessionsByTableAsync(int tableId, CancellationToken ct = default)
        {
            try 
            { 
                var dt = new DataTable(); 
                using var conn = await OpenConnectionAsync(ct); 
                const string sql = "SELECT Id, PlayerName, SessionStartTime, SessionEndTime, DurationSeconds, NetAmount, PaymentStatus FROM Sessions WHERE GameTableId=@tableId ORDER BY SessionStartTime DESC"; 
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@tableId", tableId); 
                using var r = await cmd.ExecuteReaderAsync(ct); 
                dt.Load(r); 
                return dt; 
            }
            catch (OperationCanceledException) 
            { 
                return new DataTable(); 
            }
            catch (Exception ex) 
            {
                Logger.Log($"❌ GetSessionsByTableAsync: {ex.Message}");
                return new DataTable(); 
            }
        }

        public async Task<DataTable> GetSessionsByPlayerAsync(int playerId, CancellationToken ct = default)
        {
            try 
            { 
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct); 
                const string sql = "SELECT Id, GameTableId, SessionStartTime, SessionEndTime, DurationSeconds, NetAmount, PaymentStatus FROM Sessions WHERE PlayerId=@playerId ORDER BY SessionStartTime DESC"; 
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@playerId", playerId);
                using var r = await cmd.ExecuteReaderAsync(ct); 
                dt.Load(r);
                return dt;
            }
            catch (OperationCanceledException) 
            {
                return new DataTable(); 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetSessionsByPlayerAsync: {ex.Message}");
                return new DataTable(); 
            }
        }

        /// <summary>
        /// عدد الجلسات الكلي (غير متزامن) ⭐
        /// </summary>
        public async Task<int> GetSessionsCountAsync(CancellationToken ct = default)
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
                Logger.Log($"❌ Error counting sessions: {ex.Message}");
                return 0;
            }
        }



        // ─── WRITE (Sync) ───
        public int StartSession(SessionModel session)
        {
            if (!ValidateSession(session)) return -1;
            try 
            {
                //طاولة واحدة ما يبقاش عليها جلستين شغالين في نفس الوقت
                using var conn = OpenConnection();
                using var checkCmd = new SQLiteCommand("SELECT COUNT(*) FROM Sessions WHERE GameTableId=@tableId AND SessionEndTime IS NULL AND IsCancelled=0", conn);
                checkCmd.Parameters.AddWithValue("@tableId", session.GameTableId);
                if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                {
                    Logger.Log($"⚠️ StartSession: table {session.GameTableId} already has an active session");
                    return -1;
                }
                const string sql = "INSERT INTO Sessions (GameTableId, PlayerId, PlayerName, SessionStartTime, HourlyRate, Notes) VALUES (@tableId, @playerId, @playerName, @startTime, @hourlyRate, @notes); SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn); 
                BindSession(cmd, session);
                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int id)) ? id : -1;
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ StartSession: {ex.Message}");
                return -1; 
            }
        }

        public bool EndSession(int sessionId, int userId, decimal discountAmount, string paymentMethod, decimal amountPaid, DateTime? endTimeOverride = null)
        {
            try
            {
                if (sessionId <= 0 || userId <= 0 || discountAmount < 0 || amountPaid < 0 || string.IsNullOrWhiteSpace(paymentMethod))
                    return false;

                using var conn = OpenConnection();
                using var transaction = conn.BeginTransaction();
                try
                {
                    // 1. جلب بيانات الجلسة الحالية
                    const string selectSql = "SELECT GameTableId, PlayerId, PlayerName, SessionStartTime, HourlyRate FROM Sessions WHERE Id=@id AND SessionEndTime IS NULL AND IsCancelled=0";
                    int tableId = 0; int? playerId = null; string playerName = ""; DateTime startTime = DateTime.Now; decimal hourlyRate = 0;
                    using (var selectCmd = new SQLiteCommand(selectSql, conn, transaction))
                    {
                        selectCmd.Parameters.AddWithValue("@id", sessionId);
                        using var r = selectCmd.ExecuteReader();
                        if (!r.Read()) { transaction.Rollback(); return false; }
                        tableId = r.GetInt32(r.GetOrdinal("GameTableId"));
                        playerId = r.IsDBNull(r.GetOrdinal("PlayerId")) ? null : r.GetInt32(r.GetOrdinal("PlayerId"));
                        playerName = r.GetString(r.GetOrdinal("PlayerName"));
                        startTime = DateTime.Parse(r.GetString(r.GetOrdinal("SessionStartTime")));
                        hourlyRate = r.GetDecimal(r.GetOrdinal("HourlyRate"));
                    }

                    // 2. حساب المدة والمبالغ
                    DateTime endTime = endTimeOverride ?? DateTime.Now;
                    int durationSeconds = (int)(endTime - startTime).TotalSeconds;
                    if (durationSeconds < 0 || hourlyRate <= 0)
                    {
                        transaction.Rollback();
                        return false;
                    }
                    decimal totalFees = FeeCalculator.Calculate(durationSeconds, hourlyRate);
                    decimal netAmount = Math.Max(0, totalFees - discountAmount);
                    //الخصم ما يزيدش عن الإجمالي، والمدفوع ما يقلش عن الصافي المستحق
                    if (discountAmount > totalFees || amountPaid < netAmount)
                    {
                        transaction.Rollback();
                        return false;
                    }

                    // 3. تحديث الجلسة
                    const string updateSql = "UPDATE Sessions SET SessionEndTime=@endTime, DurationSeconds=@duration, TotalFees=@totalFees, DiscountAmount=@discount, NetAmount=@netAmount, PaymentStatus=@paymentStatus, PaymentMethod=@paymentMethod, UpdatedBy=@userId, UpdatedAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE Id=@id";
                    using var updateCmd = new SQLiteCommand(updateSql, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@endTime", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    updateCmd.Parameters.AddWithValue("@duration", durationSeconds);
                    updateCmd.Parameters.AddWithValue("@totalFees", totalFees);
                    updateCmd.Parameters.AddWithValue("@discount", discountAmount);
                    updateCmd.Parameters.AddWithValue("@netAmount", netAmount);
                    updateCmd.Parameters.AddWithValue("@paymentStatus", "Paid");
                    updateCmd.Parameters.AddWithValue("@paymentMethod", paymentMethod);
                    updateCmd.Parameters.AddWithValue("@userId", userId);
                    updateCmd.Parameters.AddWithValue("@id", sessionId);
                    updateCmd.ExecuteNonQuery();

                    // 4. إدخال سجل الدفع
                    string receiptNumber = $"REC-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
                    const string paymentSql = "INSERT INTO Payments (PaidByUserId, SessionId, ReceiptNumber, Amount, PaymentDate, PaymentMethod, Status, CreatedBy, UpdatedBy) VALUES (@userId, @sessionId, @receipt, @amount, @paymentDate, @method, 'Completed', @userId, @userId)";
                    using var paymentCmd = new SQLiteCommand(paymentSql, conn, transaction);
                    paymentCmd.Parameters.AddWithValue("@userId", userId);
                    paymentCmd.Parameters.AddWithValue("@sessionId", sessionId);
                    paymentCmd.Parameters.AddWithValue("@receipt", receiptNumber);
                    paymentCmd.Parameters.AddWithValue("@amount", netAmount);
                    paymentCmd.Parameters.AddWithValue("@paymentDate", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    paymentCmd.Parameters.AddWithValue("@method", paymentMethod);
                    paymentCmd.ExecuteNonQuery();

                    // 5. تحديث إحصائيات اللاعب إن وجد
                    if (playerId.HasValue)
                    {
                        const string playerSql = "UPDATE Players SET TotalSessions=TotalSessions+1, TotalSpent=TotalSpent+@netAmount, LastSessionDate=@lastDate, UpdatedAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE PlayerId=@pid";
                        using var playerCmd = new SQLiteCommand(playerSql, conn, transaction);
                        playerCmd.Parameters.AddWithValue("@netAmount", netAmount);
                        playerCmd.Parameters.AddWithValue("@lastDate", endTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        playerCmd.Parameters.AddWithValue("@pid", playerId.Value);
                        playerCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch { transaction.Rollback(); throw; }
            }
            catch (Exception ex) { Logger.Log($"❌ EndSession: {ex.Message}"); return false; }
        }

        public bool CancelSession(int sessionId, int canceledByUserId, string reason)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "UPDATE Sessions SET SessionEndTime=strftime('%Y-%m-%d %H:%M:%S','now','localtime'), IsCancelled=1, CanceledAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime'), CanceledByUserId=@userId, CancellationReason=@reason, PaymentStatus='Cancelled', UpdatedAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE Id=@id AND IsCancelled=0 AND PaymentStatus<>'Paid'";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@userId", canceledByUserId);
                cmd.Parameters.AddWithValue("@reason", reason);
                cmd.Parameters.AddWithValue("@id", sessionId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) { Logger.Log($"❌ CancelSession: {ex.Message}"); return false; }
        }

        public bool UpdateSession(SessionModel session) 
        {
            if (session == null || session.Id <= 0) return false;
            if (string.IsNullOrWhiteSpace(session.PlayerName)) return false;
            if (session.HourlyRate <= 0 || session.TotalFees < 0 || session.DiscountAmount < 0 || session.NetAmount < 0) return false;
            if (session.DiscountAmount > session.TotalFees) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    UPDATE Sessions SET
                                        GameTableId=@tableId,
                                        PlayerId=@playerId,
                                        PlayerName=@playerName,
                                        SessionStartTime=@startTime,
                                        SessionEndTime=@endTime,
                                        DurationSeconds=@duration,
                                        HourlyRate=@hourlyRate,
                                        TotalFees=@totalFees,
                                        DiscountAmount=@discount,
                                        NetAmount=@netAmount,
                                        PaymentStatus=@paymentStatus,
                                        PaymentMethod=@paymentMethod,
                                        Notes=@notes,
                                        IsCancelled=@isCancelled,
                                        CanceledAt=@canceledAt,
                                        CanceledByUserId=@canceledBy,
                                        CancellationReason=@cancelReason,
                                        UpdatedBy=@updatedBy,
                                        UpdatedAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                    WHERE Id=@id AND IsCancelled=0";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", session.Id);
                cmd.Parameters.AddWithValue("@tableId", session.GameTableId);
                cmd.Parameters.AddWithValue("@playerId", (object?)session.PlayerId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@playerName", session.PlayerName.Trim());
                cmd.Parameters.AddWithValue("@startTime", session.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@endTime", session.SessionEndTime.HasValue ? session.SessionEndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DBNull.Value);
                cmd.Parameters.AddWithValue("@duration", session.DurationSeconds);
                cmd.Parameters.AddWithValue("@hourlyRate", session.HourlyRate);
                cmd.Parameters.AddWithValue("@totalFees", session.TotalFees);
                cmd.Parameters.AddWithValue("@discount", session.DiscountAmount);
                cmd.Parameters.AddWithValue("@netAmount", session.NetAmount);
                cmd.Parameters.AddWithValue("@paymentStatus", session.PaymentStatus);
                cmd.Parameters.AddWithValue("@paymentMethod", (object?)session.PaymentMethod ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@notes", (object?)session.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isCancelled", session.IsCancelled ? 1 : 0);
                cmd.Parameters.AddWithValue("@canceledAt", session.CanceledAt.HasValue ? session.CanceledAt.Value.ToString("yyyy-MM-dd HH:mm:ss") : DBNull.Value);
                cmd.Parameters.AddWithValue("@canceledBy", (object?)session.CanceledByUserId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cancelReason", (object?)session.CancellationReason ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@updatedBy", (object?)session.UpdatedBy ?? DBNull.Value);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateSession: {ex.Message}");
                return false;
            }
        }

        public bool DeleteSession(int id) 
        { 
            try 
            { 
                using var conn = OpenConnection();
                //الجلسة المدفوعة أو اللي ليها سجل دفع ما تتحذفش، علشان سجل الفلوس ما يضيعش
                const string sql = "DELETE FROM Sessions WHERE Id=@id AND PaymentStatus<>'Paid' AND NOT EXISTS (SELECT 1 FROM Payments WHERE SessionId=@id)";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0; 
            } 
            catch (Exception ex) 
            { 
                Logger.Log($"❌ DeleteSession: {ex.Message}"); 
                return false; 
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
                //حذف الكل ما يمسحش الجلسات المدفوعة ولا اللي ليها سجل دفع
                using var cmd = new SQLiteCommand("DELETE FROM Sessions WHERE PaymentStatus<>'Paid' AND NOT EXISTS (SELECT 1 FROM Payments WHERE Payments.SessionId=Sessions.Id)", conn, transaction);
                int rows = cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log($"✅ Deleted {rows} sessions");
                return rows > 0;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error deleting sessions: {ex.Message}");
                return false;
            }
        }


        public bool SaveSession(SessionCompletedEventArgs session)
        {
            try
            {
                // 1. البحث عن GameTableId من خلال TableTitle (اسم الطاولة)
                int tableId = GetTableIdByName(session.TableTitle);
                if (tableId <= 0)
                {
                    Logger.Log($"❌ SaveSession: Table '{session.TableTitle}' not found");
                    return false;
                }

                if (session.TimeInSecond <= 0 || session.RatePerHour <= 0 || string.IsNullOrWhiteSpace(session.TablePlayer))
                    return false;

                using (var dupConn = OpenConnection())
                using (var dupCmd = new SQLiteCommand("SELECT COUNT(*) FROM Sessions WHERE GameTableId=@tableId AND PlayerName=@playerName AND SessionStartTime=@startTime AND IsCancelled=0", dupConn))
                {
                    dupCmd.Parameters.AddWithValue("@tableId", tableId);
                    dupCmd.Parameters.AddWithValue("@playerName", session.TablePlayer.Trim());
                    dupCmd.Parameters.AddWithValue("@startTime", session.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    if (Convert.ToInt32(dupCmd.ExecuteScalar()) > 0)
                    {
                        Logger.Log($"⚠️ SaveSession: duplicate session for table {tableId}");
                        return false;
                    }
                }

                // 2. حساب المدة بالثواني (TimeInSecond موجود بالفعل في EventArgs)
                int durationSeconds = session.TimeInSecond;

                // 3. حساب المبلغ الإجمالي (يمكن أن يكون محسوباً مسبقاً، لكننا نأخذ القيم)
                decimal totalFees = FeeCalculator.Calculate(durationSeconds, session.RatePerHour);
                decimal discount = 0; // لا يوجد خصم افتراضي، يمكن تمريره لاحقاً
                decimal netAmount = totalFees - discount;

                // 4. إدراج الجلسة في قاعدة البيانات
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO Sessions
                                        (GameTableId, PlayerName, SessionStartTime, SessionEndTime, DurationSeconds,
                                         HourlyRate, TotalFees, DiscountAmount, NetAmount, PaymentStatus, PaymentMethod,
                                         IsCancelled, CreatedAt, UpdatedAt)
                                    VALUES
                                        (@tableId, @playerName, @startTime, @endTime, @duration,
                                         @hourlyRate, @totalFees, @discount, @netAmount, 'Pending', @paymentMethod,
                                         0, @createdAt, @updatedAt)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tableId", tableId);
                cmd.Parameters.AddWithValue("@playerName", session.TablePlayer.Trim());
                cmd.Parameters.AddWithValue("@startTime", session.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@endTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")); // نفترض أن الجلسة انتهت الآن
                cmd.Parameters.AddWithValue("@duration", durationSeconds);
                cmd.Parameters.AddWithValue("@hourlyRate", session.RatePerHour);
                cmd.Parameters.AddWithValue("@totalFees", totalFees);
                cmd.Parameters.AddWithValue("@discount", discount);
                cmd.Parameters.AddWithValue("@netAmount", netAmount);
                cmd.Parameters.AddWithValue("@paymentMethod", DBNull.Value); // يمكن تحديدها حسب السياق
                cmd.Parameters.AddWithValue("@createdAt", session.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                int rows = cmd.ExecuteNonQuery();
                Logger.Log($"✅ Session saved for {session.TableTitle}, Player: {session.TablePlayer}, Fees: {netAmount}");
                return rows > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ SaveSession: {ex.Message}");
                return false;
            }
        }

        // دالة مساعدة لجلب TableId من الاسم
        private int GetTableIdByName(string tableName)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT Id FROM GameTables WHERE TableName = @name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", tableName.Trim());
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableIdByName: {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> SaveSessionAsync(SessionCompletedEventArgs session, CancellationToken ct = default)
        {
            try
            {
                int tableId = await GetTableIdByNameAsync(session.TableTitle, ct);
                if (tableId <= 0)
                {
                    Logger.Log($"❌ SaveSessionAsync: Table '{session.TableTitle}' not found");
                    return false;
                }

                if (session.TimeInSecond <= 0 || session.RatePerHour <= 0 || string.IsNullOrWhiteSpace(session.TablePlayer))
                    return false;

                using (var dupConn = await OpenConnectionAsync(ct))
                using (var dupCmd = new SQLiteCommand("SELECT COUNT(*) FROM Sessions WHERE GameTableId=@tableId AND PlayerName=@playerName AND SessionStartTime=@startTime AND IsCancelled=0", dupConn))
                {
                    dupCmd.Parameters.AddWithValue("@tableId", tableId);
                    dupCmd.Parameters.AddWithValue("@playerName", session.TablePlayer.Trim());
                    dupCmd.Parameters.AddWithValue("@startTime", session.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var dupResult = await dupCmd.ExecuteScalarAsync(ct);
                    if (Convert.ToInt32(dupResult) > 0)
                    {
                        Logger.Log($"⚠️ SaveSessionAsync: duplicate session for table {tableId}");
                        return false;
                    }
                }

                int durationSeconds = session.TimeInSecond;

                decimal totalFees = Math.Round((decimal)durationSeconds / 3600 * session.RatePerHour, 2);
                decimal discount = 0;
                decimal netAmount = totalFees - discount;

                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    INSERT INTO Sessions
                                        (GameTableId, PlayerName, SessionStartTime, SessionEndTime, DurationSeconds,
                                         HourlyRate, TotalFees, DiscountAmount, NetAmount, PaymentStatus, PaymentMethod,
                                         IsCancelled, CreatedAt, UpdatedAt)
                                    VALUES
                                        (@tableId, @playerName, @startTime, @endTime, @duration,
                                         @hourlyRate, @totalFees, @discount, @netAmount, 'Pending', @paymentMethod,
                                         0, @createdAt, @updatedAt)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tableId", tableId);
                cmd.Parameters.AddWithValue("@playerName", session.TablePlayer.Trim());
                cmd.Parameters.AddWithValue("@startTime", session.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@endTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@duration", durationSeconds);
                cmd.Parameters.AddWithValue("@hourlyRate", session.RatePerHour);
                cmd.Parameters.AddWithValue("@totalFees", totalFees);
                cmd.Parameters.AddWithValue("@discount", discount);
                cmd.Parameters.AddWithValue("@netAmount", netAmount);
                cmd.Parameters.AddWithValue("@paymentMethod", DBNull.Value);
                cmd.Parameters.AddWithValue("@createdAt", session.SessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                int rows = await cmd.ExecuteNonQueryAsync(ct);
                Logger.Log($"✅ Session saved async for {session.TableTitle}, Player: {session.TablePlayer}");
                return rows > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ SaveSessionAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ SaveSessionAsync: {ex.Message}");
                return false;
            }
        }

        // دالة مساعدة غير متزامنة لجلب TableId
        private async Task<int> GetTableIdByNameAsync(string tableName, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT Id FROM GameTables WHERE TableName = @name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", tableName.Trim());
                var result = await cmd.ExecuteScalarAsync(ct);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch { return 0; }
        }

        public DataTable GetRecentSessions(int count = 100)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
            SELECT Id, GameTableId, PlayerName, SessionStartTime, SessionEndTime,
                   DurationSeconds, TotalFees, NetAmount, PaymentStatus
            FROM Sessions
            ORDER BY Id DESC
            LIMIT @count";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRecentSessions: {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetRecentSessionsAsync(int count = 100, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
            SELECT Id, GameTableId, PlayerName, SessionStartTime, SessionEndTime,
                   DurationSeconds, TotalFees, NetAmount, PaymentStatus
            FROM Sessions
            ORDER BY Id DESC
            LIMIT @count";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRecentSessionsAsync: {ex.Message}");
                return new DataTable();
            }
        }

        public DataTable GetSessionsByGameType(string gameType)
        {
            if (string.IsNullOrWhiteSpace(gameType))
                return new DataTable();

            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
            SELECT s.Id, s.GameTableId, s.PlayerName, s.SessionStartTime,
                   s.SessionEndTime, s.DurationSeconds, s.NetAmount, s.PaymentStatus,
                   gt.Name AS GameType
            FROM Sessions s
            INNER JOIN GameTables t ON s.GameTableId = t.Id
            INNER JOIN GameTypes gt ON t.GameTypeId = gt.Id
            WHERE gt.Name = @gameType
            ORDER BY s.Id DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@gameType", gameType.Trim());
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetSessionsByGameType: {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetSessionsByGameTypeAsync(string gameType, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(gameType))
                return new DataTable();

            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
            SELECT s.Id, s.GameTableId, s.PlayerName, s.SessionStartTime,
                   s.SessionEndTime, s.DurationSeconds, s.NetAmount, s.PaymentStatus,
                   gt.Name AS GameType
            FROM Sessions s
            INNER JOIN GameTables t ON s.GameTableId = t.Id
            INNER JOIN GameTypes gt ON t.GameTypeId = gt.Id
            WHERE gt.Name = @gameType
            ORDER BY s.Id DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@gameType", gameType.Trim());
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetSessionsByGameTypeAsync: {ex.Message}");
                return new DataTable();
            }
        }

        public bool IsSessionExists(int id) 
        { 
            try 
            { 
                using var conn = OpenConnection(); 
                const string sql = "SELECT 1 FROM Sessions WHERE Id=@id LIMIT 1"; 
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@id", id); 
                return cmd.ExecuteScalar() != null; 
            } catch 
            { 
                return false; 
            } 
        }

        // ─── WRITE (Async) ───
        public async Task<int> StartSessionAsync(SessionModel session, CancellationToken ct = default)
         => await Task.Run(() => StartSession(session), ct);

        public async Task<bool> EndSessionAsync(int sessionId, int userId, decimal discountAmount, string paymentMethod, decimal amountPaid, CancellationToken ct = default)
            => await Task.Run(() => EndSession(sessionId, userId, discountAmount, paymentMethod, amountPaid), ct);

        public async Task<bool> CancelSessionAsync(int sessionId, int canceledByUserId, string reason, CancellationToken ct = default)
            => await Task.Run(() => CancelSession(sessionId, canceledByUserId, reason), ct);

        public async Task<bool> UpdateSessionAsync(SessionModel session, CancellationToken ct = default)
            => await Task.Run(() => UpdateSession(session), ct);

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
            => await Task.Run(() => DeleteSession(id), ct);

        public async Task<bool> IsSessionExistsAsync(int id, CancellationToken ct = default)
            => await Task.Run(() => IsSessionExists(id), ct);

        /// <summary>
        /// حذف جميع الجلسات (غير متزامن) ⭐
        /// ⚠️ عملية حساسة — استخدم بحذر
        /// </summary>
        public async Task<bool> DeleteAllSessionsAsync(CancellationToken ct = default)
        {
            using var conn = await OpenConnectionAsync();
            using var transaction = conn.BeginTransaction();

            try
            {
                // نفس حماية النسخة العادية، حذف الكل ما يمسحش المدفوعة ولا اللي ليها سجل دفع
                using var cmd = new SQLiteCommand("DELETE FROM Sessions WHERE PaymentStatus<>'Paid' AND NOT EXISTS (SELECT 1 FROM Payments WHERE Payments.SessionId=Sessions.Id)", conn, transaction);
                int rows = await cmd.ExecuteNonQueryAsync();

                transaction.Commit();
                Logger.Log($"✅ Deleted {rows} sessions");
                return rows > 0;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error deleting sessions: {ex.Message}");
                return false;
            }
        }


        /// <summary>يجيب الطاولة وسعر ساعتها من رمز المحطة.</summary>
        public (int TableId, decimal HourlyRate)? GetTableByStation(string stationCode)
        {
            using var conn = OpenConnection();
            using var cmd = new SQLiteCommand(
                "SELECT Id, HourlyRate FROM GameTables WHERE StationCode=@code LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@code", stationCode);
            using var r = cmd.ExecuteReader();
            return r.Read() ? (r.GetInt32(0), Convert.ToDecimal(r.GetValue(1))) : null;
        }
        /// <summary>يجيب الجلسة المفتوحة على الطاولة إن وجدت.</summary>
        public SessionModel? GetOpenSession(int tableId)
        {
            using var conn = OpenConnection();
            using var cmd = new SQLiteCommand(
                "SELECT Id, PlayerName, SessionStartTime, HourlyRate FROM Sessions " +
                "WHERE GameTableId=@t AND SessionEndTime IS NULL AND IsCancelled=0 LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@t", tableId);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new SessionModel
            {
                Id = r.GetInt32(0),
                GameTableId = tableId,
                PlayerName = r.GetString(1),
                SessionStartTime = DateTime.Parse(r.GetString(2)),
                HourlyRate = Convert.ToDecimal(r.GetValue(3))
            };
        }
        /// <summary>هل توجد جلسة بهذا المعرف الخارجي؟</summary>
        public bool ExistsByExternalId(string externalId)
        {
            using var conn = OpenConnection();
            using var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Sessions WHERE ExternalId=@x", conn);
            cmd.Parameters.AddWithValue("@x", externalId);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        /// <summary>يجيب رقم الجلسة المعلقة بهذا المعرف الخارجي.</summary>
        public int GetPendingSessionId(string externalId)
        {
            using var conn = OpenConnection();
            using var cmd = new SQLiteCommand(
                "SELECT Id FROM Sessions WHERE ExternalId=@x AND PaymentStatus='Pending'", conn);
            cmd.Parameters.AddWithValue("@x", externalId);
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }
        /// <summary>تحصيل جلسة معلقة: الدفعة وتغيير الحالة في معاملة واحدة.</summary>
        public bool PayPendingSession(int sessionId, int userId, string paymentMethod)
        {
            try
            {
                using var conn = OpenConnection();
                using var tx = conn.BeginTransaction();

                using var pay = new SQLiteCommand(
                    "INSERT INTO Payments (PaidByUserId, SessionId, ReceiptNumber, Amount, PaymentMethod, Status, CreatedBy) " +
                    "SELECT @u, Id, @receipt, NetAmount, @m, 'Completed', @u FROM Sessions " +
                    "WHERE Id=@id AND PaymentStatus='Pending' AND IsCancelled=0", conn, tx);
                pay.Parameters.AddWithValue("@u", userId);
                pay.Parameters.AddWithValue("@id", sessionId);
                pay.Parameters.AddWithValue("@m", paymentMethod);
                pay.Parameters.AddWithValue("@receipt", $"REC-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid():N}");
                if (pay.ExecuteNonQuery() != 1) return false;

                using var mark = new SQLiteCommand(
                    "UPDATE Sessions SET PaymentStatus='Paid', PaymentMethod=@m, UpdatedBy=@u WHERE Id=@id", conn, tx);
                mark.Parameters.AddWithValue("@u", userId);
                mark.Parameters.AddWithValue("@id", sessionId);
                mark.Parameters.AddWithValue("@m", paymentMethod);
                mark.ExecuteNonQuery();

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                Logger.Log($"PayPendingSession: {ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS ───
        //جلسة جديدة بسعر ساعة صفر أو سالب ما تتسجلش
        private static bool ValidateSession(SessionModel s) => s != null && s.GameTableId > 0 && !string.IsNullOrWhiteSpace(s.PlayerName) && s.HourlyRate > 0;

        private static SessionModel MapSession(DbDataReader r) => new() 
        { 
            Id = r.GetInt32(r.GetOrdinal("Id")),
            GameTableId = r.GetInt32(r.GetOrdinal("GameTableId")),
            PlayerId = r.IsDBNull(r.GetOrdinal("PlayerId")) ? null : r.GetInt32(r.GetOrdinal("PlayerId")),
            PlayerName = r.GetString(r.GetOrdinal("PlayerName")),
            SessionStartTime = DateTime.Parse(r.GetString(r.GetOrdinal("SessionStartTime"))),
            SessionEndTime = r.IsDBNull(r.GetOrdinal("SessionEndTime")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("SessionEndTime"))),
            DurationSeconds = r.GetInt32(r.GetOrdinal("DurationSeconds")), 
            HourlyRate = r.GetDecimal(r.GetOrdinal("HourlyRate")), 
            TotalFees = r.GetDecimal(r.GetOrdinal("TotalFees")), 
            DiscountAmount = r.GetDecimal(r.GetOrdinal("DiscountAmount")), 
            NetAmount = r.GetDecimal(r.GetOrdinal("NetAmount")), 
            PaymentStatus = r.GetString(r.GetOrdinal("PaymentStatus")), 
            PaymentMethod = r.IsDBNull(r.GetOrdinal("PaymentMethod")) ? null : r.GetString(r.GetOrdinal("PaymentMethod")), 
            Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes")), 
            IsCancelled = r.GetBoolean(r.GetOrdinal("IsCancelled")), 
            CanceledAt = r.IsDBNull(r.GetOrdinal("CanceledAt")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("CanceledAt"))),
            CanceledByUserId = r.IsDBNull(r.GetOrdinal("CanceledByUserId")) ? null : r.GetInt32(r.GetOrdinal("CanceledByUserId")),
            UpdatedBy = r.IsDBNull(r.GetOrdinal("UpdatedBy")) ? null : r.GetInt32(r.GetOrdinal("UpdatedBy")),
            CancellationReason = r.IsDBNull(r.GetOrdinal("CancellationReason")) ? null : r.GetString(r.GetOrdinal("CancellationReason")),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))), 
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt"))) 
        };

        private static void BindSession(SQLiteCommand cmd, SessionModel s) 
        { 
            cmd.Parameters.AddWithValue("@tableId", s.GameTableId); 
            cmd.Parameters.AddWithValue("@playerId", (object?)s.PlayerId ?? DBNull.Value); 
            cmd.Parameters.AddWithValue("@playerName", s.PlayerName.Trim()); 
            cmd.Parameters.AddWithValue("@startTime", s.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss")); 
            cmd.Parameters.AddWithValue("@hourlyRate", s.HourlyRate); 
            cmd.Parameters.AddWithValue("@notes", (object?)s.Notes ?? DBNull.Value); 
        }
    }
}