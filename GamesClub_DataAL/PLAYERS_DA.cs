
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using GamesClubShared;

namespace GamesClub_DataAL
{
    /// <summary>
    /// طبقة الوصول للبيانات الخاصة باللاعبين.
    /// ترث DbUtilities للحصول على OpenConnection مشتركة.
    /// </summary>
    public sealed class PLAYERS_DA : DbUtilities
    {      
        /// <summary>
        /// إنشاء جدول المستخدمين
        /// </summary>
        public void InitPlayersDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" 
                                    CREATE TABLE IF NOT EXISTS Players (
                                        PlayerId            INTEGER PRIMARY KEY AUTOINCREMENT,
                                        PlayerName          TEXT    NOT NULL UNIQUE,
                                        PhoneNumber         TEXT    UNIQUE,
                                        Email               TEXT    UNIQUE,
                                        TotalSessions       INTEGER NOT NULL DEFAULT 0,
                                        TotalSpent          REAL    NOT NULL DEFAULT 0.0,
                                        IsRegular           INTEGER NOT NULL DEFAULT 0,
                                        DiscountPercentage  REAL    NOT NULL DEFAULT 0.0,
                                        PreferredGameTypeId INTEGER REFERENCES GameTypes(Id),
                                        PreferredTableId    INTEGER REFERENCES GameTables(Id),
                                        IsActive            INTEGER NOT NULL DEFAULT 1,
                                        CreatedAt           TEXT    NOT NULL
                                                            DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        LastSessionDate     TEXT,
                                        UpdatedAt           TEXT    NOT NULL
                                                            DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        Notes               TEXT
                                    );

