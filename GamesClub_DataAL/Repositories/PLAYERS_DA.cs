using GamesClub_DataAL.Core;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using GamesClubShared.Validators;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClub_DataAL.Repositories
{
    /// <summary>
    /// طبقة الوصول للبيانات الخاصة باللاعبين.
    /// تطبق IPlayerRepository مع دعم Sync و Async.
    /// </summary>
    public sealed class PLAYERS_DA : DbUtilities, IPlayerRepository
    {

        // ✅ 1. إضافة حقل Lazy لضمان التهيئة مرة واحدة فقط
        private readonly Lazy<object> _ensureTableCreated;

        // ══════════════════════════════════════
        // Constructor
        // ══════════════════════════════════════
        public PLAYERS_DA()
        {
            // ✅ تهيئة الدالة Lazy: سيتم تنفيذ InitPlayersDatabase() فقط عند أول استدعاء لـ EnsureTableExists()
            _ensureTableCreated = new Lazy<object>(() =>
            {
                InitPlayersDatabase();
                return new object();
            });
        }

        // ✅ 2. دالة مساعدة لتفعيل التهيئة
        private void EnsureTableExists() => _ = _ensureTableCreated.Value;

        // ══════════════════════════════════════
        // INIT
        // ══════════════════════════════════════
        public void InitPlayersDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {             
                // جدول Players (الجدول الفرعي)
                const string sqlPlayers = @" CREATE TABLE IF NOT EXISTS Players (
                                                PlayerId            INTEGER PRIMARY KEY AUTOINCREMENT,
                                                PlayerName          TEXT NOT NULL UNIQUE,
                                                PhoneNumber         TEXT UNIQUE,
                                                Email               TEXT UNIQUE,
                                                TotalSessions       INTEGER NOT NULL DEFAULT 0,
                                                TotalSpent          REAL NOT NULL DEFAULT 0.0,
                                                IsRegular           INTEGER NOT NULL DEFAULT 0,
                                                DiscountPercentage  REAL NOT NULL DEFAULT 0.0,
                                                PreferredGameTypeId INTEGER REFERENCES GameTypes(Id),
                                                PreferredTableId    INTEGER REFERENCES GameTables(Id),
                                                IsActive            INTEGER NOT NULL DEFAULT 1,
                                                CreatedAt           TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                                LastSessionDate     TEXT,
                                                UpdatedAt           TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                                Notes               TEXT,
                                                ProfileImage        BLOB
                                            );

                                            CREATE INDEX IF NOT EXISTS idx_players_name ON Players(PlayerName);
                                            CREATE INDEX IF NOT EXISTS idx_players_phone ON Players(PhoneNumber);
                                            CREATE INDEX IF NOT EXISTS idx_players_email ON Players(Email);
                                            CREATE INDEX IF NOT EXISTS idx_players_active ON Players(IsActive);";


                // ✅ تنفيذ الأوامر بالتسلسل الصحيح
                using var cmd = new SQLiteCommand(sqlPlayers, conn, transaction);
                cmd.ExecuteNonQuery();
             
                // ترقية قاعدة البيانات القديمة إذا كان عمود الصورة غير موجود
                var hasProfileImage = false;
                cmd.CommandText = "PRAGMA table_info(Players);";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (string.Equals(
                                reader["name"]?.ToString(),
                                "ProfileImage",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            hasProfileImage = true;
                            break;
                        }
                    }
                }

                if (!hasProfileImage)
                {
                    cmd.CommandText = "ALTER TABLE Players ADD COLUMN ProfileImage BLOB;";
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                Logger.Log("✅ Players table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing players table: {ex.Message}");
                throw;
            }
        }

        // ══════════════════════════════════════
        // READ (Sync)
        // ══════════════════════════════════════
        public PlayerModel? GetPlayerById(int playerId)
        {
            EnsureTableExists(); // ✅ أول سطر
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                           PreferredGameTypeId, PreferredTableId, IsActive,
                                           CreatedAt, LastSessionDate, UpdatedAt, Notes, ProfileImage
                                    FROM Players
                                    WHERE PlayerId = @id
                                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapPlayer(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayerById({playerId}): {ex.Message}");
                return null;
            }
        }

        public PlayerModel? GetPlayerByName(string playerName)
        {
            EnsureTableExists(); // ✅

            if (string.IsNullOrWhiteSpace(playerName)) return null;

            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                           PreferredGameTypeId, PreferredTableId, IsActive,
                                           CreatedAt, LastSessionDate, UpdatedAt, Notes, ProfileImage
                                    FROM Players
                                    WHERE PlayerName = @name
                                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapPlayer(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayerByName({playerName}): {ex.Message}");
                return null;
            }
        }

        public DataTable GetAllPlayers()
        {
            EnsureTableExists(); // ✅

            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @" SELECT p.PlayerId, p.PlayerName, p.PhoneNumber, p.Email,
                                   p.TotalSessions, p.TotalSpent, p.IsRegular, p.DiscountPercentage,
                                   p.PreferredGameTypeId, p.PreferredTableId, p.IsActive,
                                   p.CreatedAt, p.LastSessionDate, p.UpdatedAt, p.Notes, p.ProfileImage,
                                   gt.Name AS PreferredGameType,
                                   CASE p.IsActive WHEN 1 THEN 'نشط' ELSE 'غير نشط' END AS Status
                            FROM Players p
                            LEFT JOIN GameTypes gt ON gt.Id = p.PreferredGameTypeId
                            ORDER BY p.PlayerName";

                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllPlayers: {ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════
        // READ (Async) - مع CancellationToken
        // ══════════════════════════════════════
        public async Task<PlayerModel?> GetPlayerByIdAsync(int playerId, CancellationToken ct = default)
        {
            EnsureTableExists(); // ✅

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @" SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                           PreferredGameTypeId, PreferredTableId, IsActive,
                                           CreatedAt, LastSessionDate, UpdatedAt, Notes, ProfileImage
                                    FROM Players
                                    WHERE PlayerId = @id
                                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                using var reader = await cmd.ExecuteReaderAsync(ct);

                return reader.Read() ? MapPlayer(reader) : null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log($"⚠️ GetPlayerByIdAsync({playerId}) cancelled");
                return null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayerByIdAsync({playerId}): {ex.Message}");
                return null;
            }
        }

        public async Task<PlayerModel?> GetPlayerByNameAsync(string playerName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return null;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @" SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                           PreferredGameTypeId, PreferredTableId, IsActive,
                                           CreatedAt, LastSessionDate, UpdatedAt, Notes, ProfileImage
                                    FROM Players
                                    WHERE PlayerName = @name
                                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                using var reader = await cmd.ExecuteReaderAsync(ct);

                return reader.Read() ? MapPlayer(reader) : null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log($"⚠️ GetPlayerByNameAsync({playerName}) cancelled");
                return null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayerByNameAsync({playerName}): {ex.Message}");
                return null;
            }
        }

        public async Task<DataTable> GetAllPlayersAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @" SELECT p.PlayerId, p.PlayerName, p.PhoneNumber, p.Email,
                                   p.TotalSessions, p.TotalSpent, p.IsRegular, p.DiscountPercentage,
                                   p.PreferredGameTypeId, p.PreferredTableId, p.IsActive,
                                   p.CreatedAt, p.LastSessionDate, p.UpdatedAt, p.Notes, p.ProfileImage,
                                   gt.Name AS PreferredGameType,
                                   CASE p.IsActive WHEN 1 THEN 'نشط' ELSE 'غير نشط' END AS Status
                            FROM Players p
                            LEFT JOIN GameTypes gt ON gt.Id = p.PreferredGameTypeId
                            ORDER BY p.PlayerName";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ GetAllPlayersAsync cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllPlayersAsync: {ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════
        // WRITE (Sync) - تعيد الـ ID الجديد
        // ══════════════════════════════════════
        public int AddPlayer(PlayerModel player)
        {
            EnsureTableExists(); // ✅ هذا السطر الحاسم

            if (!ValidatePlayer(player)) return -1;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO Players
                                        (PlayerName, PhoneNumber, Email,
                                         TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                         PreferredGameTypeId, PreferredTableId, IsActive,
                                         LastSessionDate, Notes, ProfileImage)
                                    VALUES
                                        (@name, @phone, @email,
                                         @sessions, @spent, @regular, @discount,
                                         @gameType, @table, @active,
                                         @lastSession, @notes, @profileImage);
                                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPlayer(cmd, player);

                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddPlayer: {ex.Message}");
                return -1;
            }
        }

        public bool UpdatePlayer(PlayerModel player)
        {
            EnsureTableExists(); // ✅

            if (!ValidatePlayer(player) || player.PlayerId <= 0) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    UPDATE Players SET
                                        PlayerName          = @name,
                                        PhoneNumber         = @phone,
                                        Email               = @email,
                                        TotalSessions       = @sessions,
                                        TotalSpent          = @spent,
                                        IsRegular           = @regular,
                                        DiscountPercentage  = @discount,
                                        PreferredGameTypeId = @gameType,
                                        PreferredTableId    = @table,
                                        IsActive            = @active,
                                        LastSessionDate     = @lastSession,
                                        Notes               = @notes,
                                        UpdatedAt           = strftime('%Y-%m-%d %H:%M:%S','now','localtime'),
                                        ProfileImage        = @profileImage
                                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", player.PlayerId);
                BindPlayer(cmd, player);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePlayer({player.PlayerId}): {ex.Message}");
                return false;
            }
        }

        public bool DeactivatePlayer(int playerId)
        {
            EnsureTableExists(); // ✅

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    UPDATE Players
                                    SET IsActive = 0,
                                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeactivatePlayer({playerId}): {ex.Message}");
                return false;
            }
        }

        public bool DeletePlayer(int playerId)
        {
            EnsureTableExists(); // ✅

            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM Players WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeletePlayer({playerId}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // WRITE (Async) - مع CancellationToken
        // ══════════════════════════════════════
        public async Task<int> AddPlayerAsync(PlayerModel player, CancellationToken ct = default)
        {
            EnsureTableExists(); // ✅

            if (!ValidatePlayer(player)) return -1;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    INSERT INTO Players
                                        (PlayerName, PhoneNumber, Email,
                                         TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                         PreferredGameTypeId, PreferredTableId, IsActive,
                                         LastSessionDate, Notes, ProfileImage)
                                    VALUES
                                        (@name, @phone, @email,
                                         @sessions, @spent, @regular, @discount,
                                         @gameType, @table, @active,
                                         @lastSession, @notes, @profileImage);
                                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPlayer(cmd, player);

                var result = await cmd.ExecuteScalarAsync(ct);
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ AddPlayerAsync cancelled");
                return -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddPlayerAsync: {ex.Message}");
                return -1;
            }
        }

        public async Task<bool> UpdatePlayerAsync(PlayerModel player, CancellationToken ct = default)
        {
            if (!ValidatePlayer(player) || player.PlayerId <= 0) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    UPDATE Players SET
                                        PlayerName          = @name,
                                        PhoneNumber         = @phone,
                                        Email               = @email,
                                        TotalSessions       = @sessions,
                                        TotalSpent          = @spent,
                                        IsRegular           = @regular,
                                        DiscountPercentage  = @discount,
                                        PreferredGameTypeId = @gameType,
                                        PreferredTableId    = @table,
                                        IsActive            = @active,
                                        LastSessionDate     = @lastSession,
                                        Notes               = @notes,
                                        UpdatedAt           = strftime('%Y-%m-%d %H:%M:%S','now','localtime'),
                                        ProfileImage        = @profileImage
                                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", player.PlayerId);
                BindPlayer(cmd, player);

                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ UpdatePlayerAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePlayerAsync({player.PlayerId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeactivatePlayerAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    UPDATE Players
                                    SET IsActive = 0,
                                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ DeactivatePlayerAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeactivatePlayerAsync({playerId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeletePlayerAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM Players WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ DeletePlayerAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeletePlayerAsync({playerId}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // EXISTS (Sync)
        // ══════════════════════════════════════
        public bool IsPlayerExists(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM Players WHERE PlayerId = @id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return cmd.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsPlayerExists({playerId}): {ex.Message}");
                return false;
            }
        }

        public bool IsPlayerExists(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM Players WHERE PlayerName = @name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                return cmd.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsPlayerExists({playerName}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // EXISTS (Async) - مع CancellationToken
        // ══════════════════════════════════════
        public async Task<bool> IsPlayerExistsAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM Players WHERE PlayerId = @id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ IsPlayerExistsAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsPlayerExistsAsync({playerId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> IsPlayerExistsAsync(string playerName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM Players WHERE PlayerName = @name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ IsPlayerExistsAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsPlayerExistsAsync({playerName}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // دوال مساعدة إضافية (لتحديث آخر جلسة)
        // ══════════════════════════════════════
        public bool UpdatePlayerLastSession(int playerId, DateTime lastSessionDate)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    UPDATE Players SET
                                        LastSessionDate = @lastSession,
                                        TotalSessions = TotalSessions + 1,
                                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@lastSession", lastSessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@id", playerId);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePlayerLastSession({playerId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdatePlayerLastSessionAsync(int playerId, DateTime lastSessionDate, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    UPDATE Players SET
                                        LastSessionDate = @lastSession,
                                        TotalSessions = TotalSessions + 1,
                                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@lastSession", lastSessionDate.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@id", playerId);

                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ UpdatePlayerLastSessionAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePlayerLastSessionAsync({playerId}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // دوال للتقارير والإحصائيات
        // ══════════════════════════════════════

        /// <summary>
        /// جلب أفضل N لاعب حسب إجمالي الإنفاق (TotalSpent)
        /// </summary>
        public DataTable GetTopPlayers(int count)
        {
            if (count <= 0) count = 10; // قيمة افتراضية

            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular,
                                           LastSessionDate, IsActive,
                                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                                    FROM Players
                                    WHERE IsActive = 1
                                    ORDER BY TotalSpent DESC
                                    LIMIT @count";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTopPlayers({count}): {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب أفضل N لاعب حسب إجمالي الإنفاق (نسخة غير متزامنة)
        /// </summary>
        public async Task<DataTable> GetTopPlayersAsync(int count, CancellationToken ct = default)
        {
            if (count <= 0) count = 10;

            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular,
                                           LastSessionDate, IsActive,
                                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                                    FROM Players
                                    WHERE IsActive = 1
                                    ORDER BY TotalSpent DESC
                                    LIMIT @count";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ GetTopPlayersAsync cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTopPlayersAsync: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب اللاعبين الدائمين (IsRegular = true)
        /// </summary>
        public DataTable GetRegularPlayers()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, DiscountPercentage,
                                           LastSessionDate, IsActive,
                                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                                    FROM Players
                                    WHERE IsRegular = 1
                                    ORDER BY TotalSpent DESC";

                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRegularPlayers: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب اللاعبين الدائمين (نسخة غير متزامنة)
        /// </summary>
        public async Task<DataTable> GetRegularPlayersAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, DiscountPercentage,
                                           LastSessionDate, IsActive,
                                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                                    FROM Players
                                    WHERE IsRegular = 1
                                    ORDER BY TotalSpent DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ GetRegularPlayersAsync cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRegularPlayersAsync: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب اللاعبين حسب نوع اللعبة المفضل
        /// </summary>
        public DataTable GetPlayersByGameType(int gameTypeId)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular,
                                           LastSessionDate, IsActive,
                                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                                    FROM Players
                                    WHERE PreferredGameTypeId = @gameTypeId
                                    ORDER BY TotalSpent DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@gameTypeId", gameTypeId);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayersByGameType({gameTypeId}): {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب اللاعبين حسب نوع اللعبة المفضل (نسخة غير متزامنة)
        /// </summary>
        public async Task<DataTable> GetPlayersByGameTypeAsync(int gameTypeId, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    SELECT PlayerId, PlayerName, PhoneNumber, Email,
                                           TotalSessions, TotalSpent, IsRegular,
                                           LastSessionDate, IsActive,
                                           CASE IsActive WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status
                                    FROM Players
                                    WHERE PreferredGameTypeId = @gameTypeId
                                    ORDER BY TotalSpent DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@gameTypeId", gameTypeId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ GetPlayersByGameTypeAsync cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayersByGameTypeAsync: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// تحديث إحصائيات اللاعب (TotalSessions و TotalSpent) بناءً على جلساته في جدول Sessions
        /// يقوم بحساب مجموع الجلسات وإجمالي الإنفاق من جلسات اللاعب المنتهية والمدفوعة
        /// </summary>
        public bool UpdatePlayerStatistics(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                using var transaction = conn.BeginTransaction();

                try
                {
                    // استعلام حساب الإحصائيات من جدول Sessions
                    const string calcSql = @"
                                            SELECT
                                                COUNT(*) AS TotalSessions,
                                                COALESCE(SUM(NetAmount), 0) AS TotalSpent
                                            FROM Sessions
                                            WHERE PlayerId = @playerId
                                              AND IsCancelled = 0
                                              AND PaymentStatus = 'Paid'";

                    int totalSessions = 0;
                    decimal totalSpent = 0;

                    using var calcCmd = new SQLiteCommand(calcSql, conn, transaction);
                    calcCmd.Parameters.AddWithValue("@playerId", playerId);
                    using var reader = calcCmd.ExecuteReader();
                    if (reader.Read())
                    {
                        totalSessions = reader.GetInt32(reader.GetOrdinal("TotalSessions"));
                        totalSpent = reader.GetDecimal(reader.GetOrdinal("TotalSpent"));
                    }

                    // تحديث جدول Players
                    const string updateSql = @"
                                                UPDATE Players
                                                SET TotalSessions = @sessions,
                                                    TotalSpent = @spent,
                                                    UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                                WHERE PlayerId = @id";

                    using var updateCmd = new SQLiteCommand(updateSql, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@sessions", totalSessions);
                    updateCmd.Parameters.AddWithValue("@spent", totalSpent);
                    updateCmd.Parameters.AddWithValue("@id", playerId);

                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    transaction.Commit();

                    return rowsAffected > 0;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePlayerStatistics({playerId}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// تحديث إحصائيات اللاعب (نسخة غير متزامنة)
        /// </summary>
        public async Task<bool> UpdatePlayerStatisticsAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                using var transaction = conn.BeginTransaction();

                try
                {
                    // استعلام حساب الإحصائيات من جدول Sessions
                    const string calcSql = @"
                                            SELECT
                                                COUNT(*) AS TotalSessions,
                                                COALESCE(SUM(NetAmount), 0) AS TotalSpent
                                            FROM Sessions
                                            WHERE PlayerId = @playerId
                                              AND IsCancelled = 0
                                              AND PaymentStatus = 'Paid'";

                    int totalSessions = 0;
                    decimal totalSpent = 0;

                    using var calcCmd = new SQLiteCommand(calcSql, conn, transaction);
                    calcCmd.Parameters.AddWithValue("@playerId", playerId);
                    using var reader = await calcCmd.ExecuteReaderAsync(ct);
                    if (reader.Read())
                    {
                        totalSessions = reader.GetInt32(reader.GetOrdinal("TotalSessions"));
                        totalSpent = reader.GetDecimal(reader.GetOrdinal("TotalSpent"));
                    }

                    // تحديث جدول Players
                    const string updateSql = @"
                                                UPDATE Players
                                                SET TotalSessions = @sessions,
                                                    TotalSpent = @spent,
                                                    UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                                                WHERE PlayerId = @id";

                    using var updateCmd = new SQLiteCommand(updateSql, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@sessions", totalSessions);
                    updateCmd.Parameters.AddWithValue("@spent", totalSpent);
                    updateCmd.Parameters.AddWithValue("@id", playerId);

                    int rowsAffected = await updateCmd.ExecuteNonQueryAsync(ct);
                    transaction.Commit();

                    return rowsAffected > 0;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ UpdatePlayerStatisticsAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdatePlayerStatisticsAsync({playerId}): {ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // PRIVATE HELPERS (Static - Internal)
        // ══════════════════════════════════════

        private static bool ValidatePlayer(PlayerModel p) => PlayerValidator.IsValid(p);

        // ★ استخدام DbDataReader لتجنب خطأ CS1503
        private static PlayerModel MapPlayer(DbDataReader r) => new()
        {
            PlayerId = r.GetInt32(r.GetOrdinal("PlayerId")),
            PlayerName = r.GetString(r.GetOrdinal("PlayerName")),
            PhoneNumber = r.IsDBNull(r.GetOrdinal("PhoneNumber")) ? null : r.GetString(r.GetOrdinal("PhoneNumber")),
            Email = r.IsDBNull(r.GetOrdinal("Email")) ? null : r.GetString(r.GetOrdinal("Email")),
            TotalSessions = r.GetInt32(r.GetOrdinal("TotalSessions")),
            TotalSpent = r.GetDecimal(r.GetOrdinal("TotalSpent")),
            IsRegular = r.GetBoolean(r.GetOrdinal("IsRegular")),
            DiscountPercentage = r.GetDouble(r.GetOrdinal("DiscountPercentage")),
            PreferredGameTypeId = r.IsDBNull(r.GetOrdinal("PreferredGameTypeId")) ? null : r.GetInt32(r.GetOrdinal("PreferredGameTypeId")),
            PreferredTableId = r.IsDBNull(r.GetOrdinal("PreferredTableId")) ? null : r.GetInt32(r.GetOrdinal("PreferredTableId")),
            IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
            LastSessionDate = r.IsDBNull(r.GetOrdinal("LastSessionDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("LastSessionDate"))),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt"))),
            Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes")),
            ProfileImage = r.IsDBNull(r.GetOrdinal("ProfileImage")) ? null : (byte[])r["ProfileImage"]
        };

        private static void BindPlayer(SQLiteCommand cmd, PlayerModel p)
        {
            cmd.Parameters.AddWithValue("@name", p.PlayerName.Trim());
            cmd.Parameters.AddWithValue("@phone", (object?)p.PhoneNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object?)p.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@sessions", p.TotalSessions);
            cmd.Parameters.AddWithValue("@spent", p.TotalSpent);
            cmd.Parameters.AddWithValue("@regular", p.IsRegular ? 1 : 0);
            cmd.Parameters.AddWithValue("@discount", p.DiscountPercentage);
            cmd.Parameters.AddWithValue("@gameType", (object?)p.PreferredGameTypeId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@table", (object?)p.PreferredTableId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@active", p.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@lastSession", (object?)p.LastSessionDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@notes", (object?)p.Notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@profileImage", (object?)p.ProfileImage ?? DBNull.Value);
        }
    }
}