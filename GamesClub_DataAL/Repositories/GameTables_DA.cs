using GamesClub_DataAL.Core;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClub_DataAL.Repositories
{
    public sealed class GameTables_DA : DbUtilities, IGameTableRepository
    {
        // ══════════════════════════════════════
        // INIT
        // ══════════════════════════════════════
        public void InitGameTablesDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS GameTables (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        GameTypeId  INTEGER NOT NULL REFERENCES GameTypes(Id),
                        TableNumber INTEGER NOT NULL,
                        TableName   TEXT NOT NULL UNIQUE,
                        Location    TEXT,
                        HourlyRate  REAL NOT NULL DEFAULT 100.0,
                        IsAvailable INTEGER NOT NULL DEFAULT 1,
                        MaxPlayers  INTEGER DEFAULT 2,
                        Notes       TEXT,
                        CreatedAt   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        UpdatedAt   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        UNIQUE(GameTypeId, TableNumber)
                    );

                    CREATE INDEX IF NOT EXISTS idx_gametables_type ON GameTables(GameTypeId);
                    CREATE INDEX IF NOT EXISTS idx_gametables_available ON GameTables(IsAvailable);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ GameTables table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing GameTables:{ex.Message}");
                throw;
            }
        }

        // ══════════════════════════════════════
        // READ (Sync)
        // ══════════════════════════════════════
        public GameTableModel? GetTableById(int tableId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers,
                           Notes, CreatedAt, UpdatedAt
                    FROM GameTables
                    WHERE Id = @id
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tableId);
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapTable(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableById({tableId}):{ex.Message}");
                return null;
            }
        }

        public GameTableModel? GetTableByName(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return null;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers,
                           Notes, CreatedAt, UpdatedAt
                    FROM GameTables
                    WHERE TableName = @name
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", tableName.Trim());
                using var reader = cmd.ExecuteReader();

                return reader.Read() ? MapTable(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableByName({tableName}):{ex.Message}");
                return null;
            }
        }

        public DataTable GetAllTables()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers,
                           Notes, CreatedAt, UpdatedAt,
                           CASE IsAvailable WHEN 1 THEN 'Available' ELSE 'Occupied' END AS Status
                    FROM GameTables
                    ORDER BY GameTypeId, TableNumber";

                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllTables:{ex.Message}");
                return new DataTable();
            }
        }

        public DataTable GetAvailableTables()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, MaxPlayers
                    FROM GameTables
                    WHERE IsAvailable = 1
                    ORDER BY GameTypeId, TableNumber";

                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAvailableTables:{ex.Message}");
                return new DataTable();
            }
        }

        public DataTable GetTablesByGameType(int gameTypeId)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers
                    FROM GameTables
                    WHERE GameTypeId = @gameTypeId
                    ORDER BY TableNumber";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@gameTypeId", gameTypeId);
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTablesByGameType({gameTypeId}):{ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════
        // READ (Async) - مع CancellationToken
        // ══════════════════════════════════════
        public async Task<GameTableModel?> GetTableByIdAsync(int tableId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers,
                           Notes, CreatedAt, UpdatedAt
                    FROM GameTables
                    WHERE Id = @id
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tableId);
                using var reader = await cmd.ExecuteReaderAsync(ct);

                return reader.Read() ? MapTable(reader) : null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log($"⚠️ GetTableByIdAsync({tableId}) cancelled");
                return null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableByIdAsync({tableId}):{ex.Message}");
                return null;
            }
        }

        public async Task<GameTableModel?> GetTableByNameAsync(string tableName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return null;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers,
                           Notes, CreatedAt, UpdatedAt
                    FROM GameTables
                    WHERE TableName = @name
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", tableName.Trim());
                using var reader = await cmd.ExecuteReaderAsync(ct);

                return reader.Read() ? MapTable(reader) : null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log($"⚠️ GetTableByNameAsync({tableName}) cancelled");
                return null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableByNameAsync({tableName}):{ex.Message}");
                return null;
            }
        }

        public async Task<DataTable> GetAllTablesAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers,
                           Notes, CreatedAt, UpdatedAt,
                           CASE IsAvailable WHEN 1 THEN 'Available' ELSE 'Occupied' END AS Status
                    FROM GameTables
                    ORDER BY GameTypeId, TableNumber";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ GetAllTablesAsync cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllTablesAsync:{ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetAvailableTablesAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, GameTypeId, TableNumber, TableName,
                           Location, HourlyRate, MaxPlayers
                    FROM GameTables
                    WHERE IsAvailable = 1
                    ORDER BY GameTypeId, TableNumber";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ GetAvailableTablesAsync cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAvailableTablesAsync:{ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetTablesByGameTypeAsync(int gameTypeId, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, TableNumber, TableName,
                           Location, HourlyRate, IsAvailable, MaxPlayers
                    FROM GameTables
                    WHERE GameTypeId = @gameTypeId
                    ORDER BY TableNumber";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@gameTypeId", gameTypeId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            {
                Logger.Log($"⚠️ GetTablesByGameTypeAsync({gameTypeId}) cancelled");
                return new DataTable();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTablesByGameTypeAsync({gameTypeId}):{ex.Message}");
                return new DataTable();
            }
        }

        // ══════════════════════════════════════
        // WRITE (Sync) - تعيد الـ ID الجديد
        // ══════════════════════════════════════
        public int AddTable(GameTableModel table)
        {
            if (!ValidateTable(table)) return -1;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    INSERT INTO GameTables
                        (GameTypeId, TableNumber, TableName, Location,
                         HourlyRate, IsAvailable, MaxPlayers, Notes)
                    VALUES
                        (@gameTypeId, @tableNumber, @tableName, @location,
                         @hourlyRate, @isAvailable, @maxPlayers, @notes);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindTable(cmd, table);

                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddTable:{ex.Message}");
                return -1;
            }
        }

        public bool UpdateTable(GameTableModel table)
        {
            if (!ValidateTable(table) || table.GameTableId <= 0) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    UPDATE GameTables SET
                        GameTypeId   = @gameTypeId,
                        TableNumber  = @tableNumber,
                        TableName    = @tableName,
                        Location     = @location,
                        HourlyRate   = @hourlyRate,
                        IsAvailable  = @isAvailable,
                        MaxPlayers   = @maxPlayers,
                        Notes        = @notes,
                        UpdatedAt    = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE Id = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", table.GameTableId);
                BindTable(cmd, table);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateTable({table.GameTableId}):{ex.Message}");
                return false;
            }
        }

        public bool DeleteTable(int tableId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM GameTables WHERE Id = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tableId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteTable({tableId}):{ex.Message}");
                return false;
            }
        }

        public bool SetTableAvailability(int tableId, bool isAvailable)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    UPDATE GameTables
                    SET IsAvailable = @isAvailable,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE Id = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@isAvailable", isAvailable ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", tableId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ SetTableAvailability({tableId},{isAvailable}):{ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // WRITE (Async)
        // ══════════════════════════════════════
        public async Task<int> AddTableAsync(GameTableModel table, CancellationToken ct = default)
        {
            if (!ValidateTable(table)) return -1;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO GameTables
                        (GameTypeId, TableNumber, TableName, Location,
                         HourlyRate, IsAvailable, MaxPlayers, Notes)
                    VALUES
                        (@gameTypeId, @tableNumber, @tableName, @location,
                         @hourlyRate, @isAvailable, @maxPlayers, @notes);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindTable(cmd, table);

                var result = await cmd.ExecuteScalarAsync(ct);
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ AddTableAsync cancelled");
                return -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddTableAsync:{ex.Message}");
                return -1;
            }
        }

        public async Task<bool> UpdateTableAsync(GameTableModel table, CancellationToken ct = default)
        {
            if (!ValidateTable(table) || table.GameTableId <= 0) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    UPDATE GameTables SET
                        GameTypeId   = @gameTypeId,
                        TableNumber  = @tableNumber,
                        TableName    = @tableName,
                        Location     = @location,
                        HourlyRate   = @hourlyRate,
                        IsAvailable  = @isAvailable,
                        MaxPlayers   = @maxPlayers,
                        Notes        = @notes,
                        UpdatedAt    = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE Id = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", table.GameTableId);
                BindTable(cmd, table);

                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ UpdateTableAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateTableAsync({table.GameTableId}):{ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteTableAsync(int tableId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM GameTables WHERE Id = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tableId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ DeleteTableAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteTableAsync({tableId}):{ex.Message}");
                return false;
            }
        }

        public async Task<bool> SetTableAvailabilityAsync(int tableId, bool isAvailable, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    UPDATE GameTables
                    SET IsAvailable = @isAvailable,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime')
                    WHERE Id = @id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@isAvailable", isAvailable ? 1 : 0);
                cmd.Parameters.AddWithValue("@id", tableId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ SetTableAvailabilityAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ SetTableAvailabilityAsync({tableId},{isAvailable}):{ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // EXISTS (Sync)
        // ══════════════════════════════════════
        public bool IsTableExists(int tableId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM GameTables WHERE Id = @id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tableId);
                return cmd.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsTableExists({tableId}):{ex.Message}");
                return false;
            }
        }

        public bool IsTableExists(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM GameTables WHERE TableName = @name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", tableName.Trim());
                return cmd.ExecuteScalar() != null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsTableExists({tableName}):{ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // EXISTS (Async)
        // ══════════════════════════════════════
        public async Task<bool> IsTableExistsAsync(int tableId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM GameTables WHERE Id = @id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", tableId);
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ IsTableExistsAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsTableExistsAsync({tableId}):{ex.Message}");
                return false;
            }
        }

        public async Task<bool> IsTableExistsAsync(string tableName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(tableName)) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM GameTables WHERE TableName = @name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", tableName.Trim());
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch (OperationCanceledException)
            {
                Logger.Log("⚠️ IsTableExistsAsync cancelled");
                return false;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ IsTableExistsAsync({tableName}):{ex.Message}");
                return false;
            }
        }

        // ══════════════════════════════════════
        // PRIVATE HELPERS
        // ══════════════════════════════════════
        private static bool ValidateTable(GameTableModel t)
        {
            if (t is null) return false;
            if (string.IsNullOrWhiteSpace(t.TableName)) return false;
            if (t.TableNumber <= 0) return false;
            if (t.GameTypeId <= 0) return false;
            if (t.HourlyRate <= 0) return false;
            if (t.MaxPlayers <= 0) return false;
            return true;
        }

        private static GameTableModel MapTable(DbDataReader r) => new()
        {
            GameTableId = r.GetInt32(r.GetOrdinal("Id")),
            GameTypeId = r.GetInt32(r.GetOrdinal("GameTypeId")),
            TableNumber = r.GetInt32(r.GetOrdinal("TableNumber")),
            TableName = r.GetString(r.GetOrdinal("TableName")),
            Location = r.IsDBNull(r.GetOrdinal("Location")) ? null : r.GetString(r.GetOrdinal("Location")),
            HourlyRate = r.GetDecimal(r.GetOrdinal("HourlyRate")),
            IsAvailable = r.GetBoolean(r.GetOrdinal("IsAvailable")),
            MaxPlayers = r.GetInt32(r.GetOrdinal("MaxPlayers")),
            Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? null : r.GetString(r.GetOrdinal("Notes")),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt")))
        };

        private static void BindTable(SQLiteCommand cmd, GameTableModel t)
        {
            cmd.Parameters.AddWithValue("@gameTypeId", t.GameTypeId);
            cmd.Parameters.AddWithValue("@tableNumber", t.TableNumber);
            cmd.Parameters.AddWithValue("@tableName", t.TableName.Trim());
            cmd.Parameters.AddWithValue("@location", (object?)t.Location ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hourlyRate", t.HourlyRate);
            cmd.Parameters.AddWithValue("@isAvailable", t.IsAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@maxPlayers", t.MaxPlayers);
            cmd.Parameters.AddWithValue("@notes", (object?)t.Notes ?? DBNull.Value);
        }
    }
}