                                    CREATE INDEX IF NOT EXISTS idx_players_name   ON Players(PlayerName);
                                    CREATE INDEX IF NOT EXISTS idx_players_phone  ON Players(PhoneNumber);
                                    CREATE INDEX IF NOT EXISTS idx_players_email  ON Players(Email);
                                    CREATE INDEX IF NOT EXISTS idx_players_active ON Players(IsActive);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ Players table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing players table: {ex.Message}");
                throw;
            }
        }

        // ══════════════════════════════════════════
        // READ
        // ══════════════════════════════════════════
        /// <summary>
        /// جلب لاعب بالـ ID — يرجع null إن لم يوجد
        /// ✅ بديل دالة الـ 15 ref
        /// </summary>
     
        public PlayerModel? GetPlayerById(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                // ✅ أعمدة صريحة بدل SELECT *
                const string sql = @"
                    SELECT  PlayerId, PlayerName, PhoneNumber, Email,
                            TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                            PreferredGameTypeId, PreferredTableId, IsActive,
                            CreatedAt, LastSessionDate, UpdatedAt, Notes
                    FROM    Players
                    WHERE   PlayerId = @id
                    LIMIT   1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapPlayer(reader) : null;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ GetPlayerById({playerId}): {ex.Message}");
                return null;
            }
        }        

        public static bool GitPlayerByID(int PlayerId, ref string PlayerName, ref string PhoneNumber, ref string Email, ref int TotalSessions, ref decimal TotalSpent, ref bool IsRegular, ref double DiscountPercentage, ref int PreferredGameTypeId, ref int PreferredTableId, ref bool IsActive, ref DateTime CreatedAt, ref DateTime LastSessionDate, ref DateTime UpdatedAt, ref string Notes)
        {
            bool IsFound = false;
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT * FROM Players WHERE PlayerId = @PlayerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerId", PlayerId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    PlayerName = (string)reader["PlayerName"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    Email = (string)reader["Email"];
                    TotalSessions = (int)reader["TotalSessions"];
                    TotalSpent = (decimal)reader["TotalSpent"];
                    IsRegular = (bool)reader["IsRegular"];
                    DiscountPercentage = (double)reader["DiscountPercentage"];
                    PreferredGameTypeId = (int)reader["PreferredGameTypeId"];
                    PreferredTableId = (int)reader["PreferredTableId"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
                    LastSessionDate = (DateTime)reader["LastSessionDate"];
                    UpdatedAt = (DateTime)reader["UpdatedAt"];
                    Notes = (string)reader["Notes"];
                    IsFound = true;
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting player by ID: {ex.Message}");
                IsFound = false;
            }
            return IsFound;
        }

        /// <summary>
        /// جلب لاعب بالاسم
        /// </summary>
        public PlayerModel? GetPlayerByName(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return null;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT  PlayerId, PlayerName, PhoneNumber, Email,
                            TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                            PreferredGameTypeId, PreferredTableId, IsActive,
                            CreatedAt, LastSessionDate, UpdatedAt, Notes
                    FROM    Players
                    WHERE   PlayerName = @name
                    LIMIT   1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapPlayer(reader) : null;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ GetPlayerByName: {ex.Message}");
                return null;
            }
        }

        public static bool GetPlayerByName(string PlayerName, ref int PlayerId, ref string PhoneNumber, ref string Email, ref int TotalSessions, ref decimal TotalSpent, ref bool IsRegular, ref double DiscountPercentage, ref int PreferredGameTypeId, ref int PreferredTableId, ref bool IsActive, ref DateTime CreatedAt, ref DateTime LastSessionDate, ref DateTime UpdatedAt, ref string Notes)
        {
            bool IsFound = false;
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT * FROM Players WHERE PlayerName = @PlayerName";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerName", PlayerName);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    PlayerId = (int)reader["PlayerId"];
                    PhoneNumber = (string)reader["PhoneNumber"];
                    Email = (string)reader["Email"];
                    TotalSessions = (int)reader["TotalSessions"];
                    TotalSpent = (decimal)reader["TotalSpent"];
                    IsRegular = (bool)reader["IsRegular"];
                    DiscountPercentage = (double)reader["DiscountPercentage"];
                    PreferredGameTypeId = (int)reader["PreferredGameTypeId"];
                    PreferredTableId = (int)reader["PreferredTableId"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedAt = (DateTime)reader["CreatedAt"];
                    LastSessionDate = (DateTime)reader["LastSessionDate"];
                    UpdatedAt = (DateTime)reader["UpdatedAt"];
                    Notes = (string)reader["Notes"];
                    IsFound = true;
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting player by name: {ex.Message}");
                IsFound = false;
            }
            return IsFound;
        }

        /// <summary>
        /// إضافة مستخدم جديد - متزامن — محمي من SQL Injection
        /// </summary>
        public static int AddNewPlayer(string PlayerName, string PhoneNumber, string Email, int TotalSessions, decimal TotalSpent, bool IsRegular, double DiscountPercentage, int PreferredGameTypeId, int PreferredTableId, bool IsActive, DateTime CreatedAt, DateTime LastSessionDate, DateTime UpdatedAt, string Notes)
        {
            //if (!ValidateUserInput(username, password))
            //    return false;

            int PlayerID = -1;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO Players (PlayerName, PhoneNumber, Email, TotalSessions, TotalSpent, IsRegular, DiscountPercentage, PreferredGameTypeId, PreferredTable, IsActive, CreatedAt, LastSessionDate, UpdatedAt, Notes)
                                    VALUES (@PlayerName, @PhoneNumber, @Email, @TotalSessions, @TotalSpent, @IsRegular, @DiscountPercentage, @PreferredGameTypeId, @PreferredTableId, @IsActive, @CreatedAt, @LastSessionDate, @UpdatedAt, @Notes);
                                    last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerName", PlayerName.Trim());
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@TotalSessions", TotalSessions);
                cmd.Parameters.AddWithValue("@TotalSpent", TotalSpent);
                cmd.Parameters.AddWithValue("@IsRegular", IsRegular);
                cmd.Parameters.AddWithValue("@DiscountPercentage", DiscountPercentage);
                cmd.Parameters.AddWithValue("@PreferredGameTypeId", PreferredGameTypeId);
                cmd.Parameters.AddWithValue("@PreferredTableId", PreferredTableId);
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                cmd.Parameters.AddWithValue("@LastSessionDate", LastSessionDate);
                cmd.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);
                cmd.Parameters.AddWithValue("@Notes", Notes ?? (object)DBNull.Value);


                object Result = cmd.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int insertedID))
                {
                    PlayerID = insertedID;
                }

                return PlayerID;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding player: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// إضافة مستخدم جديد (غير متزامن) ⭐
        /// </summary>

        // ══════════════════════════════════════════
        // WRITE
        // ══════════════════════════════════════════

        /// <summary>
        /// إضافة لاعب جديد — يرجع الـ ID الجديد أو -1 عند الفشل
        /// ✅ last_insert_rowid() بديل Scope_Identity()
        /// ✅ PhoneNumber بدون تشفير
        /// ✅ CreatedAt/UpdatedAt تضبطها قاعدة البيانات
        /// </summary>
        public int AddPlayer(PlayerModel player)
        {
            if (!ValidatePlayer(player)) return -1;
            try
            {
                using var conn = OpenConnection();
                using var tx = conn.BeginTransaction();
                try
                {
                    const string sql = @"
                        INSERT INTO Players
                            (PlayerName, PhoneNumber, Email,
                             TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                             PreferredGameTypeId, PreferredTableId, IsActive,
                             LastSessionDate, Notes)
                        VALUES
                            (@name, @phone, @email,
                             @sessions, @spent, @regular, @discount,
                             @gameType, @table, @active,
                             @lastSession, @notes);
                        SELECT last_insert_rowid();";   // ✅ SQLite — مش Scope_Identity

                    using var cmd = new SQLiteCommand(sql, conn, tx);
                    BindPlayer(cmd, player);

                    var result = cmd.ExecuteScalar();
                    tx.Commit();

                    return result is long id ? (int)id : -1;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ AddPlayer: {ex.Message}");
                return -1;
            }
        }

    


        /// <summary>
        /// تحديث بيانات لاعب
        /// ✅ UpdatedAt تلقائي من قاعدة البيانات
        /// </summary>
        public bool UpdatePlayer(PlayerModel player)
        {
            if (!ValidatePlayer(player)) return false;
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
                        UpdatedAt           = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", player.PlayerId);
                BindPlayer(cmd, player);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ UpdatePlayer({player.PlayerId}): {ex.Message}");
                return false;
            }
        }

        public static bool UpdatePlayer(int PlayerId, string PlayerName, string PhoneNumber, string Email, int TotalSessions, decimal TotalSpent, bool IsRegular, double DiscountPercentage, int PreferredGameTypeId, int PreferredTableId, bool IsActive, DateTime CreatedAt, DateTime LastSessionDate, DateTime UpdatedAt, string Notes)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    UPDATE Players
                                    SET PlayerName = @PlayerName,
                                        PhoneNumber = @PhoneNumber,
                                        Email = @Email,
                                        TotalSessions = @TotalSessions,
                                        TotalSpent = @TotalSpent,
                                        IsRegular = @IsRegular,
                                        DiscountPercentage = @DiscountPercentage,
                                        PreferredGameTypeId = @PreferredGameTypeId,
                                        PreferredTableId = @PreferredTableId,
                                        IsActive = @IsActive,
                                        CreatedAt = @CreatedAt,
                                        LastSessionDate = @LastSessionDate,
                                        UpdatedAt = @UpdatedAt,
                                        Notes = @Notes
                                    WHERE PlayerId = @PlayerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerId", PlayerId);
                cmd.Parameters.AddWithValue("@PlayerName", PlayerName.Trim());
                cmd.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@TotalSessions", TotalSessions);
                cmd.Parameters.AddWithValue("@TotalSpent", TotalSpent);
                cmd.Parameters.AddWithValue("@IsRegular", IsRegular);
                cmd.Parameters.AddWithValue("@DiscountPercentage", DiscountPercentage);
                cmd.Parameters.AddWithValue("@PreferredGameTypeId", PreferredGameTypeId);
                cmd.Parameters.AddWithValue("@PreferredTableId", PreferredTableId);
                cmd.Parameters.AddWithValue("@IsActive", IsActive);
                cmd.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                cmd.Parameters.AddWithValue("@LastSessionDate", LastSessionDate);
                cmd.Parameters.AddWithValue("@UpdatedAt", UpdatedAt);
                cmd.Parameters.AddWithValue("@Notes", Notes ?? (object)DBNull.Value);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error updating player: {ex.Message}");
                return false;
            }
        }





        /// <summary>
        /// حذف منطقي — Soft Delete ✅
        /// لا تحذف البيانات التاريخية — فقط IsActive = 0
        /// </summary>
        public bool DeactivatePlayer(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    UPDATE Players
                    SET IsActive  = 0,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE PlayerId = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", playerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ DeactivatePlayer({playerId}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// حذف فعلي — Hard Delete
        /// ⚠️ استخدم DeactivatePlayer في الغالب
        /// </summary>
     
        public static bool DeletePlayer(int PlayerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM Players WHERE PlayerId = @PlayerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerId", PlayerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ DeletePlayer({PlayerId}): {ex.Message}");
                return false;
            }
        }


        /// <summary>
        /// جلب جميع المستخدمين (متزامن)
        /// </summary>
        /// 
        /// <summary>
        /// جلب جميع اللاعبين — DataAdapter للعرض في Grid
        /// </summary>
        public static DataTable GetAllPlayers1()
        {
            try
            {
                using var conn = OpenConnection();
                using var command = new SQLiteCommand(PlayersSql(), conn);
                using var adapter = new SQLiteDataAdapter(command);

                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ GetAllPlayers: {ex.Message}");
                return new DataTable();
            }
        }



        public DataTable GetAllPlayers2()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT 
                                        PlayerId, 
                                        PlayerName, 
                                        PhoneNumber, 
                                        Email, 
                                        TotalSessions, 
                                        TotalSpent, 
                                        IsRegular, 
                                        DiscountPercentage, 
                                        PreferredGameTypeId, 
                                        PreferredTableId, 
                                        IsActive, 
                                        CreatedAt, 
                                        LastSessionDate, 
                                        UpdatedAt, 
                                        Notes,
                                        CASE IsActive WHEN 1 THEN 'Active'  
                                        ELSE 'Inactive'
                                        END AS Status                           
                                    FROM Players
                                    ORDER BY PlayerId";

                using var command = new SQLiteCommand(sql, conn);
                using var adapter = new SQLiteDataAdapter(command);

                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all players: {ex.Message}");
                return new DataTable();
            }
        }

        public static DataTable GetAllPlayers()
        {
            DataTable dt = new DataTable();
            try
            {
                using var conn = OpenConnection();
                const string sql = @" SELECT 
                                        PlayerId, 
                                        PlayerName, 
                                        PhoneNumber, 
                                        Email, 
                                        TotalSessions, 
                                        TotalSpent, 
                                        IsRegular, 
                                        DiscountPercentage, 
                                        PreferredGameTypeId, 
                                        PreferredTableId, 
                                        IsActive, 
                                        CreatedAt, 
                                        LastSessionDate, 
                                        UpdatedAt, 
                                        Notes,
                                        CASE IsActive WHEN 1 THEN 'Active'  
                                        ELSE 'Inactive'
                                        END AS Status
                                    FROM Players
                                    ORDER BY PlayerId";

                using SQLiteCommand Command = new SQLiteCommand(sql, conn);
                using SQLiteDataReader Reader = Command.ExecuteReader();
                if (Reader.HasRows) // إذا كان فيه بيانات
                {
                    dt.Load(Reader); // DataTable حملهم في الـ 
                }
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting all players: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب جميع المستخدمين (غير متزامن) ⭐
        /// </summary>
        /// <summary>
        /// ✅ Async — للـ UI حتى لا يتجمد
        /// </summary>
        public async Task<DataTable> GetAllPlayersAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                using var command = new SQLiteCommand(PlayersSql(), conn);
                using var adapter = new SQLiteDataAdapter(command);

                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
            catch (OperationCanceledException)
            {
                clsLogger.Log("⚠️ GetAllPlayersAsync: cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ GetAllPlayersAsync: {ex.Message}");
                return new DataTable();
            }
        }


        // ══════════════════════════════════════════
        // EXISTS
        // ══════════════════════════════════════════

        public bool IsPlayerExists1(int playerId) => ExecScalarBool("SELECT 1 FROM Players WHERE PlayerId = @p",
                cmd => cmd.Parameters.AddWithValue("@p", playerId));

        public bool IsPlayerExists1(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return false;
            return ExecScalarBool(
                "SELECT 1 FROM Players WHERE PlayerName = @p",
                cmd => cmd.Parameters.AddWithValue("@p", playerName.Trim()));
        }


        public static bool IsPlayerExists(int PlayerId)
        {
            bool Isfound = false;
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT found = 1 FROM Players WHERE PlayerId = @PlayerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerId", PlayerId);
                using var Reader = cmd.ExecuteReader();
                Isfound = Reader.HasRows;
                return Isfound;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error checking if player exists: {ex.Message}");
                return false;
            }
        }

        public static bool IsPlayerExists(string PlayerName)
        {
            bool Isfound = false;
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT found = 1 FROM Players WHERE PlayerName = @PlayerName";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@PlayerName", PlayerName.Trim());
                using var Reader = cmd.ExecuteReader();
                Isfound = Reader.HasRows;
                return Isfound;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error checking if player exists: {ex.Message}");
                return false;
            }
        }




        // ══════════════════════════════════════════
        // Private Helpers
        // ══════════════════════════════════════════

        // ✅ SQL في مكان واحد
        private static string PlayersSql() => @"
                                                SELECT  PlayerId, PlayerName, PhoneNumber, Email,
                                                        TotalSessions, TotalSpent, IsRegular, DiscountPercentage,
                                                        PreferredGameTypeId, PreferredTableId, IsActive,
                                                        CreatedAt, LastSessionDate, UpdatedAt, Notes,
                                                        CASE IsActive
                                                            WHEN 1 THEN 'Active'
                                                            ELSE        'Inactive'
                                                        END AS Status
                                                FROM    Players
                                                ORDER BY PlayerName";   // ✅ بالاسم أفضل من الـ ID للعرض

        // ✅ Mapping في مكان واحد — لو تغيّر عمود تعدّل هنا فقط
        private static PlayerModel MapPlayer(SQLiteDataReader r) => new()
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
        };

        // ✅ Parameters في مكان واحد — مشترك بين Add و Update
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
        }

        // ✅ Helper مشترك لكل EXISTS check
        private static bool ExecScalarBool(string sql, Action<SQLiteCommand> bind)
        {
            try
            {
                using var conn = OpenConnection();
                using var cmd = new SQLiteCommand(sql, conn);
                bind(cmd);
                return cmd.ExecuteScalar() is not null;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ ExecScalarBool: {ex.Message}");
                return false;
            }
        }

        // ✅ Validation مركزي
        private static bool ValidatePlayer(PlayerModel p)
        {
            if (p is null) return false;
            if (string.IsNullOrWhiteSpace(p.PlayerName)) return false;
            if (p.PlayerName.Length > 100) return false;
            if (p.DiscountPercentage is < 0 or > 100) return false;
            if (p.TotalSpent < 0) return false;
            return true;
        }
    }
}
