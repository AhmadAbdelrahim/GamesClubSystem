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
    public sealed class GAMETYPES_DA : DbUtilities, IGameTypeRepository
    {
        public void InitGameTypesDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();
            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS GameTypes (
                        Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name        TEXT NOT NULL UNIQUE,
                        Description TEXT,
                        Icon        TEXT,
                        Color       TEXT,
                        IsActive    INTEGER NOT NULL DEFAULT 1,
                        DisplayOrder INTEGER DEFAULT 0,
                        CreatedAt   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        UpdatedAt   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                    );
                    INSERT OR IGNORE INTO GameTypes (Id, Name, Description, DisplayOrder) VALUES
                        (1, 'Pool', 'Billiard Pool Tables', 1),
                        (2, 'PlayStation', 'PlayStation Gaming Consoles', 2),
                        (3, 'TableTennis', 'Ping Pong Tables', 3);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();
                transaction.Commit();
                Logger.Log("✅ GameTypes table initialized");
            }
            catch { transaction.Rollback(); throw; }
        }

        // ─── READ (Sync) ───
        public GameTypeModel? GetGameTypeById(int id)
        {
            try { 
                    using var conn = OpenConnection();
                    const string sql = "SELECT * FROM GameTypes WHERE Id=@id LIMIT 1";
                    using var cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    using var r = cmd.ExecuteReader();
                    return r.Read() ? MapGameType(r) : null; 
            }
            catch (Exception ex)
            { 
                Logger.Log($"❌ GetGameTypeById: {ex.Message}"); return null; 
            }
        }

        public GameTypeModel? GetGameTypeByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            try 
            { 
                using var conn = OpenConnection();
                const string sql = "SELECT * FROM GameTypes WHERE Name=@name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name.Trim());
                using var r = cmd.ExecuteReader(); return r.Read() ? MapGameType(r) : null; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetGameTypeByName: {ex.Message}"); return null; 
            }
        }

        public DataTable GetAllGameTypes()
        {
            try 
            { 
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = "SELECT Id, Name, Description, IsActive, DisplayOrder, Color FROM GameTypes ORDER BY DisplayOrder";
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt); 
                return dt; 
            }
            catch (Exception ex)
            { 
                Logger.Log($"❌ GetAllGameTypes: {ex.Message}"); return new DataTable(); 
            }
        }

        // ─── READ (Async) ───
        public async Task<GameTypeModel?> GetGameTypeByIdAsync(int id, CancellationToken ct = default)
        {
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM GameTypes WHERE Id=@id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var r = await cmd.ExecuteReaderAsync(ct);
                return r.Read() ? MapGameType(r) : null; 
            }
            catch (OperationCanceledException) 
            { 
                return null; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetGameTypeByIdAsync: {ex.Message}");
                return null; 
            }
        }

        public async Task<GameTypeModel?> GetGameTypeByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM GameTypes WHERE Name=@name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name.Trim());
                using var r = await cmd.ExecuteReaderAsync(ct);
                return r.Read() ? MapGameType(r) : null; 
            }
            catch (OperationCanceledException) 
            { 
                return null; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ GetGameTypeByNameAsync: {ex.Message}");
                return null; 
            }
        }

        public async Task<DataTable> GetAllGameTypesAsync(CancellationToken ct = default)
        {
            try
            { 
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT Id, Name, Description, IsActive, DisplayOrder, Color FROM GameTypes ORDER BY DisplayOrder";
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
                Logger.Log($"❌ GetAllGameTypesAsync: {ex.Message}");
                return new DataTable(); 
            }
        }

        // ─── WRITE (Sync) ───
        public int AddGameType(GameTypeModel gameType)
        {
            if (!ValidateGameType(gameType)) return -1;
            try 
            { 
                using var conn = OpenConnection(); 
                const string sql = "INSERT INTO GameTypes (Name, Description, Icon, Color, IsActive, DisplayOrder) VALUES (@name, @desc, @icon, @color, @active, @order); SELECT last_insert_rowid();";
                using var cmd = new SQLiteCommand(sql, conn);
                BindGameType(cmd, gameType);
                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int id)) ? id : -1; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ AddGameType: {ex.Message}");
                return -1; 
            }
        }

        public bool UpdateGameType(GameTypeModel gameType)
        {
            if (!ValidateGameType(gameType) || gameType.Id <= 0) return false;
            try 
            { 
                using var conn = OpenConnection(); 
                const string sql = "UPDATE GameTypes SET Name=@name, Description=@desc, Icon=@icon, Color=@color, IsActive=@active, DisplayOrder=@order, UpdatedAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE Id=@id"; 
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@id", gameType.Id); 
                BindGameType(cmd, gameType); 
                return cmd.ExecuteNonQuery() > 0; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ UpdateGameType: {ex.Message}"); 
                return false; 
            }
        }

        public bool DeleteGameType(int id)
        {
            try
            { 
                using var conn = OpenConnection(); 
                const string sql = "DELETE FROM GameTypes WHERE Id=@id";
                using var cmd = new SQLiteCommand(sql, conn); 
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery() > 0; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ DeleteGameType: {ex.Message}"); 
                return false; 
            }
        }

        // ─── WRITE (Async) ───
        public async Task<int> AddGameTypeAsync(GameTypeModel gameType, CancellationToken ct = default)
        {
            if (!ValidateGameType(gameType)) return -1;
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "INSERT INTO GameTypes (Name, Description, Icon, Color, IsActive, DisplayOrder) VALUES (@name, @desc, @icon, @color, @active, @order); SELECT last_insert_rowid();";
                using var cmd = new SQLiteCommand(sql, conn);
                BindGameType(cmd, gameType);
                var result = await cmd.ExecuteScalarAsync(ct);
                return (result != null && int.TryParse(result.ToString(), out int id)) ? id : -1; 
            }
            catch (OperationCanceledException)
            { 
                return -1; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ AddGameTypeAsync: {ex.Message}"); 
                return -1; 
            }
        }

        public async Task<bool> UpdateGameTypeAsync(GameTypeModel gameType, CancellationToken ct = default)
        {
            if (!ValidateGameType(gameType) || gameType.Id <= 0) return false;
            try
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "UPDATE GameTypes SET Name=@name, Description=@desc, Icon=@icon, Color=@color, IsActive=@active, DisplayOrder=@order, UpdatedAt=strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE Id=@id";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", gameType.Id);
                BindGameType(cmd, gameType);
                return await cmd.ExecuteNonQueryAsync(ct) > 0; 
            }
            catch (OperationCanceledException) 
            { 
                return false; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ UpdateGameTypeAsync: {ex.Message}"); 
                return false; 
            }
        }

        public async Task<bool> DeleteGameTypeAsync(int id, CancellationToken ct = default)
        {
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM GameTypes WHERE Id=@id";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return await cmd.ExecuteNonQueryAsync(ct) > 0; 
            }
            catch (OperationCanceledException) 
            { 
                return false; 
            }
            catch (Exception ex) 
            { 
                Logger.Log($"❌ DeleteGameTypeAsync: {ex.Message}"); 
                return false; 
            }
        }

        // ─── EXISTS ───
        public bool IsGameTypeExists(int id) 
        { 
            try 
            { 
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM GameTypes WHERE Id=@id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteScalar() != null;
            } 
            catch 
            { 
                return false; 
            } 
        }

        public bool IsGameTypeExists(string name)
        { 
            if (string.IsNullOrWhiteSpace(name)) return false;
            try 
            { 
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM GameTypes WHERE Name=@name LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name.Trim());
                return cmd.ExecuteScalar() != null;
            } 
            catch 
            { 
                return false; 
            } 
        }

        public async Task<bool> IsGameTypeExistsAsync(int id, CancellationToken ct = default)
        { 
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM GameTypes WHERE Id=@id LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                return await cmd.ExecuteScalarAsync(ct) != null; 
            } 
            catch 
            { 
                return false; 
            } 
        }

        public async Task<bool> IsGameTypeExistsAsync(string name, CancellationToken ct = default)
        { 
            if (string.IsNullOrWhiteSpace(name)) return false; 
            try 
            { 
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM GameTypes WHERE Name=@name LIMIT 1"; 
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", name.Trim());
                return await cmd.ExecuteScalarAsync(ct) != null;
            } 
            catch 
            { 
                return false; 
            } 
        }

        // ─── PRIVATE HELPERS ───
        private static bool ValidateGameType(GameTypeModel g) => g != null && !string.IsNullOrWhiteSpace(g.Name) && g.Name.Length <= 100;

        private static GameTypeModel MapGameType(DbDataReader r) => new()
        { 
            Id = r.GetInt32(r.GetOrdinal("Id")),
            Name = r.GetString(r.GetOrdinal("Name")),
            Description = r.IsDBNull(r.GetOrdinal("Description")) ? null : r.GetString(r.GetOrdinal("Description")),
            Icon = r.IsDBNull(r.GetOrdinal("Icon")) ? null : r.GetString(r.GetOrdinal("Icon")),
            Color = r.IsDBNull(r.GetOrdinal("Color")) ? null : r.GetString(r.GetOrdinal("Color")),
            IsActive = r.GetBoolean(r.GetOrdinal("IsActive")),
            DisplayOrder = r.GetInt32(r.GetOrdinal("DisplayOrder")),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt"))) 
        };

        private static void BindGameType(SQLiteCommand cmd, GameTypeModel g)
        { 
            cmd.Parameters.AddWithValue("@name", g.Name.Trim());
            cmd.Parameters.AddWithValue("@desc", (object?)g.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@icon", (object?)g.Icon ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@color", (object?)g.Color ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@active", g.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@order", g.DisplayOrder); 
        }
    }
}